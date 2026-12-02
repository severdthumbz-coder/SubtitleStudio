using SubtitleStudio.Infrastructure;
using SubtitleStudio.Services;
using SubtitleStudio.Services.Abstractions;
using SubtitleStudio.Services.Dubbing;
using SubtitleStudio.Services.Gpu;
using SubtitleStudio.Services.Transcription;
using SubtitleStudio.Services.Translation;

namespace SubtitleStudio.ViewModels;

/// <summary>How far the original sound goes down under the voice.</summary>
public sealed record DubbingDuckOption(DuckLevel Level, string Id, string Label)
{
    public override string ToString() => Label;
}

/// <summary>A speaking speed to choose.</summary>
public sealed record DubbingSpeedOption(double Value, string Label)
{
    public override string ToString() => Label;
}

/// <summary>
/// Dubbing tab: the Kokoro model download, the voice list with a preview of any line, an English voice
/// track made from the open subtitles (lines fitted to their time), and the voice mixed over the
/// original sound into a copy of the video. The work is in Services/Dubbing (EnglishG2P, KokoroTts,
/// VoiceTrack, LineFitter, DubMixer, TtsModelStore).
/// </summary>
public sealed partial class MainViewModel
{
    private CancellationTokenSource? _dubbingCts;
    private bool _dubbingBusy, _dubbingLive;
    private double _dubbingProgress;
    private string _dubbingStatus = "Ready.";
    private string _dubbingReport = string.Empty;
    private string _previewText = string.Empty;
    private bool _previewTextEdited;
    private IDubbingVoice? _kokoro;

    public IReadOnlyList<ITtsService> TtsEngines => _s.TtsEngines;

    public bool HasTtsEngines => _s.TtsEngines.Count > 0;

    // ---------------- Model ----------------

    public TtsCatalogEntry TtsModel => TtsModelStore.Model;

    public string DownloadTtsModelLabel
        => HasTtsModel ? "Downloaded" : $"Download ({_s.TtsModels.BytesToFetch / (1024.0 * 1024):0} MB)";

    public bool HasTtsModel => _s.TtsModels.IsReady;

    public bool NeedsTtsModel => !HasTtsModel;

    public string DubbingDeviceText
    {
        get
        {
            if (!HasTtsModel) return string.Empty;
            if (_kokoro is not null) return "Running on " + (_kokoro.DeviceLabel == "processor" ? "the processor" : _kokoro.DeviceLabel) + ".";
            return _gpu?.Primary is { IsSoftware: false } adapter && _gpu.Backend != AiBackend.Cpu
                ? $"Runs on the graphics card ({adapter.Name}), or the processor if the card can't run it. Loaded on first use."
                : "Runs on the processor. Loaded on first use.";
        }
    }

    public AsyncRelayCommand DownloadTtsModelCommand { get; private set; } = null!;
    public RelayCommand OpenTtsModelsFolderCommand { get; private set; } = null!;

    private void RefreshTtsModels()
    {
        OnPropertyChanged(nameof(HasTtsModel));
        OnPropertyChanged(nameof(NeedsTtsModel));
        OnPropertyChanged(nameof(DownloadTtsModelLabel));
        OnPropertyChanged(nameof(DubbingDeviceText));
        OnPropertyChanged(nameof(DubbingBlockedText));
        RelayCommand.Refresh();
    }

    private async Task DownloadTtsModelAsync()
    {
        var entry = TtsModelStore.Model;
        await RunDubbingWorkAsync($"Downloading {entry.Title}", async ct =>
        {
            var started = DateTime.UtcNow;
            long total = _s.TtsModels.BytesToFetch;
            var progress = new Progress<Services.Transcription.ModelDownloadProgress>(p =>
            {
                if (!_dubbingLive) return;
                DubbingProgress = p.Fraction * 100;
                if (p.Phase == Services.Transcription.ModelDownloadPhase.Checking)
                {
                    DubbingStatus = "Checking the download (SHA-256)...";
                    return;
                }
                var elapsed = (DateTime.UtcNow - started).TotalSeconds;
                double rate = elapsed > 1 ? p.Done / elapsed : 0;
                DubbingStatus = $"Downloading {entry.Title}... {p.Done / (1024.0 * 1024):0} of {p.Total / (1024.0 * 1024):0} MB"
                    + (rate > 0 ? $", {rate / (1024 * 1024):0.0} MB/s" : string.Empty);
            });
            await _s.TtsModels.DownloadAsync(ModelHttp, progress, ct);
            RefreshTtsModels();
            DubbingStatus = $"{entry.Title} downloaded and checked. Choose a voice and press Preview.";
            _s.Log.Success("Dubbing", $"Voice model downloaded and checked: {entry.FileName} and {TtsModelStore.VoicesFile.FileName} ({total / (1024.0 * 1024):0} MB).");
            SetStatus("The dubbing voices are ready.", StatusKind.Success);
        });
        OnPropertyChanged(nameof(DownloadTtsModelLabel));
    }

    /// <summary>The voice model, loaded on first use.</summary>
    private async Task<IDubbingVoice> EnsureKokoroAsync()
    {
        if (_kokoro is not null) return _kokoro;
        if (!HasTtsModel) throw new InvalidOperationException("Download the voice model first.");
        if (_s.LoadKokoroModel is not { } load) throw new InvalidOperationException("Dubbing voices aren't available in this copy of the app.");
        DubbingStatus = "Loading the voice model...";
        string modelPath = _s.TtsModels.ModelPath, voicesPath = _s.TtsModels.VoicesPath;
        var gpu = _gpu ?? await Task.Run(GpuDetector.Detect);
        // Firmware-safety: when "use the processor for video" is on, also run the voice model on the processor rather
        // than the graphics card (DirectML). It's a broader "keep off the GPU" choice — the same AMD power-gating the
        // crashes trip on is driven by DirectML spinning the compute block up and down, so a machine with that firmware
        // fault is steadier with the GPU left idle. A CPU-backed GpuInfo makes OnnxKokoroModel.Load pick the processor.
        if (_s.Config.SoftwareVideoOnly)
            gpu = new GpuInfo(gpu?.Adapters ?? Array.Empty<GpuAdapter>(), gpu?.Primary, AiBackend.Cpu, gpu?.Error);
        var started = DateTime.UtcNow;
        var tts = await Task.Run(() =>
        {
            var voices = KokoroVoices.Load(voicesPath);
            _ = EnglishG2P.Shared; // the pronunciation dictionary, loaded once
            return new KokoroTts(load(modelPath, n => voices.Style(KokoroVoices.English[0].Id, n), gpu), voices);
        });
        _kokoro = tts;
        _s.Log.Info("Dubbing", $"Voice model ready in {(DateTime.UtcNow - started).TotalSeconds:0.0} s ({tts.DeviceLabel}).");
        OnPropertyChanged(nameof(DubbingDeviceText));
        return tts;
    }

    // ---------------- Voice ----------------

    public IReadOnlyList<KokoroVoiceInfo> DubbingVoices => KokoroVoices.English;

    public KokoroVoiceInfo SelectedDubbingVoice
    {
        get => KokoroVoices.Find(_s.Config.DubbingVoice) ?? KokoroVoices.English[0];
        set
        {
            if (value is null || value.Id == _s.Config.DubbingVoice) return;
            _s.Config.DubbingVoice = value.Id;
            SaveSettings();
            OnPropertyChanged();
        }
    }

    public IReadOnlyList<DubbingSpeedOption> DubbingSpeeds { get; } = new[]
    {
        new DubbingSpeedOption(0.9, "A little slower (0.9)"),
        new DubbingSpeedOption(1.0, "Normal"),
        new DubbingSpeedOption(1.1, "A little faster (1.1)"),
        new DubbingSpeedOption(1.2, "Faster (1.2)"),
        new DubbingSpeedOption(1.3, "Much faster (1.3)"),
    };

    public DubbingSpeedOption SelectedDubbingSpeed
    {
        get => DubbingSpeeds.FirstOrDefault(o => Math.Abs(o.Value - _s.Config.DubbingSpeed) < 0.01) ?? DubbingSpeeds[1];
        set
        {
            if (value is null || Math.Abs(value.Value - _s.Config.DubbingSpeed) < 0.01) return;
            _s.Config.DubbingSpeed = value.Value;
            SaveSettings();
            OnPropertyChanged();
        }
    }

    /// <summary>What Preview says: the selected subtitle line, or anything typed here.</summary>
    public string PreviewText
    {
        get => _previewText;
        set
        {
            if (SetProperty(ref _previewText, value ?? string.Empty)) _previewTextEdited = true;
            RelayCommand.Refresh();
        }
    }

    public AsyncRelayCommand PreviewVoiceCommand { get; private set; } = null!;
    public RelayCommand StopPreviewCommand { get; private set; } = null!;
    public RelayCommand UseSelectedLineCommand { get; private set; } = null!;

    private void TakeSelectedLine(bool force)
    {
        if (!force && _previewTextEdited) return;
        var text = SelectedCue is { } cue ? Services.Subtitles.SubtitleText.StripTags(cue.Text).Replace("\r", string.Empty).Replace('\n', ' ').Trim() : null;
        if (string.IsNullOrEmpty(text)) return;
        SetProperty(ref _previewText, text, nameof(PreviewText));
        _previewTextEdited = false;
        RelayCommand.Refresh();
    }

    private async Task PreviewVoiceAsync()
    {
        var text = PreviewText.Trim();
        string voiceId = CurrentVoiceId, voiceName = CurrentVoiceName;
        float speed = (float)SelectedDubbingSpeed.Value;
        await RunDubbingWorkAsync("Preview", async ct =>
        {
            var tts = await EnsureEngineAsync();
            DubbingStatus = $"Speaking as {voiceName}...";
            var started = DateTime.UtcNow;
            var samples = await Task.Run(() => tts.Speak(text, voiceId, speed), ct);
            var took = DateTime.UtcNow - started;
            if (samples.Length == 0)
            {
                DubbingStatus = "Nothing to say in that line (only sound labels or punctuation).";
                return;
            }
            var path = Path.Combine(Path.GetTempPath(), "SubtitleStudio-voice-preview.wav");
            _s.AudioPreview.Stop();
            WavFile.Write(path, samples, tts.SampleRate);
            _s.AudioPreview.Play(path);
            var length = samples.Length / (double)tts.SampleRate;
            DubbingStatus = $"{voiceName}: {length:0.0} s of speech, made in {took.TotalSeconds:0.0} s.";
            _s.Log.Detail("Dubbing", $"Preview ({voiceId}, speed {speed:0.0#}): \"{text}\" → {tts.Phonemes(text)} ({length:0.0} s in {took.TotalSeconds:0.0} s).");
        });
    }

    // ---------------- Voice track ----------------

    public bool DubbingBusy
    {
        get => _dubbingBusy;
        private set
        {
            if (SetProperty(ref _dubbingBusy, value))
            {
                OnPropertyChanged(nameof(DubbingBlockedText));
                OnPropertyChanged(nameof(DubbedVideoBlockedText));
                RelayCommand.Refresh();
            }
        }
    }

    public double DubbingProgress
    {
        get => _dubbingProgress;
        private set => SetProperty(ref _dubbingProgress, value);
    }

    public string DubbingStatus
    {
        get => _dubbingStatus;
        private set => SetProperty(ref _dubbingStatus, value);
    }

    /// <summary>After a voice track: the lines that ran over their time.</summary>
    public string DubbingReport
    {
        get => _dubbingReport;
        private set
        {
            if (SetProperty(ref _dubbingReport, value)) OnPropertyChanged(nameof(HasDubbingReport));
        }
    }

    public bool HasDubbingReport => _dubbingReport.Length > 0;

    /// <summary>What will be spoken: the open subtitles, with a warning when they aren't English.</summary>
    public string DubbingSourceText
    {
        get
        {
            if (_doc is null || Cues.Count == 0) return "No subtitles are open. Open the English subtitles (or translate into English) in the Subtitles tab.";
            var name = _doc.SourcePath is { } p ? Path.GetFileName(p) : "the unsaved subtitles";
            var lines = Cues.Count == 1 ? "1 line" : $"{Cues.Count:N0} lines";
            var video = PairedVideo is { } v ? $", for {v.Name}" : string.Empty;
            return $"{name}: {lines}{video}.";
        }
    }

    /// <summary>Not English: the voices speak English only.</summary>
    public string? DubbingLanguageWarning
    {
        get
        {
            if (_doc is null || Cues.Count == 0) return null;
            if (DubbingScript is { } script)
                return $"These subtitles are written in {script} letters. The voices speak English: translate them into English first (Translate tab).";
            var language = EditorLanguage.Split('-', '_')[0];
            if (language.Length > 0 && language != "en")
                return $"These subtitles are tagged {WhisperLanguages.NameOf(language)}. The voices speak English, so other languages will sound wrong.";
            return null;
        }
    }

    public bool HasDubbingLanguageWarning => DubbingLanguageWarning is not null;

    /// <summary>The letters the subtitles are written in, when not Latin (a short file is judged by all its letters).</summary>
    private Script? DubbingScript
    {
        get
        {
            var all = string.Concat(Cues.Select(r => r.Text));
            var script = Scripts.Count(all).Values.Sum() < 8 ? Scripts.Dominant(all) : SubtitleTranslationPrompt.WrittenScript(Cues.Select(r => r.Text));
            return script is Script.Latin or Script.Other ? null : script;
        }
    }

    private bool DubbingSourceIsForeignScript => DubbingScript is not null;

    public string DubbingBlockedText
    {
        get
        {
            if (DubbingBusy) return string.Empty;
            if (!HasTtsModel) return "Download the voice model first (step 1).";
            if (_doc is null || Cues.Count == 0) return "Open English subtitles in the Subtitles tab first.";
            if (DubbingSourceIsForeignScript) return "Translate the subtitles into English first.";
            return string.Empty;
        }
    }

    public bool CanMakeVoiceTrack => !DubbingBusy && HasTtsModel && _doc is not null && Cues.Count > 0 && !DubbingSourceIsForeignScript;

    public bool CanMakeDubbedVideo => CanMakeVoiceTrack && PairedVideo is not null;

    /// <summary>Why "Make the dubbed video" can't run (empty when it can).</summary>
    public string DubbedVideoBlockedText
        => DubbingBlockedText.Length > 0 ? DubbingBlockedText
            : !DubbingBusy && PairedVideo is null && _doc is not null ? "The subtitles aren't paired with a video. Pair them in the Subtitles tab (or open the subtitles from the video's row in Files)." : string.Empty;

    public AsyncRelayCommand MakeVoiceTrackCommand { get; private set; } = null!;
    public AsyncRelayCommand MakeDubbedVideoCommand { get; private set; } = null!;
    public RelayCommand CancelDubbingCommand { get; private set; } = null!;

    /// <summary>Say lines faster to fit the time before the next one.</summary>
    public bool DubbingFit
    {
        get => _s.Config.DubbingFit;
        set
        {
            if (_s.Config.DubbingFit == value) return;
            _s.Config.DubbingFit = value;
            SaveSettings();
            OnPropertyChanged();
        }
    }

    /// <summary>Place each line where the original voice really starts, not the subtitle's (often early) cue.</summary>
    public bool DubbingAnchorToSpeech
    {
        get => _s.Config.DubbingAnchorToSpeech;
        set
        {
            if (_s.Config.DubbingAnchorToSpeech == value) return;
            _s.Config.DubbingAnchorToSpeech = value;
            SaveSettings();
            OnPropertyChanged();
        }
    }

    /// <summary>Carry the original voice's intonation (pitch rise and fall) onto the Kokoro/Piper line.</summary>
    public bool DubbingMatchIntonation
    {
        get => _s.Config.DubbingMatchIntonation;
        set
        {
            if (_s.Config.DubbingMatchIntonation == value) return;
            _s.Config.DubbingMatchIntonation = value;
            SaveSettings();
            OnPropertyChanged();
        }
    }

    /// <summary>Whether intonation transfer applies now: wanted, and not cloning (cloning already has intonation).</summary>
    private bool UseIntonation => DubbingMatchIntonation && !IsCloningEngine;

    public IReadOnlyList<DubbingDuckOption> DubbingDuckOptions { get; } = new[]
    {
        new DubbingDuckOption(DuckLevel.Removed, "removed", "Removed: music and effects kept"),
        new DubbingDuckOption(DuckLevel.Little, "little", "A little lower (about 8 dB)"),
        new DubbingDuckOption(DuckLevel.Lower, "lower", "Lower (about 12 dB)"),
        new DubbingDuckOption(DuckLevel.Much, "much", "Much lower (about 15 dB)"),
    };

    public DubbingDuckOption SelectedDubbingDuck
    {
        get => DubbingDuckOptions.FirstOrDefault(o => o.Id == _s.Config.DubbingDuck) ?? DubbingDuckOptions[2];
        set
        {
            if (value is null || value.Id == _s.Config.DubbingDuck) return;
            _s.Config.DubbingDuck = value.Id;
            SaveSettings();
            OnPropertyChanged();
            OnPropertyChanged(nameof(RemovingVoices));
            OnPropertyChanged(nameof(DubbingDuckHelp));
        }
    }

    /// <summary>Make a smaller dubbed video (re-encode the picture at most 720 high).</summary>
    public bool DubbingSmallFile
    {
        get => _s.Config.DubbingSmallFile;
        set
        {
            if (_s.Config.DubbingSmallFile == value) return;
            _s.Config.DubbingSmallFile = value;
            SaveSettings();
            OnPropertyChanged();
        }
    }

    public bool DubbingDefaultTrack
    {
        get => _s.Config.DubbingDefaultTrack;
        set
        {
            if (_s.Config.DubbingDefaultTrack == value) return;
            _s.Config.DubbingDefaultTrack = value;
            SaveSettings();
            OnPropertyChanged();
        }
    }

    /// <summary>"Episode 3.en.voice.wav" next to the video (or the subtitles).</summary>
    public string VoiceTrackFileName
    {
        get
        {
            var baseName = PairedVideo is { } v ? Path.GetFileNameWithoutExtension(v.Name)
                : _doc?.SourcePath is { } p ? StripLanguageSuffix(Path.GetFileNameWithoutExtension(p)) : "Untitled";
            return $"{baseName}.en.voice.wav";
        }
    }

    /// <summary>"Episode 3.en" to "Episode 3" (a subtitle's language part isn't part of the video's name).</summary>
    private static string StripLanguageSuffix(string name)
    {
        var dot = name.LastIndexOf('.');
        return dot > 0 && name.Length - dot - 1 is 2 or 3 && name[(dot + 1)..].All(char.IsLetter) ? name[..dot] : name;
    }

    private async Task MakeVoiceTrackAsync()
    {
        var folder = PairedVideo?.Folder ?? (_doc?.SourcePath is { } sp ? Path.GetDirectoryName(sp) : null);
        var path = _s.Dialogs.SaveFile("Save the voice track", "WAV audio (*.wav)|*.wav", 1, folder, VoiceTrackFileName);
        if (path is null) return;
        if (!ConfirmCloningRun()) return;
        DubbingReport = string.Empty;
        await RunDubbingWorkAsync("Making the voice track", async ct =>
        {
            var (result, took) = await BuildVoiceTrackAsync(path, 1.0, ct);
            DubbingStatus = $"Voice track saved: {Path.GetFileName(path)} ({MediaItemLength(result.Length)}), {result.Spoken} lines spoken in {FormatEta(took)}.";
            SetStatus($"Voice track saved: {Path.GetFileName(path)}.", StatusKind.Success);
        });
    }

    /// <summary>
    /// The voice track, then the voice mixed over the original sound into a copy of the video as an extra English track.
    /// With <paramref name="presetOutput"/> set (guided-dubbing auto mode), the save-location prompt and the cloning
    /// confirmation are skipped — the dub is written to that path without asking, so a queue can run hands-free.
    /// </summary>
    /// <summary>Returns true only when the dubbed video was produced (false on any early return, cancel, or error).</summary>
    private async Task<bool> MakeDubbedVideoAsync(string? presetOutput = null)
    {
        if (PairedVideo is not { } video) return false;
        var ff = _s.Ffmpeg.Resolve(_s.Config.FfmpegPath);
        if (!ff.IsComplete)
        {
            SetStatus("ffmpeg is needed to add the voice to the video: set it in Settings > Engines & tools.", StatusKind.Error);
            return false;
        }
        // A smaller file only makes sense when the source has bitrate to spare; on an already low-bitrate video a
        // re-encode would only grow it (the new English track adds to the picture that's already small). In that case
        // fall back to a normal dub, so the "(small)" name never ends up on a file that isn't smaller.
        int? smallKbps = null;
        if (DubbingSmallFile)
        {
            long bytes = 0;
            try { bytes = new FileInfo(video.FullPath).Length; } catch (IOException) { } catch (UnauthorizedAccessException) { }
            smallKbps = DubPreview.SmallVideoKbps(bytes, video.Duration);
        }
        bool small = smallKbps is not null;
        var suggested = DubMixer.SuggestOutput(video.FullPath, small);
        var ext = Path.GetExtension(suggested);
        var filter = ext == ".mp4" ? "MP4 video (*.mp4)|*.mp4|Matroska video (*.mkv)|*.mkv" : "Matroska video (*.mkv)|*.mkv|MP4 video (*.mp4)|*.mp4";
        // During a guided-dubbing run the save location is decided up front (next to each original, automatic name), so
        // neither the save prompt nor the cloning confirmation interrupts the hand-off — in wait mode or auto mode.
        bool unattended = presetOutput is not null || GuidedDubActive;
        var output = presetOutput ?? (GuidedDubActive ? suggested
            : _s.Dialogs.SaveFile("Save the dubbed video", filter, 1, video.Folder, Path.GetFileName(suggested)));
        if (output is null) return false;
        if (!unattended && !ConfirmCloningRun()) return false;
        DubbingReport = string.Empty;
        var duck = SelectedDubbingDuck.Level;
        bool makeDefault = DubbingDefaultTrack;
        return await RunDubbingWorkAsync("Making the dubbed video", async ct =>
        {
            IReadOnlyList<string>? smallVideo = null;
            if (smallKbps is { } k)
            {
                smallVideo = DubPreview.SmallVideo(await EncoderAsync(ff.FfmpegPath!, ct), k);
                _s.Log.Info("Dubbing", $"Smaller file: the picture is re-encoded to at most 720 high at about {k} kbps, so the whole file comes out well under the original.");
            }
            else if (DubbingSmallFile)
                _s.Log.Info("Dubbing", "Smaller file asked for, but the video is already low-bitrate — a re-encode would only grow it, so a normal dubbed video is made instead.");
            var folder = Path.GetDirectoryName(output)!;
            var stem = Path.GetFileNameWithoutExtension(output);
            var voicePath = Path.Combine(folder, stem + ".voice.partial.wav");
            var bedPath = Path.Combine(folder, stem + ".sound.partial.wav");
            try
            {
                var started = DateTime.UtcNow;
                DubMixRequest request;
                if (duck == DuckLevel.Removed)
                {
                    // The voices separated (or taken from the last time), each line placed like the voice it replaces,
                    // then the sound without the voices where the English lines go.
                    var voices = await SeparatedVoicesAsync(video, ff.FfmpegPath!, 0, 40, ct);
                    var cues = Cues.Select(r => r.Cue).ToList();
                    var placement = new VoicePlacement(await Task.Run(() => DubBed.MeasureLines(voices, cues), ct), intonation: UseIntonation);
                    _s.Log.Info("Dubbing", "Lines placed like the original voices: " + placement.Describe() + ".");
                    // The voice-activity levels, built here from the separated voices so lines can be anchored to where
                    // the original voice really starts (the same levels are reused for the bed removal below).
                    var anchorLevels = await Task.Run(() => DubBed.VoiceActivity.Levels(voices), ct);
                    var anchorActivity = new DubBed.VoiceActivity(anchorLevels, placement.Usual);
                    var (track, _) = await BuildVoiceTrackAsync(voicePath, 0.5, ct, from: 40, placement: placement, anchorActivity: anchorActivity);
                    DubbingStatus = "Taking the original voices out under the English lines...";
                    var removal = new DubBed.Removal(track.Covered ?? Array.Empty<(TimeSpan, TimeSpan)>(), TimeSpan.Zero, DubBed.SampleRate, anchorActivity);
                    var bedProgress = new Progress<double>(f => { if (_dubbingLive) DubbingProgress = 90 + f * 5; });
                    await DubBed.WriteBedAsync(ff.FfmpegPath!, video.FullPath, 0, voices, removal, bedPath, video.Duration, bedProgress, ct);
                    _s.Log.Info("Dubbing", $"Original voices taken out in {removal.Spans.Count} stretches under the English lines ({TimeSpan.FromSeconds(removal.Spans.Sum(x => x.End - x.Start) / (double)DubBed.SampleRate).TotalMinutes:0.0} min); the rest of the sound is as it was. {removal.Extended} line ends stretched to follow the original voice ({removal.ExtendedBefore.TotalSeconds:0} s before lines, {removal.ExtendedAfter.TotalSeconds:0} s after, in all).");
                    request = new DubMixRequest(video.FullPath, voicePath, output, 0, duck, makeDefault, BedPath: bedPath, SmallVideo: smallVideo);
                }
                else
                {
                    // Speaking is most of the work: 90% of the bar, the mix the rest.
                    await BuildVoiceTrackAsync(voicePath, 0.9, ct);
                    request = new DubMixRequest(video.FullPath, voicePath, output, 0, duck, makeDefault, SmallVideo: smallVideo);
                }
                DubbingStatus = "Mixing the voice into the video...";
                double mixFrom = DubbingProgress;
                var progress = new Progress<double>(f => { if (_dubbingLive) DubbingProgress = mixFrom + f * (100 - mixFrom); });
                var mixed = await DubMixer.RunAsync(ff.FfmpegPath!, ff.FfprobePath!, request, progress, _s.Log, ct);
                var total = DateTime.UtcNow - started;
                DubbingStatus = $"Dubbed video saved: {Path.GetFileName(output)}, with the English voice-over as audio track {mixed.AudioTracks}{(makeDefault ? " (the default)" : "")}. Made in {FormatEta(total)}.";
                _s.Log.Success("Dubbing", $"Dubbed video saved: {output} ({mixed.AudioTracks} audio tracks, the English voice-over {(makeDefault ? "first choice" : "last")}{(duck == DuckLevel.Removed ? ", original voices removed" : "")}{(small ? ", picture re-encoded smaller (at most 720 high)" : "")}). The original video is unchanged.");
                SetStatus($"Dubbed video saved: {Path.GetFileName(output)}.", StatusKind.Success);
            }
            finally
            {
                foreach (var f in new[] { voicePath, bedPath })
                    try { if (File.Exists(f)) File.Delete(f); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        });
    }

    /// <summary>
    /// Speaks every line into <paramref name="path"/>, reporting into <paramref name="share"/> of the bar from
    /// <paramref name="from"/> (percent). With a <paramref name="placement"/>, each line at the level and side of the original voice (stereo).
    /// </summary>
    private async Task<(VoiceTrackResult Result, TimeSpan Took)> BuildVoiceTrackAsync(string path, double share, CancellationToken ct,
        double from = 0, VoicePlacement? placement = null, DubBed.VoiceActivity? anchorActivity = null)
    {
        var cues = Cues.Select(r => r.Cue.Clone()).ToList();
        var voice = SelectedDubbingVoice;
        float speed = (float)SelectedDubbingSpeed.Value;
        // Speech-anchoring: place each line where the original voice really starts (only with the separated voices, and
        // only when turned on). Clamped inside the cue and held off the next line by VoiceTrack.
        Func<Models.SubtitleCue, TimeSpan>? anchor = (anchorActivity is { } act && DubbingAnchorToSpeech)
            ? cue => act.SpeechStart(cue.Start, cue.End)
            : null;
        var options = new VoiceTrackOptions(speed, DubbingFit, PairedVideo?.Duration, Anchor: anchor);

        // Voice cloning: cut a reference clip per speaker from the video, then speak each line from its speaker's clip.
        // Cloning copies the original voice, so it can't be mixed with the Kokoro/Piper paths — it's its own engine here.
        if (IsCloningEngine)
            return await BuildClonedVoiceTrackAsync(path, share, ct, from, placement, cues, voice, speed, options);

        var tts = await EnsureKokoroAsync();
        options = options with { Concurrency = tts.Concurrency, Place = placement is null ? null : placement.Gains, Shape = placement is null ? null : placement.Shape, Rate = tts.SampleRate };
        var started = DateTime.UtcNow;
        _s.Log.Info("Dubbing", $"Voice track: {cues.Count} lines, {(UsingSpeakers ? $"{SpeakerRows.Count} speakers in their own voices" : "voice " + voice.Id)}, speed {speed:0.0#}, {(options.Fit ? "fitted to their time" : "not fitted")}{(placement is null ? "" : ", each at the level, side, distance and emphasis of the original voice")}, on {tts.DeviceLabel}, {tts.Concurrency} at a time → {Path.GetFileName(path)}.");
        bool finished = false;
        var progress = new Progress<EngineProgress>(p =>
        {
            if (!_dubbingLive || finished) return;
            DubbingProgress = from + p.Fraction * 100 * share;
            var elapsed = DateTime.UtcNow - started;
            var eta = p.Fraction > 0.02 ? TimeSpan.FromSeconds(elapsed.TotalSeconds * (1 - p.Fraction) / p.Fraction) : (TimeSpan?)null;
            DubbingStatus = $"Speaking {p.Message.ToLowerInvariant()}" + (eta is { } e ? $", about {FormatEta(e)} left" : string.Empty) + ".";
        });
        tts.TakeUsage(); // count from here
        var lineVoices = LineVoices();

        // Overflow Piper voices: when a cast has more speakers than Kokoro has distinct voices of a gender, the extras
        // were given Piper voice ids (piper-*). Load Piper only if the cast actually uses any, and speak each line with
        // the engine its voice belongs to, resampling Piper's 22.05 kHz output to the track's rate as it's written.
        var piperIds = (lineVoices?.Values ?? Enumerable.Empty<string>()).Where(IsPiperVoiceId).Distinct().ToList();
        IDubbingVoice? piper = piperIds.Count > 0 ? await EnsurePiperForCastAsync(piperIds, ct) : null;
        int trackRate = tts.SampleRate;

        var result = await VoiceTrack.BuildAsync(cues, (cue, s) =>
        {
            var id = lineVoices?.GetValueOrDefault(cue.Index) ?? voice.Id;
            if (piper is not null && IsPiperVoiceId(id))
                return Resample.Linear(piper.Speak(cue.Text, id, s), piper.SampleRate, trackRate);
            return tts.Speak(cue.Text, id, s);
        }, options, path, progress, ct);
        finished = true; // progress reported late must not overwrite the result
        var took = DateTime.UtcNow - started;
        DubbingReport = VoiceTrackReport(result, options.Fit);
        _s.Log.Success("Dubbing", $"Voice track made: {result.Spoken} lines spoken ({result.SpeechTime.TotalMinutes:0.0} min of speech) in {took.TotalMinutes:0.0} min"
            + (options.Fit ? $"; {result.SpedUp} said faster and {result.Stretched} also shortened to fit" : string.Empty)
            + (result.Anchored > 0 ? $"; {result.Anchored} moved onto where the original voice really starts" : string.Empty)
            + $"; {result.Silent} without words; {result.TooLong.Count} still longer than their time"
            + (result.LongestDelay > TimeSpan.Zero ? $", the most a line was pushed back {result.LongestDelay.TotalSeconds:0.0} s." : "."));
        if (tts.TakeUsage() is { } usage) _s.Log.Info("Dubbing", "Spoken: " + usage + ".");
        RememberSpeakers();
        foreach (var l in result.TooLong.Take(50))
            _s.Log.Detail("Dubbing", $"Line {l.Number}: {l.Speech.TotalSeconds:0.0} s of speech in {l.Slot.TotalSeconds:0.0} s (over by {l.Over.TotalSeconds:0.0} s).");
        return (result, took);
    }

    /// <summary>
    /// The voice track when the cloning engine is selected: each line spoken from its speaker's reference clip (cut
    /// from the paired video), the 22.05 kHz output resampled to the track rate. Cloning is slow and one line at a
    /// time; the same fitting, placement and reporting as the normal path apply.
    /// </summary>
    private async Task<(VoiceTrackResult Result, TimeSpan Took)> BuildClonedVoiceTrackAsync(string path, double share, CancellationToken ct,
        double from, VoicePlacement? placement, List<Models.SubtitleCue> cues, KokoroVoiceInfo voice, float speed, VoiceTrackOptions options)
    {
        if (PairedVideo is not { } video)
            throw new InvalidOperationException("Cloning copies voices from the video: pair the subtitles with a video first.");
        var ff = _s.Ffmpeg.Resolve(_s.Config.FfmpegPath);
        if (!ff.IsComplete)
            throw new InvalidOperationException("ffmpeg is needed to take the reference clips: set it in Settings > Engines & tools.");

        // Kokoro is the base engine (its rate is the track rate); cloning speaks only the in-scope lines, Kokoro the rest.
        var scopeSet = CloneLineSet();
        var cloneLines = new HashSet<int>(cues.Where(c => scopeSet.Contains(c.Index)).Select(c => c.Index));
        var kokoro = await EnsureKokoroAsync();
        int trackRate = kokoro.SampleRate;
        var cloneKeys = LineCloneKeys();
        var lineVoices = LineVoices();
        options = options with { Concurrency = 1, Place = placement is null ? null : placement.Gains, Shape = placement is null ? null : placement.Shape, Rate = trackRate };

        double prepShare = share * 0.1;
        var started = DateTime.UtcNow;
        bool finished = false;

        // Batch mode (new sidecar): the exe loads the model once and speaks all cloned lines in one run — the cloned
        // samples are made up front, then the track is assembled (fitting/placement) with Kokoro filling the rest.
        Dictionary<int, float[]>? clonedSamples = null;
        int cloneRate = trackRate;
        if (CloningSidecarStore.SupportsBatch && cloneLines.Count > 0)
        {
            var (refClips, workDir) = await CutCloneRefClipsAsync(ff.FfmpegPath!, video, from, prepShare * 100, ct, cloneLines);
            var batch = new CloningBatch(_s.CloningSidecar.ExePath, CloningDeviceArg, CloningTimesteps, workDir, m => _s.Log.Info("Dubbing", m), threads: CloningThreads, easeCpu: CloningEaseCpu);
            cloneRate = batch.SampleRate;
            var jobs = new List<CloningBatch.Job>(cloneLines.Count);
            foreach (var cue in cues.Where(c => cloneLines.Contains(c.Index)))
            {
                var key = cloneKeys.GetValueOrDefault(cue.Index) ?? CloneAllKey;
                if (refClips.TryGetValue(key, out var clip))
                    jobs.Add(new CloningBatch.Job(cue.Index.ToString(), clip, cue.Text));
            }
            double batchFrom = from + prepShare * 100, batchShare = (share - prepShare) * 0.85; // speaking is the bulk of the work
            DubbingStatus = $"Cloning {jobs.Count} lines (the model loads once, then speaks each)...";
            var batchProgress = new Progress<double>(f =>
            {
                if (!_dubbingLive) return;
                DubbingProgress = batchFrom + f * batchShare;
                var elapsed = DateTime.UtcNow - started;
                var eta = f > 0.02 ? TimeSpan.FromSeconds(elapsed.TotalSeconds * (1 - f) / f) : (TimeSpan?)null;
                DubbingStatus = $"Cloning line {(int)Math.Round(f * jobs.Count)} of {jobs.Count}" + (eta is { } e ? $", about {FormatEta(e)} left" : string.Empty) + ".";
            });
            var byId = await batch.SpeakAllAsync(jobs, batchProgress, ct, _s.CloningCache);
            clonedSamples = new Dictionary<int, float[]>();
            foreach (var (id, samples) in byId) if (int.TryParse(id, out var idx)) clonedSamples[idx] = samples;
            _s.Log.Success("Dubbing", $"Cloning (batch): {clonedSamples.Count} of {jobs.Count} lines spoken (reused from the cache where already done).");
            await Task.Run(() => _s.CloningCache.Prune());
            RaiseCloningCacheSize();
        }

        // Per-line engine (older sidecar): one exe process per line. Only loaded when batch isn't available.
        IDubbingVoice? clone = null;
        if (clonedSamples is null && cloneLines.Count > 0)
        {
            clone = await EnsureCloningCastAsync(ff.FfmpegPath!, video, from, prepShare * 100, ct, cloneLines);
            cloneRate = clone.SampleRate;
        }

        _s.Log.Info("Dubbing", $"Cloned voice track: {cloneLines.Count} of {cues.Count} lines cloned ({SelectedCloningScope.Label}), the rest Kokoro; {(UsingSpeakers ? $"{SpeakerRows.Count} speakers" : "one voice")}, quality {SelectedCloningQuality.Id}, speed {speed:0.0#}, {(options.Fit ? "fitted" : "not fitted")}{(placement is null ? "" : ", each placed like the original")}, mode {(clonedSamples is not null ? "batch" : cloneLines.Count > 0 ? "per-line" : "none in scope")} → {Path.GetFileName(path)}.");
        double speakFrom = from + (clonedSamples is not null ? prepShare * 100 + (share - prepShare) * 0.85 : prepShare * 100);
        double speakShare = clonedSamples is not null ? (share - prepShare) * 0.15 : share - prepShare;
        var progress = new Progress<EngineProgress>(p =>
        {
            if (!_dubbingLive || finished) return;
            DubbingProgress = speakFrom + p.Fraction * 100 * speakShare;
        });

        var result = await VoiceTrack.BuildAsync(cues, (cue, s) =>
        {
            if (cloneLines.Contains(cue.Index))
            {
                float[] samples;
                if (clonedSamples is not null) samples = clonedSamples.GetValueOrDefault(cue.Index) ?? Array.Empty<float>();
                else samples = clone!.Speak(cue.Text, cloneKeys.GetValueOrDefault(cue.Index) ?? CloneAllKey, s);
                return cloneRate == trackRate ? samples : Resample.Linear(samples, cloneRate, trackRate);
            }
            return kokoro.Speak(cue.Text, lineVoices?.GetValueOrDefault(cue.Index) ?? voice.Id, s);
        }, options, path, progress, ct);
        finished = true;
        var took = DateTime.UtcNow - started;
        DubbingReport = VoiceTrackReport(result, options.Fit);
        _s.Log.Success("Dubbing", $"Cloned voice track made: {result.Spoken} lines spoken ({result.SpeechTime.TotalMinutes:0.0} min of speech) in {took.TotalMinutes:0.0} min"
            + (options.Fit ? $"; {result.SpedUp} said faster and {result.Stretched} also shortened to fit" : string.Empty)
            + $"; {result.Silent} without words; {result.TooLong.Count} still longer than their time.");
        RememberSpeakers();
        return (result, took);
    }

    private static string MediaItemLength(TimeSpan t) => Models.MediaItem.FormatDuration(t);

    public static string VoiceTrackReport(VoiceTrackResult r, bool fitted = false)
    {
        var fit = fitted && r.SpedUp + r.Stretched > 0
            ? $"{r.SpedUp + r.Stretched} line{(r.SpedUp + r.Stretched == 1 ? " was" : "s were")} said faster to fit their time{(r.Stretched > 0 ? $" ({r.Stretched} also shortened a little, pitch kept)" : "")}. "
            : string.Empty;
        if (r.TooLong.Count == 0) return fit + "Every line fits in the time before the next one.";
        var worst = r.TooLong.OrderByDescending(l => l.Over).Take(5).Select(l => $"{l.Number} (+{l.Over.TotalSeconds:0.0} s)");
        return fit + $"{r.TooLong.Count} line{(r.TooLong.Count == 1 ? " runs" : "s run")} longer than the time before the next line{(fitted ? " even so" : "")}, so the line after waits for it"
            + $" (at most {r.LongestDelay.TotalSeconds:0.0} s late). The longest: {string.Join(", ", worst)}. The Log lists them all."
            + (fitted ? " Shortening the subtitle text, or merging it with the next line, helps those." : " Turn on fitting, or choose a faster speed.");
    }

    /// <summary>Runs the dubbing work. Returns true only when the work block ran to completion (no cancel, no error).</summary>
    private async Task<bool> RunDubbingWorkAsync(string what, Func<CancellationToken, Task> work)
    {
        _dubbingCts = new CancellationTokenSource();
        DubbingBusy = true;
        DubbingProgress = 0;
        DubbingStatus = what + "...";
        try
        {
            _dubbingLive = true;
            try
            {
                await work(_dubbingCts.Token);
                return true;
            }
            finally
            {
                _dubbingLive = false;
            }
        }
        catch (OperationCanceledException)
        {
            DubbingStatus = "Cancelled.";
            SetStatus(what + " cancelled.");
            return false;
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or InvalidDataException or UnauthorizedAccessException
                                       or System.Net.Http.HttpRequestException or ArgumentException)
        {
            DubbingStatus = ex.Message;
            SetStatus($"{what} failed: {ex.Message}", StatusKind.Error);
            _s.Log.Error("Dubbing", $"{what} failed: {ex}");
            return false;
        }
        finally
        {
            DubbingBusy = false;
            _dubbingCts.Dispose();
            _dubbingCts = null;
        }
    }

    private void RaiseDubbingSource()
    {
        OnPropertyChanged(nameof(DubbingSourceText));
        OnPropertyChanged(nameof(DubbingLanguageWarning));
        OnPropertyChanged(nameof(HasDubbingLanguageWarning));
        OnPropertyChanged(nameof(DubbingBlockedText));
        OnPropertyChanged(nameof(VoiceTrackFileName));
        OnPropertyChanged(nameof(DubbedVideoBlockedText));
        RelayCommand.Refresh();
    }

    private void InitDubbing()
    {
        DownloadTtsModelCommand = new AsyncRelayCommand(DownloadTtsModelAsync, () => !DubbingBusy && !HasTtsModel);
        OpenTtsModelsFolderCommand = new RelayCommand(() =>
        {
            Directory.CreateDirectory(_s.TtsModels.Folder);
            _s.Dialogs.OpenFolder(_s.TtsModels.Folder);
        });
        PreviewVoiceCommand = new AsyncRelayCommand(PreviewVoiceAsync, () => !DubbingBusy && (IsCloningEngine ? IsCloningReady : IsPiperEngine ? PiperVoiceReady : HasTtsModel) && PreviewText.Trim().Length > 0);
        StopPreviewCommand = new RelayCommand(() => _s.AudioPreview.Stop());
        UseSelectedLineCommand = new RelayCommand(() => TakeSelectedLine(force: true), () => SelectedCue is not null);
        MakeVoiceTrackCommand = new AsyncRelayCommand(MakeVoiceTrackAsync, () => CanMakeVoiceTrack);
        MakeDubbedVideoCommand = new AsyncRelayCommand(async () => await MakeDubbedVideoAsync(), () => CanMakeDubbedVideo);
        CancelDubbingCommand = new RelayCommand(() => _dubbingCts?.Cancel(), () => DubbingBusy);
        _previewText = "Hello. This is how I sound when I read your subtitles.";
        InitDubbingPreview();
        InitSpeakers();

        Cues.CollectionChanged += (_, _) => RaiseDubbingSource();
        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(HasDocument) or nameof(EditorLanguage) or nameof(EditorTitle) or nameof(PairedVideo)) RaiseDubbingSource();
            if (e.PropertyName is nameof(SelectedCue))
            {
                TakeSelectedLine(force: false);
                OnPropertyChanged(nameof(CanRedoClonedLine));
                RelayCommand.Refresh();
                if (IsCloningEngine && SelectedCloningScope.Id == "lines") { OnPropertyChanged(nameof(CloningEstimateText)); OnPropertyChanged(nameof(ClonedLineCount)); OnPropertyChanged(nameof(CloningCostRows)); OnPropertyChanged(nameof(HasCloningCostRows)); }
            }
        };
    }
}

using System.Collections.Generic;
using System.Linq;
using SubtitleStudio.Infrastructure;
using SubtitleStudio.Models;
using SubtitleStudio.Services.Batch;

namespace SubtitleStudio.ViewModels;

/// <summary>
/// Guided dubbing of a batch: instead of dubbing headlessly, each queued episode is loaded into the Dubbing tab one at
/// a time so the user keeps full control (speakers, voices, options) and quality. A banner on the Dubbing tab shows
/// which episode is up and what's next, with Next / Skip / Stop. The user can choose, on the Batch tab, whether Next
/// just loads the episode and waits, or loads and starts the dub straight away. After the last episode the app returns
/// to the Batch tab with a summary. No change to how dubbing itself works — this only drives the existing tab.
/// </summary>
public sealed partial class MainViewModel
{
    /// <summary>One episode in a guided-dubbing run: the video and the subtitle to dub (its translation, else transcript).</summary>
    private sealed record GuidedDubItem(MediaItem Video, string SubtitlePath);

    private List<GuidedDubItem> _guidedDub = new();
    private int _guidedDubIndex = -1;
    private int _guidedDubDone;

    /// <summary>True while a guided-dubbing run is in progress (the Dubbing-tab banner shows only then).</summary>
    public bool GuidedDubActive => _guidedDubIndex >= 0 && _guidedDubIndex < _guidedDub.Count;

    /// <summary>Load the next episode and start the dub at once; otherwise load it and wait for the user.</summary>
    public bool GuidedDubAutoStart
    {
        get => _s.Config.BatchGuidedDubAutoStart;
        set
        {
            if (_s.Config.BatchGuidedDubAutoStart == value) return;
            _s.Config.BatchGuidedDubAutoStart = value;
            OnPropertyChanged();
            SaveSettings();
        }
    }

    public string GuidedDubBannerText => GuidedDubActive
        ? $"Guided dubbing — episode {_guidedDubIndex + 1} of {_guidedDub.Count}: {_guidedDub[_guidedDubIndex].Video.Name}"
        : string.Empty;

    public string GuidedDubNextText
    {
        get
        {
            if (!GuidedDubActive) return string.Empty;
            int next = _guidedDubIndex + 1;
            return next < _guidedDub.Count ? $"Next: {_guidedDub[next].Video.Name}" : "This is the last episode.";
        }
    }

    public bool GuidedDubHasNext => GuidedDubActive && _guidedDubIndex + 1 < _guidedDub.Count;

    /// <summary>
    /// Can a guided-dubbing run be started. This is the cheap gate — the queue has included video episodes and nothing
    /// is busy — evaluated on every command requery, so it deliberately does NOT probe the disk for subtitles.
    /// StartGuidedDub does that once and reports if none qualify.
    /// </summary>
    public bool CanStartGuidedDub => !GuidedDubActive && !BatchBusy && !DubbingBusy
                                     && BatchRows.Any(r => r.Include && r.Item.IsVideo);

    public RelayCommand StartGuidedDubCommand { get; private set; } = null!;
    public AsyncRelayCommand GuidedDubNextCommand { get; private set; } = null!;
    public RelayCommand GuidedDubSkipCommand { get; private set; } = null!;
    public RelayCommand GuidedDubStopCommand { get; private set; } = null!;

    private void InitGuidedDub()
    {
        StartGuidedDubCommand = new RelayCommand(StartGuidedDub, () => CanStartGuidedDub);
        GuidedDubNextCommand = new AsyncRelayCommand(GuidedDubNextAsync, () => GuidedDubActive && !DubbingBusy);
        GuidedDubSkipCommand = new RelayCommand(GuidedDubSkip, () => GuidedDubActive && !DubbingBusy);
        GuidedDubStopCommand = new RelayCommand(GuidedDubStop, () => GuidedDubActive);
    }

    /// <summary>The included queued episodes that have a subtitle to dub (translation first, else transcript).</summary>
    private List<GuidedDubItem> BuildGuidedDubItems()
    {
        var items = new List<GuidedDubItem>();
        var target = BatchTarget;
        foreach (var row in BatchRows.Where(r => r.Include && r.Item.IsVideo))
        {
            var sub = (target is not null ? SeasonQueue.FindLanguage(row.FullPath, target) : null)
                      ?? SeasonQueue.FindTranscript(row.FullPath, SelectedTranscribeLanguage.Code, target);
            if (sub is not null) items.Add(new GuidedDubItem(row.Item, sub));
        }
        return items;
    }

    private void StartGuidedDub()
    {
        _guidedDub = BuildGuidedDubItems();
        if (_guidedDub.Count == 0)
        {
            SetStatus("No queued episode has a subtitle to dub yet. Transcribe/translate them first.", StatusKind.Warning);
            return;
        }
        _guidedDubDone = 0;
        _guidedDubIndex = -1;
        _s.Log.Info("Dubbing", $"▶ Guided dubbing started: {_guidedDub.Count} episode(s), {(GuidedDubAutoStart ? "load and start each" : "load and wait at each")}.");
        LoadGuidedDubEpisode(0);
    }

    private void LoadGuidedDubEpisode(int index)
    {
        if (index < 0 || index >= _guidedDub.Count) { FinishGuidedDub(); return; }
        _guidedDubIndex = index;
        var item = _guidedDub[index];
        try
        {
            var doc = _s.SubtitleFormats.Load(item.SubtitlePath);
            var video = Files.FirstOrDefault(f => string.Equals(f.FullPath, item.Video.FullPath, System.StringComparison.OrdinalIgnoreCase)) ?? item.Video;
            if (!Files.Contains(video)) Files.Add(video);
            LoadDocument(doc, video, selectIndex: 0);
            SelectedTabIndex = Tabs.Dubbing;
            RaiseGuidedDub();
            _s.Log.Info("Dubbing", $"Guided dubbing {index + 1}/{_guidedDub.Count}: loaded {item.Video.Name} with {System.IO.Path.GetFileName(item.SubtitlePath)}.");
            SetStatus($"Guided dubbing {index + 1} of {_guidedDub.Count}: {item.Video.Name} is loaded." + (GuidedDubAutoStart ? " Starting the dub..." : " Dub it, then press Next."), StatusKind.Info);
            if (GuidedDubAutoStart && CanMakeDubbedVideo) _ = AutoStartDubAsync();
        }
        catch (System.Exception ex) when (ex is System.IO.IOException or System.InvalidOperationException)
        {
            _s.Log.Error("Dubbing", $"Guided dubbing: couldn't load {item.Video.Name}: {ex.Message}");
            SetStatus($"Couldn't load {item.Video.Name}: {ex.Message}. Skipping.", StatusKind.Warning);
            LoadGuidedDubEpisode(index + 1);
        }
    }

    /// <summary>
    /// Auto-start mode: dub the loaded episode to a default output name (no save prompt), then advance only when it
    /// actually finished. A cancel (Stop or Cancel), a failure, or any unexpected error ends the run instead of
    /// barrelling on to the next episode — and the whole thing is guarded, so a throw from the dub can't crash the app
    /// through this fire-and-forget path.
    /// </summary>
    private async System.Threading.Tasks.Task AutoStartDubAsync()
    {
        bool ok;
        try
        {
            if (PairedVideo is not { } video || !CanMakeDubbedVideo) return;
            var output = Services.Dubbing.DubMixer.SuggestOutput(video.FullPath, small: false);
            ok = await MakeDubbedVideoAsync(output).ConfigureAwait(true);
        }
        catch (System.Exception ex)
        {
            _s.Log.Error("Dubbing", $"Guided dubbing: {PairedVideo?.Name} failed: {ex}");
            if (GuidedDubActive) EndGuidedDub($"Guided dubbing stopped after an error on episode {_guidedDubIndex + 1}: {ex.Message}");
            return;
        }
        if (!GuidedDubActive) return;                         // Stop was pressed during the dub
        if (!ok) { EndGuidedDub($"Guided dubbing stopped: episode {_guidedDubIndex + 1} didn't finish ({_guidedDubDone} of {_guidedDub.Count} done)."); return; }
        _guidedDubDone++;
        LoadGuidedDubEpisode(_guidedDubIndex + 1);
    }

    private async System.Threading.Tasks.Task GuidedDubNextAsync()
    {
        if (!GuidedDubActive) return;
        // Count this episode as done only if a dubbed video for it actually exists — pressing Next without dubbing
        // (or after a failed dub) shouldn't inflate the final tally.
        var expected = Services.Dubbing.DubMixer.BaseOutput(_guidedDub[_guidedDubIndex].Video.FullPath, small: false);
        if (System.IO.File.Exists(expected)) _guidedDubDone++;
        await System.Threading.Tasks.Task.CompletedTask;
        LoadGuidedDubEpisode(_guidedDubIndex + 1);
    }

    private void GuidedDubSkip()
    {
        if (!GuidedDubActive) return;
        _s.Log.Info("Dubbing", $"Guided dubbing: skipped {_guidedDub[_guidedDubIndex].Video.Name}.");
        LoadGuidedDubEpisode(_guidedDubIndex + 1);
    }

    private void GuidedDubStop()
    {
        if (!GuidedDubActive) return;
        // Actually halt the episode in flight (auto-start mode), not just prevent the next one.
        _dubbingCts?.Cancel();
        _s.Log.Info("Dubbing", $"Guided dubbing stopped at episode {_guidedDubIndex + 1} of {_guidedDub.Count} ({_guidedDubDone} done).");
        EndGuidedDub($"Guided dubbing stopped: {_guidedDubDone} of {_guidedDub.Count} done.", StatusKind.Warning);
    }

    private void FinishGuidedDub()
    {
        _s.Log.Success("Dubbing", $"Guided dubbing finished: {_guidedDubDone} of {_guidedDub.Count} episode(s) done.");
        EndGuidedDub($"Guided dubbing finished: {_guidedDubDone} of {_guidedDub.Count} episode(s) dubbed.", StatusKind.Success);
    }

    private void EndGuidedDub(string message, StatusKind kind = StatusKind.Success)
    {
        _guidedDubIndex = -1;
        RaiseGuidedDub();
        SelectedTabIndex = Tabs.Batch;
        SetStatus(message, kind);
    }

    private void RaiseGuidedDub()
    {
        OnPropertyChanged(nameof(GuidedDubActive));
        OnPropertyChanged(nameof(GuidedDubBannerText));
        OnPropertyChanged(nameof(GuidedDubNextText));
        OnPropertyChanged(nameof(GuidedDubHasNext));
        OnPropertyChanged(nameof(CanStartGuidedDub));
        RelayCommand.Refresh();
    }

    // ---- Session resume (crash recovery) --------------------------------------------------------------------------

    /// <summary>
    /// Captures a guided run in progress (dubbing or burned-in removal) so it can be offered back after a crash. Returns
    /// null when no guided run is active. Only the episode list, where it stopped, and how many are done are kept —
    /// finished outputs are detected on disk when it resumes, so nothing is redone.
    /// </summary>
    private Services.GuidedSession? CaptureGuidedSession()
    {
        if (GuidedDubActive)
            return new Services.GuidedSession
            {
                Kind = "dub",
                Videos = _guidedDub.Select(i => i.Video.FullPath).ToList(),
                SubtitlePaths = _guidedDub.Select(i => i.SubtitlePath).ToList(),
                Index = _guidedDubIndex,
                Done = _guidedDubDone,
            };
        if (GuidedBurnActive)
            return new Services.GuidedSession
            {
                Kind = "burn",
                Videos = _guidedBurn.Select(i => i.Video.FullPath).ToList(),
                Index = _guidedBurnIndex,
                Done = _guidedBurnDone,
                Combined = GuidedBurnCombined,
            };
        return null;
    }

    /// <summary>
    /// Puts a guided run back after a restore: rebuilds the episode list (dropping any file that's gone), lands on the
    /// episode it stopped on, and shows the banner. It always resumes in wait mode — a restored run never auto-starts a
    /// dub or removal, since no one may be watching. The user presses Next (or dubs/removes) to carry on.
    /// </summary>
    private void RestoreGuidedSession(Services.GuidedSession g)
    {
        if (g.Videos.Count == 0) return;
        // The files were re-imported at the start of the restore, so each episode should already be in Files.
        MediaItem? Resolve(string path) => Files.FirstOrDefault(f => string.Equals(f.FullPath, path, System.StringComparison.OrdinalIgnoreCase));

        if (g.Kind == "burn")
        {
            var items = new List<GuidedBurnItem>();
            foreach (var v in g.Videos)
                if (Resolve(v) is { } mi) items.Add(new GuidedBurnItem(mi));
            if (items.Count == 0) { SetStatus("The guided removal couldn't resume: its episodes are no longer available.", StatusKind.Warning); return; }
            _guidedBurn = items;
            _guidedBurnDone = System.Math.Min(g.Done, items.Count);
            GuidedBurnCombined = g.Combined;
            int index = System.Math.Clamp(g.Index, 0, items.Count - 1);
            _s.Log.Info("Remove", $"Resuming guided removal at episode {index + 1} of {items.Count} ({_guidedBurnDone} already done).");
            // Resume in wait mode regardless of the saved auto-start setting — nobody may be here to watch.
            LoadGuidedBurnEpisodeOnResume(index);
        }
        else if (g.Kind == "dub")
        {
            var items = new List<GuidedDubItem>();
            for (int i = 0; i < g.Videos.Count; i++)
            {
                var v = g.Videos[i];
                var sub = i < g.SubtitlePaths.Count ? g.SubtitlePaths[i] : null;
                if (Resolve(v) is { } mi && sub is not null && System.IO.File.Exists(sub))
                    items.Add(new GuidedDubItem(mi, sub));
            }
            if (items.Count == 0) { SetStatus("The guided dubbing couldn't resume: its episodes are no longer available.", StatusKind.Warning); return; }
            _guidedDub = items;
            _guidedDubDone = System.Math.Min(g.Done, items.Count);
            int index = System.Math.Clamp(g.Index, 0, items.Count - 1);
            _s.Log.Info("Dubbing", $"Resuming guided dubbing at episode {index + 1} of {items.Count} ({_guidedDubDone} already done).");
            LoadGuidedDubEpisodeOnResume(index);
        }
    }

    /// <summary>Like LoadGuidedDubEpisode but never auto-starts — used when resuming after a crash.</summary>
    private void LoadGuidedDubEpisodeOnResume(int index)
    {
        if (index < 0 || index >= _guidedDub.Count) { FinishGuidedDub(); return; }
        _guidedDubIndex = index;
        var item = _guidedDub[index];
        try
        {
            var doc = _s.SubtitleFormats.Load(item.SubtitlePath);
            var video = Files.FirstOrDefault(f => string.Equals(f.FullPath, item.Video.FullPath, System.StringComparison.OrdinalIgnoreCase)) ?? item.Video;
            if (!Files.Contains(video)) Files.Add(video);
            LoadDocument(doc, video, selectIndex: 0);
            SelectedTabIndex = Tabs.Dubbing;
            RaiseGuidedDub();
            SetStatus($"Guided dubbing resumed at {index + 1} of {_guidedDub.Count}: {item.Video.Name}. Dub it, then press Next.", StatusKind.Info);
        }
        catch (System.Exception ex) when (ex is System.IO.IOException or System.InvalidOperationException)
        {
            _s.Log.Error("Dubbing", $"Guided dubbing: couldn't load {item.Video.Name}: {ex.Message}");
            LoadGuidedDubEpisodeOnResume(index + 1);
        }
    }
}

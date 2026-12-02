# Changelog

All notable changes to Subtitle Studio, newest first. One entry per build.
The version is the `<FullVersion>` value in `src/SubtitleStudio/SubtitleStudio.csproj`.
This file is embedded in the app and shown under Help > Revision history, and CI fails if the
current FullVersion has no entry here.

## [1.0.0.131] - 2026-12-02

### Added
- Guided runs now resume after a crash. If the app stops partway through a guided dubbing or guided burned-in removal sweep, "Restore session after a crash" now offers the run back and lands you on the episode it stopped on, with the count of what's already done. Episodes still to come are brought back into the file list so the whole sweep continues, and already-finished dubbed/cleaned files are left alone. A resumed run always picks up in wait mode — it never auto-starts a dub or a removal with no one there to watch — so you press Next (or dub/remove) to carry on. The restore prompt lists the guided run alongside any editor, batch, or burned-in work it's offering back. (Session format version raised to 2; a session saved by this build won't be offered back by an older build.)

### Fixed
- A guided run (dubbing or burned-in removal) in auto-start mode can now be stopped, and can no longer crash the app. Previously, pressing Cancel during an auto-start episode would cancel that one but immediately load and start the next, and an unexpected error during a hands-free dub could bring the app down. Now: Stop halts the episode in flight and ends the run; a cancelled, failed, or errored episode ends the run instead of barrelling on; and any unexpected error is caught and reported rather than crashing.
- The "X of N done" tally at the end of a guided run now counts only episodes that actually produced an output. A failed or cancelled episode in auto mode, and pressing "Next" without dubbing/removing an episode, no longer inflate the count — an episode is counted only when its dubbed or cleaned file exists.

### Changed
- The Start buttons for guided dubbing and guided removal no longer probe the disk on every UI refresh to decide whether they're enabled; they enable as soon as the queue has video episodes, and the run itself reports if none have a subtitle to dub yet. Smoother on large queues.

## [1.0.0.129] - 2026-11-13

### Changed
- Guided burned-in removal now never prompts for a save location during a run. Like guided dubbing, the cleaned video is saved next to its original with the automatic "(no subs)" name — whether an episode loads and waits for you to press "Create video", or removes automatically — so the hand-off from the Batch tab is never interrupted by a dialog. (Removing a single video from the Burned-in tab outside a guided run still asks where to save, as before.) This also fixes a path bug in the auto-remove mode added in build 128, where the cleaned file could be written to the wrong folder.
- The Batch tab now reads as a numbered pipeline. The Start card moved above the optional stages and the steps are numbered top to bottom: 1 Files, 2 What to make, 3 Make the subtitles (the Start run), then the optional stages 4 Guided dubbing and 5 Guided burned-in removal. The header hint and each card explain the order — the optional stages run after the subtitles are made (burned-in removal cleans the source, so run it before dubbing if your videos have hard subtitles).

## [1.0.0.128] - 2026-11-13

### Added
- Guided burned-in removal for a batch. A new "Guided burned-in removal" section on the Batch tab cleans burned-in subtitles out of the picture one episode at a time, the same guided way as dubbing: each queued video is loaded into the Burned-in tab in turn, with a banner showing which episode is up and what's next, and Next / Skip / Stop. Because removing text repaints the picture, the default stops at each episode after Detect so you can check the subtitle area and run a 10-second preview before you commit — then press Next. Each cleaned video is saved next to its original (never over it), and an episode with no burned-in subtitles found is left untouched. An option lets each episode remove automatically right after detecting (faster, but nothing is checked first). Two modes: run removal as its own pass over the whole season (recommended — clean and verify first, then dub the cleaned videos), or removal + dubbing in one walk-through per episode, which starts guided dubbing automatically once the last episode is cleaned.



### Changed
- Guided dubbing no longer prompts for a save location at each episode. The dubbed video is saved next to its original with an automatic name (e.g. "Episode 3 (English dub).mkv"; a number is added if that name is taken, so nothing is overwritten). This applies through the whole guided run — whether an episode loads and waits for you to press "Make dubbed video", or starts automatically — so the hand-off to the Dubbing tab is never interrupted by a dialog. Dubbing a single video from the Dubbing tab outside a guided run still asks where to save, as before.

## [1.0.0.126] - 2026-11-12

### Added
- Guided dubbing for a batch. A new "Guided dubbing" section on the Batch tab dubs the queued episodes one at a time, keeping the full control (and quality) of the Dubbing tab. Press "Start guided dubbing" and each episode — its video and its translated (or transcribed) subtitle — is loaded into the Dubbing tab in turn, with a banner showing which episode is up and what's next, and Next / Skip / Stop. Dub each episode as you like — speakers, voices, remove-voices, intonation — then press Next; after the last one you return to the Batch tab with a summary. A Batch-tab option chooses whether each episode just loads and waits for you, or loads and starts the dub automatically (to a default output name, no save prompt). This is a guided, semi-attended workflow — not an unattended run — so casting and quality stay in your hands.

## [1.0.0.125] - 2026-11-12

### Changed
- The Log now tells the story of a batch run more clearly. A header line at the start says what the run will do — how many files and their total length, the transcription engine and device, the translation engine and target language, whether subtitles will be embedded, redo on/off, and the names list in use. Each pass (transcription, translation, embedding) is marked with a "— … pass —" line and, when it finishes, how long it took and what it produced. The translation engine actually used (on this PC, or DeepL) is recorded. Turn on "Show details" in the Log tab, or Copy the log, to see the full picture.

## [1.0.0.124] - 2026-11-12

### Added
- Batch can now add the subtitles into each video. A new "Add the subtitles into each video" option on the Batch tab runs a third pass after transcribe/translate: each file's subtitles (the translation, and the transcript when it's a different language) are added into the video as tracks, writing a new video beside the original — no re-encoding, so it's quick, and the original file is kept. It's skippable and resumable like the rest of the queue, and the queue remembers the choice if a run is interrupted. This is the first of several optional post-subtitle stages planned for Batch.

## [1.0.0.123] - 2026-11-11

### Changed
- DeepL Free plan allowance is no longer stated as a fixed number. DeepL's own Free plan limit has changed (now 1,000,000 characters a month for some accounts), so the app no longer hardcodes "500,000" in the DeepL descriptions or the limit-reached message. The real figure is read live from DeepL and shown on the DeepL card in Settings ("This month: X of Y characters used"), which already reflected the correct limit.
- Guided tour: the Translate step now names DeepL and the on-tab Engine box, instead of a vague "use an online service", so the first-run tour matches what the app does.

## [1.0.0.122] - 2026-11-11

### Added
- DeepL usage shown in Settings. The DeepL card in Settings > API keys now shows this month's character use against the plan's allowance (e.g. "This month: 120,340 of 500,000 characters used (24%)"), with a Refresh button. It updates when you save the key and whenever you press Refresh, so you can see how much of the Free plan's 500,000 characters is left before hitting the limit mid-job.
- Engine selector on the Translate tab. When more than one engine can translate (this PC, and DeepL with a saved key), the Translate tab shows an "Engine" box: pick "Ask each time" to get the chooser each time you press Translate, or pick an engine to use it every time without asking. It's the same remembered choice shown in Settings > Engines and tools, so changing it in either place keeps them in step, and choosing "Ask each time" is how you turn the remembered choice off.

## [1.0.0.121] - 2026-11-10

### Added
- DeepL online translation (optional). Save a DeepL API key under Settings > API keys and DeepL becomes a second Translate engine alongside the on-this-PC language model. When both can run, Translate (and Batch) ask which to use and can remember the choice — the same picker the app already uses. Translate still runs fully on this PC without a key; DeepL sends the subtitle text to DeepL's servers in exchange for fast, high-quality translation. A Free key (ending ":fx") uses DeepL's free endpoint and its 500,000-characters-a-month allowance; the key is DPAPI-encrypted like the others. Formatting (italics, speaker dashes, line wrapping, override tags) is preserved exactly as with the local engine, and name-consistency still runs over DeepL's output in Batch. Quota and rate-limit responses, a rejected key, and no-internet are reported plainly.

## [1.0.0.120] - 2026-11-09

### Fixed
- Burned-in removal no longer blurs scenes that have no subtitle. Two causes are addressed. First, the decision that a video's subtitles are white/yellow (which lets the remover work per frame and leave subtitle-free frames untouched) is now made from the brighter subtitle samples rather than the median — a few dim catches in a dark scene could drag the median down and wrongly switch the whole video to the fallback that blurs the band on every frame, including frames with nothing to remove. Second, even on the per-frame path, a busy picture (people walking, bright clothing, background highlights) could leave enough scattered bright specks in the subtitle band to be mistaken for text and filled; the remover now checks that the leftover pixels actually sit as a row on a baseline and span wider than one line is tall before treating a frame as having a subtitle, so scattered specks or a lone bright patch are left alone. A genuine short subtitle such as "Yes." still passes.

## [1.0.0.119] - 2026-11-04

### Added
- Season batch resume after a crash. If a batch (transcribe / translate a whole folder) is interrupted by a crash or a power cut, the next start now offers the queue back alongside the usual session restore — one prompt lists both. Choosing to restore puts the episode list and its options (spoken language, target language, redo) back on the Batch tab; you press Start to carry on. Episodes already finished are kept and skipped (their subtitles are read from disk), so the run continues from where it stopped rather than starting over. A batch that finished or was stopped on purpose is not offered back, and files no longer on disk are dropped from the restored queue.

## [1.0.0.118] - 2026-11-04

### Fixed
- The guided tour card and legend flyout were see-through (the page showed through them) and the tour's dim backdrop barely darkened the window. The onboarding colours were defined as aliases to the theme's brushes, which didn't resolve reliably when the theme dictionary is loaded on its own and left the card and scrim unpainted. They're now concrete colours per theme, so the card and legend are solid and the backdrop dims properly — in both light and dark.
- Tour and Settings text that still referred to the legend as a "❔" button now matches the toolbar's new grid icon, so nothing points at a question mark that isn't there.
- Wording that still called the toolbar legend a "❔ Legend" (in the tour's Settings and final steps, and the Settings > Behaviour caption) now just says "Legend button", matching the new grid glyph that replaced the question mark.

## [1.0.0.117] - 2026-11-04

### Fixed
- The guided tour card and the ❔ legend now follow the light/dark theme instead of staying dark. The onboarding colours were defined as fixed dark defaults that sat ahead of the theme in lookup order, so a light-mode window still drew a dark card; the colours now come only from the theme's own brushes, which switch live with the rest of the app.
- Legend icons render again. The legend rows used the app's icon glyphs but didn't set the icon font, so they showed as empty boxes; they now use Segoe Fluent Icons like the rest of the app, in the current theme's colour.

### Changed
- The legend toolbar button now uses a distinct "view all" glyph instead of a second question mark, so it no longer looks like a duplicate of the Help button beside it.

## [1.0.0.116] - 2026-11-03

### Changed
- Guided tour rebuilt on a shared onboarding framework (ported from Video Metadata Editor's OnboardingKit). The tour now dims the whole window with a backdrop and shows a centred card over it — and, importantly, it covers the window correctly whether the window is normal or maximised. The previous version was a separate top-level window positioned by hand, which sat offset and undersized when the main window was maximised; hosting the tour as an overlay inside the window fixes that. Each step still brings its tab forward behind the backdrop, and arrow keys move between steps (→ / Enter next, ← back, Esc skip).
- Onboarding helpers now share one master switch. Settings > Behaviour's first checkbox, "Show onboarding helpers (hints, legend, first-run tour)", turns the ⓘ hints, the new ❔ legend and the first-run tour on and off together. The separate "Show the guided tour on first run" still gates only the automatic first-run start, and replaying from the Help tab always works regardless of either.

### Added
- ❔ Legend button in the toolbar. Opens a flyout explaining the app's status icons and colours (the same reference that's on the Help tab). It hides when onboarding helpers are off.

## [1.0.0.115] - 2026-11-03

### Added
- Dubbing, re-clone a single line. If one cloned line comes out garbled, you can now redo just that line instead of re-running the whole dub. Select the line in the Subtitles tab and press "Re-clone the selected line" on the Dubbing panel: it cuts that speaker's reference clip, synthesises the one line fresh, replaces it in the cache under the same key, and plays the new take so you can judge it. Every other cached line is kept as-is, so the next dub or preview uses the new take with no other work. Available only with the cloning engine, once its sidecar is ready and a line is selected on a video-paired subtitle.
- Guided tour. A short, self-contained walk through the main tabs and what each does, shown as a single themed card over a translucent backdrop that dims the rest of the window to keep your focus on the card — "Step N of 9", a title and description, with "Skip tour", "← Back" and "Next →" ("Finish ✓" on the last step), matching Video Metadata Editor's tour. As you move through the steps, the tab each one describes is brought forward behind the backdrop, so you see the real tab while you read about it. It runs automatically the first time you open Subtitle Studio (this can be turned off under Settings > Behaviour) and can be replayed any time from the new "Replay the tour" button at the top of the Help tab.

### Changed
- Help tab, Dubbing tile now reads "Available" and describes the finished dubbing feature: a quick voice per speaker (Kokoro or Piper) or each speaker's cloned voice, speaker finding and gender voices, per-line timing, level/side/emphasis/intonation matching, original-voice removal, preview, cloning cost preview, resumable cloned dubs and per-line re-clone.

### Fixed
- Title bar showed a double space between "Subtitle Studio" and the version ("Subtitle Studio  v1.0.0 build 115"); it's now a single space.

## [1.0.0.114] - 2026-11-02

### Added
- Dubbing, cloning cost preview. With cloning and per-speaker voices, the panel now shows a "Where the time goes" breakdown — each speaker in scope with their line count and rough time, biggest first — so you can see what a long job is made of and untick the speakers that dominate it (their "Clone" box, in the Speakers list) to cut the time. Updates live as the scope, quality, ease-CPU and ticked speakers change.
- Dubbing, resumable / partial cloned dubs. Each cloned line is now cached (under models\tts\cloning\cache) keyed by its voice, text and quality, and written the moment the line finishes. So a cloned dub that's stopped partway, or re-run after an unrelated change, reuses every line it already spoke and only synthesises the rest — a big saving on long jobs where cloning is slow. The cloning panel shows how much is cached with a "Clear" button; the cache is pruned to a 2 GB cap (oldest first) after each dub. Changing a line's text, speaker or the quality naturally misses the cache and re-synthesises that line.



### Changed
- The firmware-safety option now keeps the voice model off the graphics card too, not just preview video. A third crash dump was the same AMD power-firmware fault (0x133, around the AMD CpmPowerGate / AmdPPM / ACPI wake routines) — the class of power-state deadlock the option is meant to avoid. Since that firmware chokes on the graphics card powering up and down, "Use the processor instead of the graphics card for dubbing" (renamed from the video-only wording) now also runs the Kokoro voice model on the processor via a CPU-backed device choice, so the card is left idle during dubbing rather than being spun up by DirectML. Video decode/encode on the processor (from build 112) and the preview-player release are unchanged. Off by default; the voice-model side, like playback, takes effect on the next run if the model is already loaded. This remains a trigger-avoidance safety net, not a fix for the firmware itself.

## [1.0.0.112] - 2026-11-02

### Fixed
- Dubbing, release the preview player when leaving the Dubbing tab. The dub-preview video player kept the clip loaded (and the graphics card's hardware video-decode block powered) after a preview, until the next preview replaced it. Now leaving the tab fully unloads it, so the GPU's video block isn't held awake into an idle/sleep transition. (Diagnosed from two crash dumps that were both AMD power-firmware bugchecks — DRIVER_POWER_STATE_FAILURE 0x9F and DPC_WATCHDOG 0x133 — firing on a device power-down shortly after a preview, not in the app.)

### Added
- A "Use the processor for preview video" safety option (Settings → Engines and tools → Video and stability), off by default. When on, preview playback decodes on the processor (hardware decoding off) and the preview render encodes with x264 instead of the AMD AMF graphics-card encoder — so neither of the GPU's video blocks is used, and they can't be left powered into the power-down transition that bugchecks on some AMD laptops (0x9F / 0x133 in the ACPI/power firmware). Slower previews, but a safety net; the encode side applies at once, the decode side after a restart. The real cure for the firmware bug is a BIOS / AMD chipset-driver update — this makes the app a far gentler trigger in the meantime.



### Added
- Dubbing, an optional "Ease off the CPU during cloning (slower, gentler on the system)" setting. Cloning is a long, all-core job; on a machine with firmware/driver fragility that sustained full load can contribute to instability (a DPC-watchdog bug-check seen in testing was in the motherboard's ACPI/embedded-controller driver, not the app — but heavy sustained load can expose such latent faults). When this is on, the cloning sidecar uses about half the processor's threads (passed to the engine) and runs at below-normal priority, so Windows schedules it around other work instead of pegging every core. Roughly 1.5× slower, reflected in the time estimate. Off by default — it doesn't slow cloning for anyone whose machine is fine. Works with the current bundle (no re-freeze); the thread count uses the batch jobs file's existing `threads` field.

## [1.0.0.110] - 2026-11-01

### Added
- Dubbing, the log now reports intonation. The placement summary (and the "Removed" dub/preview log) now ends with "N pitched to the original's intonation" when intonation transfer is on, counting the lines that had a pitch swing of at least a semitone worth following — the counterpart to the existing "N shaped to the original's emphasis". Build 109 applied intonation but never said so, so there was no way to confirm from the log that it ran; now there is. If this reads 0 on a Kokoro/Piper "Removed" run with intonation on, the contours are measuring flat and that's the thing to look at.

## [1.0.0.109] - 2026-11-01

### Added
- Dubbing, intonation transfer for the Kokoro and Piper voices (the last "Still to come" item). The quick voices read English with their own fairly flat melody, so against the original's delivery a dub can sound monotone. Now, with the original voices removed, the pitch rise and fall of the original line is carried onto the dubbed line — a question lifts at the end, a statement settles, a stressed word peaks — as a gentle, capped pitch glide (±3 semitones, heavily smoothed and slew-limited, so it reads as melody, not a wobble). It's the pitch analogue of the loudness "emphasis" the dub already does, and plugs into the same per-line shaping (intonation first on the dry voice, then emphasis, then depth). A checkbox "Match the original's intonation (Kokoro / Piper)" (on by default) controls it. Only in the "Removed" path (which separates the voice to read its pitch), and only for Kokoro/Piper — cloning already reproduces the original's intonation, so it's skipped there to avoid doubling it.
- Internal: `Intonation` (Measure a line's semitone-offset pitch contour via `Pitch.Track`; Apply it as a time-varying pitch shift built from the existing WSOLA time-stretch + resample), and a `Contour` on `LineLevel` measured alongside the loudness envelope.

## [1.0.0.108] - 2026-11-01

### Changed
- Dubbing, the miscast-line check is now a slider you control, not a fixed threshold. Build 107's fixed 45 Hz flagged far too many lines (87 on E03) because ordinary speech varies in pitch — questions rise, statements fall — so the warning was noise. The Speakers section now has a "Miscast check" slider: slide fully left to turn flags off, right to flag only the most unlike lines, with the default set lenient (90 Hz) so it isn't noisy out of the box. Moving the slider re-flags the shown speakers at once, so you can dial it to where only the real miscasts (a glass-muffled or wrongly-grouped line) show. The flagging detection and the representative-reference-clip fix from build 107 are unchanged underneath.
- Fixed the cloning log line that still said reference clips were cut "from each speaker's longest line" — since build 107 they're cut from each speaker's line nearest their typical pitch (the code was already doing this; only the message was stale).

## [1.0.0.107] - 2026-11-01

### Added
- Dubbing, better reference clips for cloning. A speaker's cloning reference clip was the speaker's longest line, which can be an atypical take — a line shouted, whispered, or (as in a scene behind a glass wall) muffled and pitched low — so the cloned voice copied that oddity. Now the reference is the line whose own pitch is closest to the speaker's typical (median) pitch, among their longer lines, so the clone copies the character's normal voice. Falls back to the longest line when per-line pitch isn't known.
- Dubbing, miscast-line flags. "Find the speakers" now keeps each line's own pitch and marks the lines whose pitch is far (≥45 Hz) from their assigned speaker's — a muffled, distant or emotional take, or a line the grouper split onto the wrong character. These are shown on the speaker in the Speakers list (and counted in the Log), because with cloning a mis-assigned line copies the wrong voice. Selecting such a line in Subtitles and setting its speaker here re-routes its cloned voice to the right character; the flags update as lines move. This is what caused "When is the surgery?" (spoken from behind glass) to clone in a lower voice — it had been grouped as a separate, lower speaker.

### Changed
- `SpeakerResult` now carries each line's median pitch (`LinePitchHz`) so the view-model can choose representative reference clips and flag outliers without re-analysing the audio.

## [1.0.0.106] - 2026-10-31

### Fixed
- Dubbing, speech-anchoring could drop a short line when the next line was almost adjacent. Anchoring only moves a line later, which shortens its slot (the time before the next line). The guard only kept the line 0.3 s off the next line's start, so for a line whose next line starts almost immediately after it, anchoring could shrink the slot to ~0.3 s — too little for the line's own speech — and the line was lost in the mix. Example: "When is the surgery?" (04:38.100–04:39.670) is followed by "Tomorrow." starting just 10 ms later; moving it onto the real speech left no room and the line went missing. Now the shift is bounded by the line's own slot: anchoring never eats more than 40% of the original slot and always leaves at least 0.7 s before the next line, so a moved line still fits. Lines with a roomy gap after them anchor as before.

## [1.0.0.105] - 2026-10-30

### Added
- Dubbing, speech-anchored timing now also works in the dub preview, not just the full dubbed video — so you can hear the effect in the fast preview loop instead of waiting for a long render. It turned out no offset juggling was needed: the preview rebases its lines to the stretch (LinesIn subtracts the start) and the separated voices begin at the same point, so the line times and the voice-activity levels are already in one timeline and SpeechStart lines up directly. The preview honours the "Place lines where the speech really is" option and "Removed" the same way the final dub does, and logs how many lines were moved onto the real speech.

## [1.0.0.104] - 2026-10-30

### Added
- Dubbing, speech-anchored timing (the "Still to come" roadmap item, now built). Subtitles are usually timed a little early — the cue appears before the actor speaks, especially when the voice is quiet or under music — so a dubbed line placed at the cue's start can land ahead of the voice it replaces. A new option, "Place lines where the speech really is" (on by default), moves each dubbed line to where the original voice actually begins within that line, using the separated-voices activity the dub already computes. The shift is bounded: never earlier than the subtitle's own start, and always held ~0.3 s off the next line so a line can't be pushed onto its neighbour. It applies to the dubbed video with "Removed" selected (the path that separates the voices, where speech can be detected); other paths place lines at the subtitle time as before. The Log reports how many lines were moved onto the real speech. Works for every engine — Kokoro, Piper and cloning.
- `DubBed.VoiceActivity.SpeechStart` finds the first speaking step inside a line's window (same level test and syllable-gap bridging the voice-removal uses), returning the subtitle start unchanged when no isolated voice is found, so anchoring never moves a line it isn't sure about.

### Changed
- The dubbing tab's "Still to come" note now points to the next planned item (intonation transfer for the quick Kokoro/Piper voices), since speech-anchored timing is done.

## [1.0.0.103] - 2026-10-30

### Added
- Dubbing, cloning now warns when it would fall back to one voice. When voice cloning is selected but no speakers are in use (not found, or "A voice for each speaker" is off), the cloning panel shows a note that the whole dub would be cloned from a single voice, and points to Speakers → "Find the speakers" + "A voice for each speaker" to clone each character in their own voice. (Per-speaker cloning itself was already correct — each speaker in scope gets their own reference clip and cloned voice; this just makes the one-voice fallback visible instead of silent.)

### Changed
- Dubbing, the step-2 single-line cloning preview now uses the batch sidecar too, the same engine as the dub preview and the full dub. Before, the left-side "Preview" still drove the old one-process-per-line path while the dub used batch; now both go through the batch exe (load the model once), so the engine is consistent and a repeated preview of the same voice skips the redundant per-line process. Falls back to the per-line path only on an older sidecar that doesn't support batch.

## [1.0.0.102] - 2026-10-29

### Changed
- Dubbing, cloning batch mode is now live. The engine points at the batch-capable sidecar (`cloning-v3`) and `SupportsBatch` is on, so a cloned dub now loads the 11.7 GB model once and speaks all in-scope lines in one run, instead of one process per line. Measured on a Ryzen 9 6900HX (CPU): a 2-line batch took 227 s ≈ a one-time ~130 s model load + ~48 s per line, versus ~130 s per line before — so once the model is loaded each line is roughly 2.7× quicker. A scene (~13 lines) is ~13 min, a line-range scope (~30) ~26 min; a whole 561-line episode is ~7.5 h (down from ~20 h), so scoped use (key speakers, or a scene) stays the practical way on a processor, while a CUDA machine is far faster still. The app auto-re-downloads the new sidecar because the bundle URL changed.
- The in-app cloning time estimate and the pre-run confirm are calibrated to those measured numbers (130 s load + 48 s/line at Balanced; Fast ~28 s/line, Best ~70 s/line), so the prediction matches reality rather than erring optimistic.
- The sidecar launcher now tolerates a UTF-8 BOM in the batch jobs file (reads with utf-8-sig), so a hand-written jobs file can't trip it; the app itself writes the file without a BOM regardless.

## [1.0.0.101] - 2026-10-29

### Added
- Dubbing, cloning batch mode (the real fix for cloning speed and the long-run crash). The app can now drive the cloning sidecar in a "load once, speak many" mode: it writes one job file for all the in-scope lines, the exe loads the 11.7 GB model a single time and speaks every line in one run, and the app reads the results back — instead of launching one process (and one model load) per line. On top of the single model load, lines that share a speaker reuse one pre-computed clone context, a second saving. This turns the dominant per-line cost (model load, ~130 s) into a one-time cost, so after the first line each line is just its synthesis time. It also removes the per-line process churn that caused the heap-corruption crash on long runs. Dormant until a batch-capable sidecar bundle is installed (`CloningSidecarStore.SupportsBatch`); until then the per-line path (build 100, hardened with retry/spacing) is used, unchanged. The time estimate and the pre-run confirm are batch-aware — when batch is active they show "the model loads once, then each line is quick" with a much shorter total.
- Internal: `CloningBatch` (drives the exe's `batch` command: writes the jobs file, streams `DONE <id>` progress, reads outputs, cancels by ending the one process) and a shared reference-clip cutter used by both the per-line and batch paths.

### Changed
- Cloning quality "Balanced" now maps to the IndexTTS default of 25 diffusion steps (was left to the model default); Fast stays 10, Best 40.

## [1.0.0.100] - 2026-10-29

### Fixed
- Dubbing, cloning long runs are hardened against the sidecar crash. A full cloned dub launches one `index-tts.exe` process per line, and on a long run one of those launches could die with a Windows heap-corruption exit code (0xC0000374) and abort the whole job. Now a failed line is retried once after a short pause (instead of silencing it or aborting), and a small gap (~0.4 s) is left between line launches so the OS reclaims the previous process's memory and handles before the next starts — which is what lets a many-line run get through. A line that still fails after the retry is left silent and logged, and the dub continues.

### Notes
- Root cause, for the record: the published IndexTTS CLI only has a one-line-per-process `synth` mode, so the ~11.7 GB model is loaded and torn down on every line — that's both why each line takes ~90–140 s (most of it model load) and why hundreds of launches build up pressure. The real fix is a batch/keep-loaded mode in the sidecar (load once, speak many, exit once), which needs a small custom entry script in the frozen exe and a re-freeze; that's planned next. This build makes the current per-line path survive a long run in the meantime.

## [1.0.0.99] - 2026-10-28

### Added
- Dubbing, cloning scope — clone only what's worth the wait. A real cloned line measured ~132 s on J's processor (~38× real-time), so a whole episode would be ~20 hours. Cloning now has a "What to clone" choice: **every line** (the whole dub), **only the speakers you pick** (tick "Clone" on each speaker in the Speakers list), or **only the selected line range** (a window around the line selected in the Subtitles tab). Lines outside the chosen scope are spoken by Kokoro at normal speed, so the slow cloning is spent only where it matters — e.g. clone the lead, Kokoro the extras. The dub preview, the voice track and the dubbed video all honour the scope and mix the two engines per line.
- Dubbing, cloning quality/speed selector — **Fast**, **Balanced** (default) or **Best**, wired to IndexTTS's diffusion steps (`--n-timesteps`): fewer steps are quicker and a little rougher, more are slower and cleaner. Applies to the preview and the full dub.
- Dubbing, cloning time estimate + confirm. The cloning panel shows a live estimate ("N lines to clone — roughly X on this PC"), updated as the scope, quality or picked speakers change. Starting a voice track or dubbed video whose estimate is over ~20 minutes now asks for confirmation first, so a long job is never launched by accident. (On an NVIDIA/CUDA machine the estimate is far shorter and the prompt rarely fires.)

### Changed
- The cloned dub mixes engines per line (cloning for in-scope lines, Kokoro for the rest) rather than cloning being all-or-nothing. Kokoro is the base (its rate is the track rate); cloned 22.05 kHz output is resampled to match, as the Piper overflow path already does.

## [1.0.0.98] - 2026-10-28

### Changed
- Dubbing, cloning engine points at the rebuilt sidecar bundle (`cloning-v2`), which fixes the missing-data-file crash (`contractions_dict.json`) the first bundle hit once the model loaded.
- The cloning engine now records which bundle URL produced the extracted copy. When the URL changes (a new release of the sidecar exe), the app treats the old extracted copy as stale and re-downloads the new bundle, overwriting it in place — no manual delete of the cloning folder between exe versions. A matching exe already on disk is still skipped, as before.

## [1.0.0.97] - 2026-10-28

### Added
- Dubbing, cloning now drives the actual dub, not just a single line. In build 96 the cloning engine was wired only into the small step-2 "Preview" (one typed line); the big "Preview the dub" and the saved voice track / dubbed video still used Kokoro even with cloning selected. This build routes the whole dub through cloning when it's the chosen engine: it cuts one reference clip per speaker from the paired video (each speaker's longest line, so the copied voice is a clean stretch), then speaks every line from its own speaker's clip, resampling the cloned 22.05 kHz output to the track rate. Line fitting, per-line placement (level/side/distance/emphasis) and the too-long report all apply as with Kokoro. So "Preview the dub," "Make the voice track" and "Make the dubbed video" all produce a cloned dub when Voice cloning is selected — the destination J asked for. Still slow on non-NVIDIA hardware and one line at a time; the warning says so. When no speakers have been found, one reference clip (the longest line overall) covers every line.

### Fixed
- Dubbing, the dub-preview description and status now say "cloned from the original" when cloning is selected, instead of naming a Kokoro voice.

## [1.0.0.96] - 2026-10-28

### Added
- Dubbing, voice cloning is now a selectable engine. The voice picker gains a third engine, "Voice cloning (slow, matches the original)", alongside Kokoro and Piper. Choosing it shows a per-machine warning: on a PC with an NVIDIA card it notes cloning runs on CUDA (fastest, but still slower than Kokoro); on anything else it says plainly that cloning runs on the processor and is slow — fine for a short clip or one speaker, a long job for a whole episode — with Kokoro and Piper staying the quick default. A "Download the cloning engine" button fetches the bundled IndexTTS sidecar on demand (the ~11.7 GB voice model downloads itself on the first line spoken). Preview speaks the line in the cloned voice: it cuts a short reference clip from the paired video — the selected line's speaker when speakers have been found, otherwise the longest line — and copies that voice. Full per-speaker cloned dubs (a reference clip per speaker across a whole track) come next; this build makes cloning real and previewable end to end. Opt-in and personal-use.
- The cloning sidecar download is now wired to its release (`CloningSidecarStore.BundleUrl`), so the engine downloads and runs; earlier builds were dormant until the exe was built and uploaded.

## [1.0.0.95] - 2026-10-26

### Added
- Dubbing, voice-cloning engine driver (internal, not yet user-facing): `CloningTts` — the piece that speaks a line by driving the bundled IndexTTS sidecar exe once per line (write the speaker's reference clip + text, run the exe, read its output wav back as samples), implementing the standard dubbing-voice interface so it plugs in like Kokoro/Piper. Output is 22.05 kHz and resampled to the track rate; one line at a time (cloning is heavy). Deliberately NOT added to the engine picker yet: the "Cloning" option will appear only together with the per-machine time/resource warning and the reference-clip step in a following build, so the engine is never selectable while it can't actually run. Still dormant until the exe bundle is built and its URL is set. Kokoro + Piper remain the default.

## [1.0.0.94] - 2026-10-26

### Added
- Dubbing, voice-cloning groundwork (internal, not yet user-facing): the download/locate layer for an opt-in voice-cloning engine (`CloningSidecarStore`). Cloning will run as a bundled no-install sidecar — a prebuilt IndexTTS exe the app drives like FFmpeg — downloaded on demand from a project release (the ~11.7 GB model is fetched by the exe itself on first run, not by the app). This build adds the store that downloads and extracts that exe bundle and locates it; it's dormant until the bundle URL is set (the exe is built once on Windows and uploaded). No engine picker entry or UI yet — those come next, with a per-machine time/resource warning, since cloning is high-quality but slow on non-NVIDIA hardware. Cloning stays opt-in and personal-use; Kokoro + Piper remain the default.

## [1.0.0.93] - 2026-10-25

### Fixed
- Build fix for 1.0.0.92: the Piper overflow code added a named local function typed with `SubtitleCue`, whose namespace isn't imported in that file, so CI failed to compile ("SubtitleCue could not be found"). Reverted to the inferred-type lambda the voice-track builder already used, so no extra import is needed. No behaviour change from what 1.0.0.92 intended.

## [1.0.0.92] - 2026-10-25

### Added
- Dubbing: Piper voices are now used as "extras" when a cast is larger than Kokoro can voice distinctly. Kokoro stays the default and is used for every speaker it can (15 female, 12 male distinct voices); only when a gender has more speakers than that do the overflow speakers get a distinct Piper voice instead of two characters sharing one Kokoro voice. The needed Piper voices are downloaded automatically before the track is built, loaded on the graphics card, and each overflow line is spoken by its Piper voice and resampled to the track's rate. On a normal-size cast nothing changes — Piper is never loaded. (Decided after build 91: Piper works but sounds more mechanical than Kokoro, so it earns its place only as overflow, not as a voice you'd pick over Kokoro.)

### Known limitation
- An overflow speaker's row in the Speakers list still shows a Kokoro voice in its dropdown (the row UI only knows Kokoro voices for now); the dub itself uses the correct Piper voice. Letting the Speakers list show and pick Piper voices is a later step.

### Notes
- Built and verified only via CI / first local run, as with all WPF changes (the dev container has no .NET SDK and the target is Windows). The overflow path (mixed Kokoro+Piper in one track, lazy Piper load, resampling) only exercises when a cast actually exceeds Kokoro's per-gender voice count.

## [1.0.0.91] - 2026-10-25

### Added
- Dubbing: an engine picker and Piper voice downloader in the Voice section. "Engine" chooses Kokoro (built in, 27 voices) or Piper (voices you download as needed). With Piper selected, a voice dropdown lists the curated Piper voices and a "Download this voice" button fetches the chosen one from Hugging Face on first use (verified against the repo's checksum), then Preview speaks the line in that voice. This is the first point where Piper is reachable from the UI — pick Piper, download a voice, press Preview to hear it. The full dubbed track and per-speaker voices still use Kokoro for now; letting speakers mix engines comes in a follow-up once Piper's quality is confirmed by ear.

### Notes
- This build couldn't be compiled in the dev environment (the project targets Windows/WPF and the dev container has no .NET SDK after a reset), so CI and the first local run are the compile gate as they are for all WPF/XAML changes. The new code follows the existing Kokoro paths closely; the one thing only a real run can confirm is that a downloaded Piper voice actually speaks and sounds acceptable with the app's own phonemes.

## [1.0.0.90] - 2026-10-24

### Added
- Dubbing, Piper engine (groundwork, not yet wired to the UI): the app can download Piper voices itself, like it downloads the Kokoro model. A curated set of English voices (`PiperVoices`) is fetched on demand from Hugging Face — the large model file verified against the repo's own checksum (no hashes baked into the app, the same mechanism the translation models use), the small config fetched directly (`PiperModelStore`). The config is parsed for the phoneme map, sample rate and inference scales (`PiperConfig`), the app's phonemes are turned into the voice's id sequence (BOS/EOS framed, pad between each, diphthongs kept whole), and the voice runs through ONNX Runtime on the graphics card (DirectML) or the processor (`PiperModel`), driven as a normal dubbing engine (`PiperTts`, implementing the build-88 interface). The phoneme bridge, catalogue, config parsing and id-sequencing are all tested; the ONNX inference and the final audio quality follow Piper's documented format but are first verified on a machine that has downloaded a voice (the dev build can't fetch one). No user-facing change yet — the engine picker and per-speaker wiring come next.

## [1.0.0.89] - 2026-10-24

### Added
- Dubbing, internal: a phoneme bridge (`PiperPhonemes`) that converts the app's own phonemizer output into the IPA a Piper voice expects — the groundwork to add Piper as a second voice engine *without* needing espeak-ng (an external tool the app's rules don't allow). Most of the app's phoneme alphabet is already IPA and passes through; a handful of one-character stand-ins (the diphthongs in "day", "my", "go", "now", "boy", the tap in "water", and a few rarities) are expanded to multi-character IPA. Verified over a real line plus the full stand-in set: every symbol maps, nothing is dropped (e.g. "Where do I go to get to the hospital?" becomes clean IPA). This resolves the make-or-break unknown for the Piper path; the remaining work (loading a Piper model, the final audio quality check) needs an actual Piper voice file. No user-facing change yet.

## [1.0.0.88] - 2026-10-23

### Changed
- Dubbing, internal: the voice engine is now used through an interface (IDubbingVoice) rather than the Kokoro class directly. The dubbing view-model and the voice-track builder no longer assume Kokoro specifically — the sample rate, device, concurrency, speaking and phoneme preview all go through the interface, and the voice track is written at the engine's own sample rate instead of a hard-coded 24 kHz. No change to behaviour or output; this is the groundwork so a second voice engine (a Piper-style ONNX model, or a cloning model) can be added later without touching the dubbing flow.

## [1.0.0.87] - 2026-10-23

### Fixed
- Transcribe: a loop stuck inside a single line is now collapsed. Whisper sometimes gets stuck and repeats a phrase several times within one segment ("I'm so sorry. Just a moment. I'm so sorry. I'm so sorry. I'm so sorry. I'm so sorry."). The existing repeat guard worked line-to-line, so a loop that lived inside one line's text slipped through. Each line's text is now split into sentences and a run of the same sentence is cut to at most two, so a real emphasis double ("No. No.") is kept but a stuck loop is trimmed. Helps any transcription, not just this one.

## [1.0.0.86] - 2026-10-22

### Added
- Dubbing, Speakers list: each speaker now shows a sample of their dialogue (their longest line) under the pitch and line count. This is the reliable way to catch a miscast the pitch can't: an older man with a naturally high voice measures in the female range (e.g. 240+ Hz) and gets cast female, with no acoustic tell — but his line ("Hey, come over here.") gives him away at a glance, so you can set his gender by hand (which is remembered for the show). Fixing the gender re-picks a voice of that gender automatically.

### Changed
- Dubbing, gender confirm: the "check gender" flag now also catches shaky short-speaker cases. Besides the core 140–185 Hz overlap band, a speaker with only a few lines (whose pitch is unreliable — short, often over music) is flagged across a wider 125–205 Hz band. Main characters, with many lines, are still only flagged when squarely in the overlap band, so the list isn't cluttered with false flags. (A high-pitched man well above the band still can't be caught by pitch — the sample line is what surfaces him.)

## [1.0.0.85] - 2026-10-21

### Fixed
- Dubbing voice: the ring that remained on brighter voices (the main female especially). A full-episode spectral sweep showed the sizzle isn't only the narrow 9.6 kHz line 1.0.0.83–84 chased — most of it is a broad, sustained fuzzy band across ~6.5–8 kHz, which sat below the 8 kHz low-pass and so survived, and which is louder on bright voices. The de-ring now keeps the 9.6 kHz notch but replaces the low-pass with a high-shelf cut above 6.5 kHz (−9 dB). A shelf, not a cut-off, because that band is also where the voice's sibilance ("s", "sh") lives: measured on a real voice it brings the sizzle band down ~6 dB and the 9.6 kHz line ~12 dB while softening sibilance only ~3 dB and leaving the voice proper (below 4 kHz) within hundredths of a dB. The metallic ring is gone across voices without lisping.

## [1.0.0.84] - 2026-10-20

### Fixed
- Dubbing voice: the last of the high-frequency ring. 1.0.0.83 notched it at 9.6 kHz, but the whine isn't at a fixed frequency — it drifts by voice between about 9 and 10.4 kHz, so a single narrow notch missed it on some lines and a little ring remained. The de-ring now also applies a gentle low-pass at 8 kHz, which removes the whole top end where the whine lives wherever it drifts, on top of the notch. Speech has almost no essential energy that high (only the faint air of "s"/"sh" sounds, measured down by well under half a dB), so the voice is unchanged; the ring is gone across all voices, not just the ones whose whine happened to sit at 9.6 kHz.

## [1.0.0.83] - 2026-10-20

### Fixed
- Dubbing voice: a faint high-frequency ring on the spoken voices, present since the very first dub. It turned out to be a fixed ~9.6 kHz whine the Kokoro voice model's vocoder leaves on every voice — in the raw TTS output, before any mixing, placement or emphasis, which is why it predated all of that. It's now notched out with a narrow band-stop filter as each line is generated: the tone is a fixed, narrow line high in the band, so a tight notch removes it while leaving the voice itself unchanged (speech has essentially no energy that narrow and that high — the measured change to the 200 Hz–4 kHz speech band is 0.00 dB). Applies everywhere the voice is made (preview and the full dub).

## [1.0.0.82] - 2026-10-20

### Fixed
- Dubbing, emphasis: a slight ringing on the spoken voices in 1.0.0.81. The within-line emphasis read a 16-point loudness curve from the separated voice and applied it as a gain, but with only light smoothing the gain could swing a few times a second (a separated voice has pauses and artifacts between points) — and a 3–8 Hz amplitude wobble is heard as roughness, not emphasis. Two fixes: the curve is now smoothed much more heavily (four passes) so it's a gentle arc rather than a flutter, and the applied gain is slew-limited (a one-pole smoother, ~80 ms) so it physically can't change fast enough to modulate the voice — even a jagged curve now moves the gain by a hair per sample. The emphasis itself is unchanged (still ±4 dB, still follows where the actor leans in); only the fast wobble is gone.
- Dubbing log: the "shaped to the original's emphasis" count was reporting every line (its threshold caught ordinary syllable variation). It now counts only lines with a real loudness swing (≥3 dB after smoothing), so the number means something.

## [1.0.0.81] - 2026-10-18

### Added
- Dubbing, emphasis: an English line now follows the *emphasis within* the Korean line it replaces — louder where the actor leaned in, softer where they eased off — not just the line's overall loudness. The shape of the original voice's loudness across the line is read from the separated voice (a short curve, relative to the line's own average, so it's emphasis and not overall level), then applied to the English speech as a gentle, slowly-varying gain stretched to the English line's length. Kept deliberately subtle — capped at ±4 dB and heavily smoothed — so it adds life without pumping or tremolo; a flat original line leaves the English untouched. It rides along with the existing "place each line like the original" (level, side, distance) and needs no separate switch. The dubbing log now also counts lines "shaped to the original's emphasis" (those with a real loudness swing to follow). All in-process, no outside tool.

## [1.0.0.80] - 2026-10-18

### Fixed
- Dubbing, depth: 1.0.0.79 set far too many lines "back in the room" (176 of 564 on a test episode) — a third of all dialogue got reverb. The distance test used absolute brightness thresholds, but voice separation darkens every isolated voice by an unknown amount, so an ordinary close line read as "dull → far". Distance is now judged against this episode's own voices: a line is distant only when it falls below the lower quartile of BOTH level and brightness among the episode's voiced lines (the 5th percentile is fully far), the two multiplied so a line at ordinary loudness can't be far however dull. This is self-calibrating — it adapts to whatever the separation produces — and bounds the flagged lines to the genuinely quiet-and-dull few rather than a third of the show.

## [1.0.0.79] - 2026-10-17

### Added
- Dubbing, depth: an English line now sits at the *distance* of the Korean voice it replaces, not just its loudness and side. A voice the original put across a room or down a hall — quiet and with its highs worn away — is given a little room (a short reverb) and has its own highs rolled off, so it sounds far rather than merely soft; a close, foreground voice is left dry and crisp. Distance is read per line from the separated voices (how far below the usual speaking level it sits AND how few highs it keeps — both are needed, so a voice that's just quiet but still bright stays close), and the effect comes on gradually with it. All done inside the app, no outside tool. The dubbing log now also counts how many lines were "set back in the room".



### Fixed
- Dubbing, smaller file: the "smaller" file is now genuinely smaller than the original. 1.0.0.77 fixed the error but used a quality target (CQP/CRF), which the AMD AMF encoder — and encoders in general on an already-compressed source — ignore for size, so the file came out *larger* than the original (548 MB vs 496 MB). The smaller file now uses a bitrate cap chosen from the source itself: the picture is re-encoded to about half the source's overall bitrate (held between a 500 kbps floor so 720p still looks decent and a 1200 kbps ceiling), and the original audio tracks are re-encoded to AAC 96k rather than copied — on a low-bitrate source the untouched audio was otherwise most of the file. On a ~496 MB / 65-min episode this lands around 390 MB. If the source is already so low-bitrate that even that can't shrink it, a normal dubbed video is made instead (the picture copied, not re-encoded larger), and the log says so rather than tagging a not-smaller file "(small)".

### Fixed
- Dubbing, smaller file: the "Invalid argument" error is really fixed this time. 1.0.0.76 moved the scaling to "-filter:v", but the AMD AMF encoder rejected that too. The picture is now scaled with a filter_complex that feeds a named pad into the encoder ("[0:v]scale=…[pic]" then "-map [pic]") — the exact graph the preview already uses on the card without trouble. Verified end-to-end: a 1080p source with two audio tracks re-encodes to a valid, smaller file, the picture at 720, both original audio tracks and the new English track kept.

## [1.0.0.76] - 2026-10-14

### Fixed
- Dubbing, smaller file: "FFmpeg stopped: Error opening output files: Invalid argument" when making a smaller dubbed video. The scale filter was given per output stream ("-vf:0 …"), which the AMD AMF encoder rejected. It's now "-filter:v" (the video stream, of which there is one to re-encode), which every encoder takes. Verified end-to-end: a 1080p source with two audio tracks re-encodes to a valid, smaller file with the picture at 720, both original audio tracks and the new English track kept.

## [1.0.0.75] - 2026-10-14

### Added
- Dubbing: "Smaller file (lower quality, re-encodes the picture)" when making the dubbed video. The picture is re-encoded at most 720 lines high at a modest bitrate (on the graphics card where there is one), instead of being copied as-is. For a 1080p source the file is roughly a quarter to a third the size, saved as "(English dub, small)". Off by default; copying the picture keeps full quality and is much quicker.

### Verified
- Dubbing, Speakers: the short-line gender fix (1.0.0.73) is working on E03. Measured against the original Korean, lines that came out in the wrong gender before (cues 15, 16, 20, 26) now come out male, matching the source. Two very short lines over music (cue 22 at 0.7 s, cue 24 at 1.3 s, both clearly male) still fall to a female speaker, because their own pitch over that short a clip and under music reads high; those are best fixed with "change who speaks this line" in the Speakers tab.

## [1.0.0.74] - 2026-10-14

### Added
- Dubbing, Speakers: a speaker whose voice pitch is borderline is flagged for you to confirm the gender. Pitch alone can't tell a higher-voiced man (older men especially) from a lower-voiced woman: on E03, about a fifth of the lines fall in the overlapping 140–185 Hz band, so some speakers were given the wrong gender and voice.
  - A speaker whose median pitch is in that band is marked "Check gender" in the Speakers list, with the warning colour, and the status line counts them ("2 have a borderline voice pitch"). Play their line ("Original") and set male or female; the show remembers it, so you confirm each person about once per series.
  - A speaker clearly male or clearly female isn't flagged. A gender you set by hand clears the flag and is never asked again.
  - "Ask me to confirm a speaker whose pitch is borderline" (in the Speakers card) is on by default; turn it off to let the pitch decide as before.
  - Measured on E03's original Korean: of 564 lines, 17% are clearly male (under 140 Hz), 48% clearly female (over 185 Hz), and 21% in the band where the two overlap — which is why this is worth confirming rather than guessing.

## [1.0.0.73] - 2026-10-14

### Fixed
- Dubbing, Speakers: short lines in a fast exchange no longer take the wrong gender. A line under 1.2 s has no reliable voiceprint, so it was given to the speaker of the nearest line in time. In a quick back-and-forth between a man and a woman, the nearest line is often the other person's, so a man's short line got a woman's voice.
  - Measured on E03 against the original Korean: cue 22 ("그러게", 99 Hz, clearly male) and cue 24 ("교수님 많이 반가우신가 보다", 116 Hz, male) are short lines that came out in a female voice in the dub.
  - A short line with its own clear pitch (enough voiced frames to tell male from female) now prefers the nearest neighbour whose speaker is the same gender, within 3 s. A line too short or too quiet to tell still takes the nearest, as before.
  - Verified by the measurement above and a test: a man's eight 0.8 s lines traded with a woman in a fast exchange all go to the male speaker; previously they scattered.

### Note
- Pitch near the 160 Hz male/female split (several E03 lines sit at 167–178 Hz) can still land either way; those are genuinely ambiguous from pitch alone. Correct any speaker's gender by hand in the Speakers list, which the show then remembers.

## [1.0.0.72] - 2026-10-14

### Fixed
- AI Transcribe: short dialogue is no longer marked as singing. On E03 (1.0.0.71) 7 lines of plain dialogue — "Hello.", "Oh, hello, Doctor.", "Sorry I'm late.", "Be jealous a lot." and others, all 1.2–4.8 s — were written between ♪ marks. A short exclamation over a sustained score holds one steady note long enough to look sung, and a ♪ line is left to the original in the dub, so its Korean stayed in instead of the English.
  - A line shorter than 5 s is now never marked sung, whatever its pitch. A sung passage worth leaving to the original (an OST over a scene) runs for several seconds; a one- or two-word line does not.
  - The real sung passage in the test scene (14 s) is still marked; a slow audiobook reading and all the test speech are not, as before.
  - This was found by running the app on E03 and reading the saved subtitles: every ♪ line was dialogue.

### Note
- Subtitles already saved with the mistaken ♪ marks keep them until re-transcribed. The ♪ can also be removed by hand in the Subtitles tab, or in the .srt file, before dubbing.

## [1.0.0.71] - 2026-10-13

### Fixed
- Dubbing, full dub: no more Korean just before or after an English line. The removal stretched over the voice only where it was within 20 dB of the episode's usual speaking level. A quiet speaker's first syllable, a breath before a line or a word fading out fell under that, and that sliver of Korean was heard around the English.
  - Each line is now judged by its own level: the voice counts as speaking within 30 dB of the line's louder part, never below −65 dB. Pauses of up to 150 ms between syllables are bridged (was 80 ms).
  - The fixed margins are wider: 0.2 s before a line (was 0.12) and 0.3 s after (was 0.2), with 60 ms fades (was 40).
  - Test: a breath at −52 dB before a −25 dB line and a word fading at −50 dB after it are now taken out with the line. With 1.0.0.70 both stayed.
- Dubbing: the change applies to "Hear the dub" and to the dubbed video. Making the dubbed video again reuses the separated voices, so it doesn't separate again.

## [1.0.0.70] - 2026-10-13

### Fixed
- AI Transcribe: subtitles no longer come up late after the second listen. On E03 (1.0.0.69) the second listen added 14 lines, 5 of them between 1:47 and 1:58, and some subtitles then appeared after their speech had started. There were three causes:
  - A line heard again could run past the stretch it was heard in: Whisper's times reach into the padding around the stretch. It is now kept inside that stretch, with 0.15 s to spare at each end, so it can't overlap the next line.
  - When two lines overlapped, the later one was moved to start where the earlier one ended, so it came up late. Now the earlier one ends where the later one starts. Only when that would leave the earlier one shorter than 0.3 s is the later one moved instead.
  - Lines whose voice starts before Whisper's time are moved back as far as 1.5 s (was 0.6 s), still never into the previous line's speech. Whisper Large v3 often starts a line late after a pause.
- Tested: an overlapping pair now keeps the later line's start; a line starting 1.2 s after its voice is moved back to the voice. The test scene (1.0.0.69) scores the same.

## [1.0.0.69] - 2026-10-13

### Added
- AI Transcribe: "Listen to the voices alone (catches background speech; takes the music out first)", on by default.
  - The music and effects are taken out first by the voice separation model the full dub uses (56 MB, downloaded the first time). Then the speech detector and Whisper hear the voices alone, so quiet speech under music and people talking in the background are found.
  - A whole episode's separated voices are kept in the temporary folder, so dubbing the same episode doesn't separate them again (and the other way round). Transcribing only a part separates just that part.
  - If the voices can't be separated (no internet for the download, say), it listens to the sound as it is and says so in the Log.
- AI Transcribe: a second listen. Speech the detector heard that no line covers is listened to again, each stretch on its own so louder speech nearby can't drown it out: people in the background, a line Whisper skipped, a hesitation before a line.
  - A line heard again that Whisper had already written within 2 minutes, over a stretch where nobody speaks, is moved to where it's really spoken. This is the "Coming from LA" kind of line that showed up at 0:35 instead of 1:19. Not yet seen on a real episode: the test scene didn't make Whisper misplace a line.
  - The Log lists what was added, moved or left out.
- AI Transcribe: sung lines are marked. A line whose voice holds steady notes and is mostly voiced (SingingCheck, on the pitch) is written between ♪ marks as song lyrics. It stays in the subtitles, and dubbing leaves it to the original. The second listen skips singing altogether.
  - Measured: 5 of 6 stretches of a sung song judged singing. None of the speech was: Kokoro lines, a real four-person recording, or a slow, even audiobook reading. That reading was judged singing by a first version of the check; it now counts how much of the voice is voiced as well.
- AI Transcribe: lines start where their voice starts. When the speech detector hears the voice begin a little before Whisper's time (a breath, an "uh", a quiet first syllable), the line starts there: at most 0.6 s earlier, and never inside the previous line's speech.
- AI Transcribe: "Write hesitations (음, 어, uh, um)", off by default. Whisper is given a short prompt of hesitations, for Korean, English, Japanese or Chinese, only in that language, so it writes them down; it usually leaves them out. On the test scene it found every line, but it also joined two people's lines into one, which is why it's a choice. When Whisper writes the prompt itself back out, that line is dropped.

### Changed
- AI Transcribe: stretches of speech more than 3 s apart are joined for Whisper by a 1 s pause instead of 0.3 s. Whisper's times can be half a second out. Across a short join, that could put a line in the stretch before, up to a minute earlier; in the longer pause it lands in the pause and goes to the right stretch.

### Measured
- A 100 s test scene: Kokoro dialogue over music; four people talking quietly in the background, 12 dB under the music; lines starting with "Um", "Uh" and "Hmm"; a 14 s sung passage. Transcribed with Whisper Base, in English, on this test machine's processor:
  - 1.0.0.68: 9 of 13 lines, 0 of the 4 background lines, average start error 0.36 s, the song written out as 2 lines of dialogue.
  - 1.0.0.69 with the voices alone: 12 of 13 lines, 3 of 4 background lines (the fourth was heard but misheard), average start error 0.23 s, the song's 3 lines marked ♪.
  - 1.0.0.69 on the sound as it is: 9 of 13 lines, 0 of 4 background lines. Separating the voices is what finds the background speech.
- Not yet measured on Korean or with Large v3. How much background speech is found, and how hesitations come out, can differ there.

## [1.0.0.68] - 2026-10-12

### Fixed
- Dubbing, full dub: Korean no longer comes through at the start of lines. On E03 (1.0.0.67) the original voices were taken out from 0.12 s before each subtitle, but Whisper's subtitles often start after the speaker does: a breath, an "uh", a quiet first word. Those first moments of Korean were left in. The removal now follows the separated voice itself:
  - If the original voice is already speaking just before a line, the removal starts where it starts, up to 1.5 s earlier.
  - If it carries on after the line, the removal runs on, up to 1 s.
  - A voice counts as speaking when it's within 20 dB of the usual speaking level, with dips under 80 ms (between syllables) bridged.
  - Voices further from any line, such as background chatter with no subtitle, are still left as they were.
  - The Log says how many line ends were stretched and by how much in all. "Hear the dub" does the same.
  - Test: a voice starting 0.6 s before its subtitle is now gone from its first moment (−14 → −97 dB); with 1.0.0.67 that 0.6 s stayed.
- The English line still starts at its subtitle's time. Starting it where the original voice starts is part of the coming timing work.

## [1.0.0.67] - 2026-10-12

### Added
- Dubbing, full dub: "The original voices: Removed (music and effects kept)" in step 4, the first choice. The voices are separated from the video's sound by an AI model running inside the app. Then they're taken out only where an English line replaces them:
  - From 0.12 s before each line to 0.2 s after (or to the end of its English speech, if that runs later). Lines less than 0.4 s apart are taken together, with 40 ms fades.
  - Everywhere else the sound is the original, untouched. Laughs, gasps, songs and background voices without subtitles stay, and the separation can't colour the music between lines.
- The separation model: UVR-MDX-NET Inst HQ 5, by the Ultimate Vocal Remover project (Anjok07 and aufr33; the UVR code is MIT-licensed, and the authors ask for credit). It comes from the sherpa-onnx project's release on GitHub as a single ONNX file (56 MB), downloaded the first time and checked against its SHA-256.
  - It runs through the app's ONNX Runtime on the graphics card with DirectML, or on the processor if the card can't run it.
  - The sound is cut into 5.8 s pieces, each turned into a spectrum and back in the app (a new FFT for its 5120-point size). The pieces' edges are dropped, so they join without seams.
  - Of the three models tried, it removed as much speech as the other two (Inst HQ 3 and Voc FT) and was a little cleaner on both speech and music, the smallest, and 20% quicker. Test: Kokoro lines laid 13 dB under a song's music, then separated again. About 89% of the speech came out with the voices; what stayed in the music was about 19 dB below the speech; the music kept was within 24 dB of the original (SDR).
  - Not yet measured on a real episode or on the graphics card. On this test machine's processor (one thread) it ran at about 0.8x real time; with all of a Ryzen 9's cores it should be several times faster. The Log reports the speed.
- The separated voices of an episode are kept in the temporary folder (SubtitleStudio\separated, about 0.7 GB an hour; the two most recent episodes). Making the video again, after editing the subtitles or changing voices, skips the separation. "Hear the dub" takes its stretch from them, or separates just its stretch when the episode hasn't been separated (a minute takes a few seconds).
- Each English line at the level and on the side of the voice it replaces, measured from the separated voices. Someone speaking quietly or off screen stays quieter; a voice on one side stays on that side.
  - Levels follow the original's ups and downs around its usual speaking level, softened to 80%, at most 12 dB below and 3 dB above. Measured on the louder half of each line, so pauses don't count.
  - Sides are softened to 70% and kept within 25° of centre.
  - Lines where no voice was found (more than 30 dB below the usual level, such as a line timed too early) are at the usual level, in the centre.
  - The voice track becomes stereo for this; "Voice track only" stays mono, as before.
- The Log shows the separation speed and device, how many lines are quieter or to one side, and how many stretches had their voices taken out.

### Changed
- Dubbing, step 4: the list is now "The original voices", with a line under it saying what the choice does. The "lower" choices work as before. "Coming in the next dubbing builds" now lists what's left: subtitles placed where the speech really is.

## [1.0.0.66] - 2026-10-12

### Fixed
- Dubbing, Speakers: men no longer get women's voices from memory. E03 with 1.0.0.65 found 10 speakers, 7 of them recognised from the people 1.0.0.64 had remembered. Those kept the voice remembered from the old, over-split result, whatever their pitch said now. Two men (151 Hz and 130 Hz) were spoken by bf_isabella and bf_alice, and two women shared af_heart. A remembered voice of the other gender, or one already used by someone who speaks more, is now replaced with a fitting voice. A voice chosen by hand in the Speakers list is still kept, and remembered as chosen by hand.
- Dubbing, Speakers: lines go to someone of the same gender. Every line from a small group went to the character it sounded most like, whatever the pitch, so E03's first line, a male driver's, was spoken by the lead woman. A small group, or a short line, now goes to the most alike speaker of its own gender. Gender is used only when the pitch can tell (at least 5 readings).
- Dubbing, Speakers: minor speakers keep their own voice. E03 has about 27 speakers, but 1.0.0.65 kept 10: groups under 5 lines and 12 s were all folded into the main characters. A smaller group with at least 2 lines and 3 s of speech is now a speaker of its own when it sounds like none of the characters (voiceprints under 0.4 alike). A group that sounds like one of them (0.4 or more) is that character. At most 24 speakers in all (was 16). The Log's grouping line shows the main and minor counts separately.
- Dubbing, pronunciation: "LA" and "L.A." are read as "L A", not as the note "la" or as "L" plus the article "a". Also spelled out: "ER", "ID", "PM", "TV", "DC", "NY" and "AI" written in capitals in a line that isn't all capitals; "the US"; "7 AM"; and dotted initials such as "U.S." or "a.m.". "it's about US" and shouted lines keep the word.

## [1.0.0.65] - 2026-10-11

### Fixed
- Dubbing, Speakers: far fewer speakers. On E03 (535 lines), 1.0.0.64 found 47: 15 of them with a single line and 26 with 5 or more, many with similar pitch. That is far more than the episode has, so main characters were split into several "speakers". Grouping now works in three steps:
  - Only lines of 1.2 s or more form the groups. Shorter lines give less reliable voiceprints.
  - Groups whose average voiceprints are clearly alike (0.5 or more) and whose pitch is within 40 Hz are joined: the same person split in two, for example in a quiet scene and over music.
  - Groups with at least 5 lines or 12 s of speech are kept as characters (fewer in short videos), at most 16. Every other line, from small groups or short lines, goes to the character it sounds most like.
  The Log now shows each step, for example "212 lines of 1.2 s or more grouped into 31; 24 after joining groups that sound alike; 12 big enough to be characters". On the four-person test recording all 10 stretches still go to the right person.
- Dubbing, Log: the preview line says whether each speaker had their own voice and whether lines were fitted (it always named the voice of step 2).

### Added
- Dubbing, Speakers: "Forget the show's speakers" clears the names and voices remembered for the show, after asking. 1.0.0.64 remembered 10 people from E03's over-split result; clear them before finding speakers again.

## [1.0.0.64] - 2026-10-11

### Added
- Dubbing, Speakers: a voice for each person, matching their gender. "Find the speakers" listens to the paired video and works out who says each line:
  - A voiceprint of each line's sound (WeSpeaker ResNet34-LM, trained on VoxCeleb, CC BY 4.0). It is 26 MB, downloaded once from the sherpa-onnx project on GitHub and checked against its SHA-256, and runs inside the app on the processor. The sound features it needs are computed in the app and match kaldi-native-fbank to within 0.0004.
  - Lines that sound alike are grouped. Lines under half a second, or without words, go to the speaker of the nearest line.
  - Male or female comes from the median pitch of each person's lines, split at 160 Hz.
  - Each person gets a different voice of their gender, the best voices to whoever speaks most.
  - On a real four-person recording (sherpa-onnx's diarization test, compared with its published answer), all 10 stretches went to the right person. On a test with six Kokoro voices, 5 groups came out, each a single person, except that two similar-sounding male voices were joined into one.
- Speakers list, to check and correct: rename a person; change their gender, which brings a voice of that gender; choose their voice; hear their longest line from the video ("Original") or one of their lines in their dub voice; join two speakers that are the same person ("Same as"); and change who speaks the line selected in the Subtitles tab.
- "A voice for each speaker" (on once speakers are found) is used by the voice track, the dubbed video and "Hear the dub". Off: everyone in the voice of step 2, as before.
- The people are remembered for the show (speakers\<show>.json next to the app), saved when a voice track or dubbed video is made. In the next episode, someone whose voice matches gets the same name and voice. People with fewer than 5 lines are only kept when they have been given a name.

## [1.0.0.63] - 2026-10-11

### Fixed
- Dubbing: the graphics card no longer waits for the processor. On E03 (1.0.0.62, 535 lines) the card spoke 178 lines at 1.28 s each and the processor 357 at 3.25 s each, four at a time. The card took a third of the lines, its fair share, but the whole track still took 5.8 min, about 3 times real time. Each device alone would have managed about 1.5 and 2.4 times, so nearly 4 together. The cause: lines were queued only as far ahead as there were lines at work (5), and written in order. A processor line at the head of the queue, taking 3.3 s, held back the next lines, so the card finished its line and sat idle. The queue now reaches four times further ahead (20 lines), with no more lines at work at once than before; lines are still written in order. Expected: about 4.4 min for E03 instead of 5.8 (estimated, not yet measured).
  - Also seen: on the card a line took 1.28 s with the processor busy, against about 0.8 s when the card was timed alone. The card's own work on the processor competes with the four processor lines. The next Log will show whether that changes now the card is kept busy.

## [1.0.0.62] - 2026-10-09

### Added
- Dubbing, "Hear the dub": a player in the tab, under the progress, for hearing a stretch of the dub before making the whole video. Choose 30 seconds, 1 minute or 2 minutes. It starts a second before the line selected in the Subtitles tab, or at the first line.
  - Only the lines in the stretch are spoken, with the voice, speed, fitting and level chosen on the left. They are mixed over the original sound exactly as the dubbed video will be, and rendered with the picture to a temporary clip: at most 720 lines high, quickly, with the graphics card's encoder when it has one.
  - It plays in the tab with play/pause, 2-second steps, back to the start of the stretch, and a slider. Times are shown in the video's own time.
  - Nothing is saved next to the video: the clip is in the temporary folder and is replaced by the next preview. Change the voice, speed or level and preview again to compare.

### Changed
- Dubbing, Log: after a voice track with the card and the processor together, the Log says how many lines each spoke and how long each took a line. On E03 the two together made 14.5 min of speech in 5.7 min, about 2.5 times real time. Measured one at a time they were 2.5 and 2.6 times real time, so together should have been about 5 times. These numbers should show whether the card got its share of lines, or whether the two slowed each other down.

## [1.0.0.61] - 2026-10-09

### Added
- Dubbing, fitting: a line too long for the time before the next one is said faster, up to 30% faster than the chosen speed. That sounds like someone speaking quickly, not like a sped-up recording. If it still doesn't fit, it is also made up to 15% shorter with its pitch kept (WSOLA time-stretch, in the app). A line that needs more than that is reported, and the next line waits for it as before. On a test of 30 lines given only 1.8 seconds each, lines running late went from 21 to 7, and the most a line was pushed back went from 15.6 s to 2.1 s. Whisper still understood every line. "Fit lines into their time" is on by default and can be turned off.
- Dubbing, into the video: "Make the dubbed video" speaks the lines, mixes the voice over the video's first audio track and saves a copy with the mix as a new English audio track ("English (AI voice-over)", AAC stereo, language eng). The original is turned down while the voice speaks and comes back up between lines. There are three levels, measured under Kokoro speech: a little lower (about 8 dB), lower (about 12 dB, the default), much lower (about 15 dB). Between lines the original sound is unchanged (within 0.1 dB in the test). The new track can be made the default one players start with (on by default). Picture, the original audio tracks and the subtitles are copied as they are, and the original video is never changed. The copy is named "Episode 3 (English dub).mkv" (MP4 stays MP4) and is checked before it takes its name. "Voice track only (WAV)" is still there for mixing elsewhere.
  - The mix is made in its own FFmpeg run, then copied in. When the two were done in one run, FFmpeg 6 ended the new track where the subtitle track first paused: 1.1 s into a 12 s test video.

### Changed
- Dubbing: the graphics card and the processor now speak at the same time, one line on the card and four on the processor. On the RX 6850M XT they measured 2.5 and 2.6 times real time, so together they should be about 5 times; this is estimated, not yet measured. The card is used whenever it is faster than real time. Lines are still placed in order. If the card fails on a line, the processor says that line and takes over from then on. The speed test runs once more on first load, as the remembered choice has changed.
- Dubbing, Preview: a single line goes to the graphics card, which is quicker for one line than the processor's share of two threads. At the card's measured 2.5 times real time, 2.4 s of speech should take about 1 s, against 2.3 s in 1.0.0.60 (not yet measured).

## [1.0.0.60] - 2026-10-08

### Changed
- Dubbing: the voices run on whichever is faster on this PC, the graphics card or the processor. Build 59 got the voice model onto the RX 6850M XT, but it was slower there. The preview took 1.7 s for 2.4 s of speech, against 1.2 s on the processor, and E03's voice track (535 lines, 14.7 min of speech) took 9.2 min, 1.6 times real time. Every line has a different length, and DirectML prepares its work again for each new size, so the card's speed doesn't help with short lines like these. The first time the model is loaded on a PC, both are now loaded and timed on the same four lines. The faster is kept, and the choice is remembered in models\tts\voice-device.txt; delete that file to measure again. The Log gives both speeds.
- Dubbing, processor: several lines are spoken at the same time, in about one thread per core (half the logical processors): 4 lines of 2 threads each on 16 logical processors. Kokoro's steps are small, so one line at a time can't keep 8 cores busy. The lines are still placed in order, and the track is byte for byte the same as one line at a time.

## [1.0.0.59] - 2026-10-08

### Fixed
- Dubbing: the voice model now runs on the graphics card. On an RX 6850M XT, DirectML stopped at Kokoro's first transposed convolution ("Non-zero status code returned while running ConvTranspose node /encoder/F0.1/pool/ConvTranspose"), and the app fell back to the processor, at about twice real time (2.4 s of speech in 1.2 s). The model has six such steps: three grouped ones that double the length, two in the generator that make it 10 and 6 times longer, and one in the inverse STFT. When the model is loaded for DirectML, each is rewritten in memory as the identical plain convolution: zeros are put between the input steps, the ends are padded, and the kernel is flipped. On the processor the rewritten model gives the same sound as the original, to within 0.0000014. The file on disk isn't changed, and the processor still runs the original.
- Dubbing, Log: when the graphics card can't run the voice model, the Log now gives DirectML's whole message, which was cut off before.

## [1.0.0.58] - 2026-10-08

### Fixed
- 1.0.0.57 didn't compile: the voice model download used HttpClient without importing System.Net.Http, which WPF projects leave out of their automatic imports. The test project now leaves it out too, so the same mistake fails there first. Otherwise this build is 1.0.0.57 unchanged (dubbing voices).

## [1.0.0.57] - 2026-10-08

### Added
- Dubbing tab, first of the four dubbing builds: English voices inside the app. It replaces the "coming soon" page.
  - Voice model: Kokoro v1.0 (82 million parameters, Apache-2.0) and its voices, 337 MB in models\tts. Downloaded once from the kokoro-onnx release on GitHub and checked against sizes and SHA-256 written into the app; an interrupted download continues. It runs with the ONNX Runtime already in the app: on the graphics card with DirectML, or on the processor if the card can't run it (a test word is spoken when it loads, and anything wrong falls back to the processor). The smaller int8 model in the same release isn't offered: with the app's ONNX Runtime it was three times slower on the processor and its speech came out broken.
  - Voices: 27 English voices, female and male, American and British, best first. Heart, Bella, Michael, Fenrir, Puck, Emma and George are marked recommended. Speed from 0.9 to 1.3. Preview speaks the line selected in the Subtitles tab, or anything typed, and plays it.
  - Voice track: every line of the open English subtitles is spoken and placed when its subtitle appears, as one 24 kHz WAV as long as the video ("Episode 3.en.voice.wav"). Sound labels like [door closes], (sighs) and song lines with ♪ are left out. A line that takes longer than the time before the next one is reported, and the next line waits for it rather than being spoken over it. Korean or other non-Latin subtitles are refused with "translate them into English first".
- Text to phonemes for the voices, in the app (no espeak or other program): a C# port of misaki, the phonemizer Kokoro was trained with, with its 183,000-word US dictionary embedded (1.4 MB). It handles plural, past and -ing forms, "the", "a" and "to" before vowels, numbers, years, ordinals, money, times, percent, and Dr./Mr./Mrs. Romanized Korean names are read by syllable ("Myeong-jin", "Seo-yeon", "Ji-hoon"), with Kim, Lim and Shin said the English way. Words found nowhere are read by spelling rules. On 16 test lines the output matches misaki's exactly.

### Not yet
- Fitting lines into their time, mixing the voice over the original sound, adding it to the video, and a voice per speaker come in the next three builds. British voices use American pronunciations for now.

## [1.0.0.56] - 2026-10-08

### Fixed
- Subtitles tab, Fix reading speed: pressing it again when no line has room left did nothing useful. It said "Lengthened 0 lines… 0 now read in time", yet still added an undo step and marked the subtitles as changed. On E03 the first press lengthened 76 lines (74 now read in time) and left 15 with no free time around them; the next three presses changed nothing. Now Fix tries on copies first. When nothing can change, it says how many lines are still too fast and that none has free time around it, and leaves the subtitles, undo and the unsaved mark alone.

## [1.0.0.55] - 2026-10-07

### Added
- Subtitles tab, Review translation: "Both languages in one file". It saves the translation with its original, line by line, as a new file. The open subtitles aren't changed. Two layouts, remembered between runs:
  - Original above the translation (SRT, the default). Both lines are in one subtitle at the bottom, with the original first in a softer colour (#E8E0B0) so the translation is read first. Plays everywhere: VLC, Plex, Jellyfin, TVs. Players that ignore colours show both in white. A short original split over two lines is put on one, to keep the block low.
  - Original at the top of the screen, translation at the bottom (ASS). The original is smaller and softer at the top; the translation stays at the bottom. This keeps long lines readable and the middle of the picture clear. It needs ASS: VLC, mpv, MPC-HC and Jellyfin show it as intended, while some TVs and Plex apps convert or ignore the positions.
  - The suggested name puts the translation's language first, then both: "Episode 3.en.ko-en.srt".
- Subtitles tab, Checks: lines too fast to read. The limits are characters a second, spaces included, with tags and line breaks left out. By language they follow the adult figures of Netflix's Timed Text Style Guides: English 20, Korean 12, Chinese 9, Japanese 4 (half-width characters count half). Other languages use 17, a common default. The Checks card says which limit applies, the line's warning gives its speed, and "Next problem" (F8) goes to it.
  - "Fix reading speed" lengthens the lines that are too fast into the free time around them: first later, up to a small gap before the next line, then earlier, down to the previous one. Never past 7 seconds. Lines with no room left stay listed, to shorten or merge by hand. One undo puts everything back.
- Settings, Subtitle checks: turn the reading-speed warnings off, or choose one limit for every language (12, 15, 17, 20 or 25 characters a second) instead of the one by language.

## [1.0.0.54] - 2026-10-07

### Added
- The script checks now cover 24 writing systems instead of three. Until now they only knew Korean, Japanese and Chinese characters; now they also know Cyrillic, Greek, Arabic, Hebrew, Thai, Devanagari, Bengali, Gurmukhi, Gujarati, Tamil, Telugu, Kannada, Malayalam, Sinhala, Georgian, Armenian, Khmer, Lao, Myanmar, Ethiopic and Tibetan. Latin-alphabet languages stay out of these checks: English words turn up in every language, and Spanish, French and German share an alphabet, so letters can't tell them apart. For those, the scene check and the line check after translating do the work.
  - Translate: words left in the original script are caught for any pair of languages and asked again, for example "Дмитрий said no." in an English translation, or Thai left in a Russian one. Latin letters are always allowed (names, brands).
  - Translate: when "From" contradicts the letters (Korean chosen for Greek subtitles), the letters win as before. For Cyrillic, Arabic and Devanagari, which several languages share, the model is told to translate from the language the text is in, rather than guessing which one. Japanese and Korean may contain Chinese characters without counting as a contradiction.
  - AI Transcribe: lines that mix two non-Latin scripts are listened to again for any pair (Cyrillic with Arabic, Hebrew with Greek...), not only Korean with Japanese or Chinese.
  - Review translation: questions ending in the Arabic, Persian and Urdu "؟", the Greek ";" or the Armenian "՞" are recognised, and a Greek translation may end in ";". Lengths are compared within each script. An English line kept in English inside Russian, Arabic or other non-Latin subtitles isn't flagged as untranslated.

## [1.0.0.53] - 2026-10-06

### Changed
- AI Transcribe: stretches in unclear chunks switch on the same rule as whole chunks. Build 52 switched four scenes on E03 (Japanese 30:09–32:02, 33:15–33:36 and 39:47–40:11, English 43:46–47:10), and the 30:09 scene now comes out as clean, short Japanese lines (cues 321–337). Inside unclear chunks, though, a stretch still needed 90%. The Japanese stretches there came out at 55–93% Japanese (28:03 at 56%, 41:08 at 88%, 53:34 at 87%), and the Korean stretches at 72–100% Korean. Now a stretch of 1.5 seconds or more switches when another language is its top choice at 50% or more. Whole chunks under 5 seconds still need 90%. With a language chosen in the list, it is still 95% throughout.
  - Not fixed by this: some Japanese lines around 27:45–28:08 (cues 300–304, "아타시노 코토 오보에테 마스요네?") are written in Korean letters, and Whisper hears those stretches as Korean (75–90%). The translation still understands them ("Do you remember me?"), so the English is right; only the transcript looks odd.

### Fixed
- Review translation: "much longer than the original" is judged against lines in the same script. Kanji are far denser than Hangul, so a Japanese line in a Korean file looked too long against the Korean lines: cue 329, "5時間23分" → "Five hours, twenty-three minutes.", was flagged and translated again for nothing. Lines are now compared with others in the same script (Korean, Japanese or Chinese characters, other). A script with fewer than 20 lines isn't judged. Digits count with letters, since translations spell numbers out.

## [1.0.0.52] - 2026-10-06

### Changed
- AI Transcribe: the scene check switches on the numbers E03 actually gave. Build 51's Log listed what Whisper heard in each chunk. Korean chunks came out at 95–100% Korean, and none was ever heard as another language. The Japanese scenes came out at only 56–70% Japanese (30:09–32:02 and 39:47–40:11) and the English speech at 74% English, below the 80% build 50 asked for, so most of the Japanese scenes stayed under Korean. Now a chunk of 5 seconds or more switches when another language is Whisper's top choice at 50% or more. Chunks under 5 seconds still need 90%. A chunk where the main language is unclear (E03's mixed chunks at 51–66% Korean), or where another language comes out under 50%, is still checked stretch by stretch.
  - With a language chosen in the list instead of "Detect automatically", another language still has to be 95% sure to override the choice. In a real test, a synthesized Korean voice was heard as Thai at over 80%, and an explicit choice shouldn't lose to that. For mixed-language episodes like Hyper Knife, keep "Detect automatically".
  - The Log's details also list the language of each stretch checked in the unclear chunks.
- Translate: fewer lines are translated again after the check. Build 51 translated 135 lines again on E03 (8:42), because every mismatch took its neighbours along. Many were short lines that say the same thing ("Yeah." / "Yeah."), which the check confuses with each other. Now only a real slip takes neighbours: two or more lines next to each other, each matched one line along the same way. Then the run, the line before it and the line after it are translated again. A single mismatch on its own is translated again alone. A slip that runs across two check questions is still seen as one.

## [1.0.0.51] - 2026-10-05

### Added
- AI Transcribe: lines that mix two scripts are written again. On E03 the scene check found the English award speech (43:46–47:10), and Whisper already writes the long Japanese scenes in Japanese. What was left were single lines where the language changed inside a stretch heard as Korean: "代사에 정보를 주장했습니다." (cue 454), "俺が 얼마나 찌그러졌나 확인하러 왔어?" (460), "韓 선생님 저예요。" (385), "市장 직장에서…" (337). A line with Korean letters together with Japanese letters or Chinese characters now has its own audio checked again, only between the languages its letters suggest (Korean, Japanese and, for Chinese characters alone, Chinese). If it sounds like another language, it is written again in that language at the same time. If it sounds like Korean after all, it is kept. The Log lists each line before and after.
- AI Transcribe: the Log's details list the language Whisper heard in each chunk, with how sure it was, for tuning the scene check.

### Fixed
- Review translation: a line spoken in English in Korean subtitles (the award speech, cues 389–390), kept in English in the translation, was flagged "Not translated". When most of the originals are in Korean, Japanese or Chinese, a line without those letters isn't flagged as untranslated any more.

## [1.0.0.50] - 2026-10-05

### Added
- AI Transcribe: scenes in other languages are written in their own language. Until now Whisper picked one language from the start of the speech and forced everything into it. The Japanese scenes in Hyper Knife E03 came out as Japanese squeezed into a Korean transcript, or as mixed lines like "代사에 정보를 주장했습니다." (cue 454). Now Whisper checks the language of every chunk of speech (up to about 28 seconds each) before transcribing:
  - A chunk it is sure about (80% or more; 90% for chunks under 5 seconds) is transcribed in that language.
  - A chunk it isn't sure about can hold two languages, for example one doctor speaking Japanese and another answering in Korean. Each stretch of speech in it of 1.5 seconds or more is checked on its own (90% sure), and the chunk is cut where the language changes. Shorter stretches go with their neighbours.
  - With "Detect automatically", the main language is the one of most of the speech, not just of its start.
  - When the language is chosen in the list, another language must be 95% sure before it overrides that choice for a scene.
  - The Log lists what was found, for example "Korean, with 3 scenes in another language: Japanese 21:03–22:41, ...".
  - On by default: "Scenes in other languages: write each in its own language" in step 1 of AI Transcribe (and used by Batch). The check costs one short pass per chunk, roughly half a minute for an hour-long episode on the graphics card (an estimate).
- Translate: the instructions tell the model that a few lines may be in another language than the subtitles' own (a scene in Japanese, say), and to translate those too.

## [1.0.0.49] - 2026-10-05

### Changed
- Translate: the check after translating asks a harder question. In build 48 the model answered y or n for each "original => translation" pair. On E03 it fixed cues 3 to 6, 11 and 24, but said y to cues 7, 9, 10 and 12 to 15, which had still slid by one ("안녕하세요" => "This is my son."). Seeing the pairs in order, it judged the flow rather than each line. Now it gets the original lines numbered and the translations lettered in shuffled order, and has to say which original each translation belongs to. A translation matched to another line is one that slid. The lines from the one before it up to the line it matched are then translated again one at a time, because the line before a slide usually took in its neighbour's words. Each check question also shows the original just before and after its lines, so a line that slid out of the question is caught too.
- Translate: the check also translates again, one at a time, any line that Review would flag as much longer than the original or as repeating the line before.
- Translate: if the check answers the same number for every line in a question, those answers are ignored. The model didn't do the task, and every line would otherwise be asked again.
- Translate: the Log shows how long the first translation took and how long the check and fixes took, separately.

## [1.0.0.48] - 2026-10-05

### Changed
- Translate: build 47's pinning is taken out again. Making the model copy each original line before translating it took 15:56 on E03 instead of 5:05, and lines still slid: Whisper had split one sentence over cues 3 and 4, the model translated the whole sentence on line 3, and lines 4 to 15 each took the meaning of the next one. Copying the line didn't stop that, so it was only cost. Translation is back to the faster numbered lines.
- Translate: the instructions now say plainly that a line can be only part of a sentence, and that each line's own words are translated on that line, even when that leaves half a sentence.

### Added
- Translate: a check after translating. The model reads each original line with its translation, 16 at a time, and answers only y or n: does this translation say what its own line says? A line marked n is translated again on its own, with the lines before it (including any just fixed) and the next three lines as context, and told it may be half a sentence. A slip like E03's cues 4 to 15 is caught line by line instead of carrying through the batch.
  - The Log lists the cues that didn't match and each change ("Cue 4: ... → ..."), and the summary line says how many lines were checked and fixed.
  - The check adds a short pass at the end of the progress bar. My estimate is about a quarter to a third more time than before build 47 (roughly 6½ to 7 minutes for E03), but my build-47 estimate was wrong, so the Log's time is the real answer.

## [1.0.0.47] - 2026-10-05

### Fixed
- Translate: a translation could slide one line along. On E03, cue 24 took in cue 25's "Boston", then cue 25 got cue 26's meaning ("I hear they won't announce it until next week") and cue 26 got a line from further on ("I did get things ready, just in case"). The grammar made sure every line got an answer, but not that the answer was for that line. Now each answer has to start with its own original line, copied exactly (the grammar forces the copy), before its translation: "25|금방 보스턴 갈 건데 뭐 하러. => I'm off to Boston soon, why bother?". A translation can't drift onto the next line any more.
  - The cost is speed: the model also writes each original line out again. Expect about 7½ to 9 minutes for an hour-long episode, instead of about 5 (an estimate; the Log shows the real time).
  - Lines asked again for leftover words use the same pinning.

### Changed
- Review translation: a suggestion that still has words in the original script ("Han 선생님 sent me a message.") is dropped when two clean ones came back, and otherwise shown last.

## [1.0.0.46] - 2026-10-04

### Fixed
- Review translation: comparing an original with its translation had the roles reversed. On E03, the unsaved Korean transcript was open and Episode 3.en.srt was chosen. The English was treated as the original, so 101 lines were flagged, most as "the original is a question; the translation isn't". Now, when the other file is in the language you translate into (Translate's "Into", English) and the open one isn't, the other file opens in the editor as the translation, with the open subtitles beside it as the original. If the open subtitles aren't saved, the app offers to save them first; otherwise they stay beside the translation, labelled "not saved" or "with unsaved changes".
- Review translation: short lines that naturally repeat ("가시죠." and "가자.", both "Let's go.") were flagged as "the same as the line before". Only lines of four words or more are checked for repeats now.

### Added
- Review translation: a new check for a translation much longer than its original, as when the model pulls the next lines into one (E01 cue 8: "환자 깨웁니다." came back as "Waking them up... to remove the tumor without damaging the language center, it's unavailable."). "Much longer" is judged against the usual length ratio of the file itself (three times or more, and at least 25 letters), so it fits any pair of languages. Files with fewer than 20 paired lines aren't judged.

## [1.0.0.45] - 2026-10-04

### Added
- Review a translation next to its original, in the Subtitles tab. After Translate the original appears automatically in an "Original" column beside each line. For a translation saved earlier (a Batch result, say), the new "Review translation" card offers the other-language files of the same video: "Episode.en.srt" finds "Episode.ko.srt". You can also choose any file. A translation made by the app pairs line for line; other files pair by time, so a line covering two originals shows both.
- Lines worth a look are flagged in the Original column, and the card counts them:
  - words left in the original script ("Han 선생님");
  - a line left untranslated or empty;
  - a line repeating the one before, although the originals differ;
  - a question that lost its question mark.
  "Next to check" (F9) goes through them. Flags update as you edit, and Undo restores them.
- Other translations for any line: select it, optionally write a note for the language model ("Han is a surname; 선생님 means Doctor here"), and press "Suggest translations". The model sees the lines before it (with their translations), the lines after it, the current translation and your note, and writes three differently worded translations. "Use" puts one in the line, and Undo puts the old one back. The note stays while you move between lines, and the model stays loaded, so the next line is quick. The show's names list goes to the model too.
- AI Transcribe, Translate and Batch wait while suggestions are being made (one model on the graphics card at a time).

## [1.0.0.44] - 2026-10-03

### Added
- Subtitles inside a video. Select a video in Source / Files and press "Subtitles inside". The window lists every subtitle track in it (language, format, name, default/forced/SDH), plus any Blu-ray .sup or DVD .idx/.sub files next to it. Each track can be opened in the editor (unsaved, paired with the video, ready to review or translate) or saved next to the video as "Name.language.srt" (ASS tracks as .ass, with .forced or .sdh when flagged). "Save all next to video" saves every readable track. When a file name is already taken, it asks before replacing; otherwise a number is added.
  - Text tracks (SubRip, ASS, MP4 text, WebVTT) come out exactly as they are, through FFmpeg. ASS keeps its styles and positions.
  - Picture tracks are read with Windows OCR, so no other program is needed. That covers PGS (Blu-ray) and VobSub (DVD), whether inside an MKV or as a .sup or .idx/.sub file.
    - The app decodes the pictures itself and separates the letters' fill from their outline and shadow. Each picture goes to the OCR as dark text on white, enlarged to a comfortable size.
    - Timings come from the track, so they're exact. Two-line subtitles stay two lines, and a subtitle shown at the top of the screen (a sign) keeps its place ({\an8}).
    - Pictures that discs send twice are read once. "|" read for a capital I is corrected, and so is a lone "l" for "I" in English.
    - The OCR language follows the track's language. If that language's Windows OCR isn't installed (Korean, for example), the window says so and tells you where to add it.
  - TV (DVB) picture subtitles are listed but can't be read yet; the window says so.
- Opening a .sup or .idx file as text now points to "Subtitles inside", instead of only saying it needs OCR.

### Changed
- Add subtitles to video: the result message now says plainly what happened: "Replaced Episode.mp4 (now with 1 subtitle track); the original is in the Recycle Bin." Before, it named the same file twice and sounded contradictory.

## [1.0.0.43] - 2026-10-03

### Added
- Add subtitles to a video as tracks. "Add subtitles to video" opens from three places: a video in Source / Files, "Add to video" in the Subtitles tab (the open subtitle, saved first, into its paired video), and right-clicking a file in the Batch tab.
  - Every subtitle file next to the video is offered (SRT, VTT, ASS, SSA, MicroDVD SUB; a VobSub .sub/.idx pair is not), and "Add a subtitle file..." adds others.
  - Each track gets a language, a name players show ("Korean", "English (Forced)", "English (SDH)", or your own), and the Default, Forced and SDH flags. The language, forced and SDH are read from the file name. The full track in your usual language (Settings > Output defaults) starts as the default, and only one track can be the default.
  - Uses FFmpeg without re-encoding. The picture and sound are copied as they are (checked bit for bit in testing), so it takes about as long as copying the file.
  - MKV keeps subtitles as they are: SRT as SubRip, and ASS/SSA with their styling and positions. Fonts and picture-based tracks (PGS, VobSub) already in the video are kept too. MP4 stores subtitles as plain text (mov_text). When the video or audio can't go into MP4 without re-encoding (Vorbis audio, for example), the window says so before you start, and suggests MKV.
  - The video's own subtitle tracks are kept unless you untick "Keep the subtitle tracks it already has". When a new track is the default, the old ones lose that flag.
  - The new video is saved beside the original ("Episode 1 (subtitles).mkv", or a name you choose), or it replaces the original, which then goes to the Recycle Bin. On a drive without a Recycle Bin, Windows asks before deleting it.
  - The new video is written under a temporary name and checked (all tracks there, nothing cut short) before it gets its real name. Only then does a replaced original go to the Recycle Bin. A failed or cancelled run leaves nothing behind.
  - The window lists what the video already has, and says what will be left out (for example, fonts in MP4).

### Fixed
- Batch: the include checkboxes were clipped. A checkbox without a label no longer reserves room for one, and the column is wider.
- Batch: a file that has been transcribed and is waiting for its translation now shows "Transcribed" instead of "Waiting".

## [1.0.0.42] - 2026-10-02

### Added
- Batch tab (after Translate): a season queue. Point it at a folder ("Add folder", drop it on the tab, or take the files listed in Source / Files) and it transcribes, then translates, every video or audio file in turn. Each file gets its subtitles saved next to it, named for Plex and Jellyfin ("Hyper Knife S01E03.ko.srt" and "Hyper Knife S01E03.en.srt", in the default output format from Settings). Files are queued in episode order (Episode 2 before Episode 10), and each one can be ticked or unticked.
- The queue uses the same spoken language, Whisper model, language model, device and names lists as AI Transcribe and Translate. "Translate into" can also be "Don't translate", for transcripts only.
- All files are transcribed first and then all translated, so each model is loaded once. Whisper's graphics memory is freed before the language model loads.
- Subtitles a file already has are not made again: an existing transcript is used, and an existing translation is left alone. The list shows this for each file before you start. Cancel (or closing the app) stops after the current step, and pressing Start again carries on with what isn't done. "Redo files that already have subtitles" makes them all again.
- A file that fails (unreadable audio, a translation error) is marked Failed with the reason, written to the Log, and the queue moves on. A file with no speech is marked Skipped and nothing is written.
- Names: each file uses its own show's names list (editable in the tab when all the files are from one show), with matching as set in Settings. When the queue finishes, look-alike names across the whole season are suggested, each with "Add to list". "Apply names to the translated files" then fixes the saved translations without translating again.
- Each file shows its step, its own progress and what it wrote, and the tab shows overall progress with the time left. Double-click a finished file (or right-click) to open its subtitles in the editor, or show it in its folder.

### Changed
- AI Transcribe and Translate wait while the Batch queue runs, and the queue waits for them, so only one model uses the graphics card at a time.
- The tab order is now Source / Files, Subtitles, Burned-in subs, AI Transcribe, Translate, Batch, Dubbing, Settings, Log, Help.

## [1.0.0.41] - 2026-10-02

### Fixed
- Translate: the last run on the Korean episode was sent as "from Assamese" (the Log says "516 cues from Assamese to English"). "From" had been changed, probably by the mouse wheel passing over the list. The model still read the Korean, but the Korean-only instructions (romanized names, 선생님 as Doctor or Teacher) were left out, which is why "Han 선생님" stayed in three lines. When the letters plainly contradict "From" (Hangul, Japanese kana, or Chinese characters only), the app now translates from the language the text is written in, and says so in the status bar and the Log. With "From" left as "As the subtitle says" and no language tag, the letters decide too.
- Help: Burned-in subtitles showed "Partial" and "Removal comes next", from before removal was added. It now shows "Available" and describes reading, removal and the keep list.

## [1.0.0.40] - 2026-10-02

### Added
- Translate: a names list for each show. One name per line, spelled the way you want it, and after "=" the other spellings to replace with it ("Choi Deok-gi = Choi Deok-hee, Choi Da-ki"). The show is taken from the file name ("Hyper Knife - S01E03 …" belongs to Hyper Knife), so every episode uses the same list. Listed names are given to the language model, so it uses those spellings from the start, and after translating every listed variant is replaced (upper or lower case, whole names only).
- Translate: name matching, on by default (Settings > Translate). After translating:
  - a spelling one letter away from a listed name becomes the listed name;
  - a spelling one letter away from another, much more common one (Ichiza once, Ichida three times) becomes the common one, when both have the same family name and are at least 5 letters long;
  - looser look-alikes are only suggested, never changed, because they could be two people. These are names with the same family name that sound the same in romanization (Choi Deok-gi / Choi Deok-hee / Choi Da-ki, Kim Myeong-jin / Kim Myung-joon). Names that only share a syllable (Gi-young, Kyung-hwa) are kept apart. Each suggestion has an "Add to list" button that adds it to the show's list.
  - Every change is listed in the Log ("Ichiza" → "Ichida" in 1 cue) and summed up in the tab.
  With matching off, only the list is used.
- Translate: "Apply names to the open subtitles" uses the list (and matching) on the subtitles in the editor without translating again, for example after adding a suggestion. One Undo puts them back.

## [1.0.0.39] - 2026-10-02

### Changed
- Translate: words left in the original script are caught. On the Korean test episode a few lines came back as "Han 선생님, it's me.", "Ichida 하루" or with Japanese katakana in them. A translated line that still has Korean, Japanese or Chinese letters (when translating into a language that doesn't use them) is asked again on its own, with a reminder to translate every word and write names in the target alphabet. If it is still not clean, the answer is kept and listed in the Log.
- Translate: clearer instructions for Korean: names in standard romanization and the same every time, forms of address translated (선생님: Doctor, Teacher or Sir by context; 교수님: Professor). The 8 lines before each batch now go along as context (was 6).
- Translate: what a language model adds and subtitles don't have is removed: markdown emphasis ("*you*"), and a speaker dash or "/" at the start of a line when the original line had none. Dashes the original had are kept.

### Fixed
- Translate: about 40 seconds of an episode's translation went on setting up the model's working memory twice for each batch. It is now set up once per batch.
- Translate: the Log no longer repeats the same two llama.cpp notices for every batch (86 lines for one episode). Each notice is logged once per run.

## [1.0.0.38] - 2026-10-02

### Fixed
- AI Transcribe: sentences came out one syllable per cue, spread over a minute or more (on the Korean test episode: "감 / 사 / 합 / 니다. / LA에 / 서 / …" across 52 seconds, "수 / 술 / 은 / 잘 / 끝 / 냈 / 어 / 요." across 45 seconds, about 15 places in all). Whisper sometimes gives one short line a time span that covers long stretches of music it never heard as speech. Its word times for Korean often can't be used (a syllable split across two tokens garbles both), so the text was shared out over the whole span. Then the 7-second limit kept cutting it, down to single syllables. Now:
  - without usable word times, the text is laid over the speech found from the segment's start, at a speaking pace (about 5 Korean syllables or 12 letters a second), stopping at the first long pause, instead of being stretched over everything the segment spans;
  - a cue that is only too long in time is split only between words, never into scraps of fewer than 8 columns; text is split between characters only when it is too wide for two lines (Chinese, Japanese);
  - a cue is held at most about as long as it takes to read: 1 second plus 0.12 seconds per column, within the 0.8 to 7 second range.
- AI Transcribe: a cue stayed on screen for 70 seconds ("도", 9:02 to 10:12) and another for 24. Whisper stamped the first word of the line at the end of the previous one. A first word more than 2 seconds ahead of the second is now moved up to it, and a cue ends where its last word ends (within the reading time above).
- Burned-in removal, keep list: "A.D. 24" in The Chosen wasn't kept (the Log showed "text kept in 0 frames"). Its thin serif strokes break apart in the cleaned-up image that OCR read, so nothing could be recognised. The keep list now reads both the picture itself (enlarged to the usual reading size) and the cleaned-up text, and a line found by either counts. Check a frame does the same, and reads the frame again when the list is changed.

## [1.0.0.37] - 2026-10-02

### Added
- Burned-in, step 4: a keep list. Text typed there, one entry per line, stays in the picture when the subtitles are removed: a title card, a channel name, a sign, a translator's note. Everything else in the subtitle area is removed as before. How it works:
  - Whenever the text in the area changes, the app reads that frame with Windows OCR (in the language chosen under Hardware and text recognition). While the text stays the same, it reuses that answer, so it takes about one reading per subtitle.
  - A line of text that contains an entry is left alone, with a small margin for its outline and shadow; the rest of the frame's text is still removed. If a subtitle and a kept caption are on screen together, only the subtitle goes.
  - Matching ignores upper and lower case, spaces and punctuation (OCR spacing varies, especially in Korean and Japanese), and forgives one misread letter per six in longer entries. Entries shorter than six letters must match exactly.
  - Check a frame shows whether the frame on screen has text from the list, so an entry can be tried before rendering. The list is saved with the settings.
  - The preview and the finished video say how many frames kept text and which entries were found; the Log lists each reading where something was kept.
  - It works when the text is found per frame (white or yellow subtitles, the clean-up option). With coloured subtitles the whole area is blurred, so the list can't apply, and the Log says so.

## [1.0.0.36] - 2026-10-01

### Fixed
- Build warning CS8602 (possibly null reference) in App.xaml.cs, where the app starts listening for files handed over by VME. The single-instance check is created before that point, so it never was null; the code now says so in a way the compiler can check.
- CI: the GitHub Actions steps moved to the versions that run on Node.js 24 (checkout v7, setup-dotnet v6, upload-artifact v7). GitHub is retiring Node.js 20 and was already forcing these steps onto Node.js 24 with a warning. Same steps, same inputs; nothing in the app changes.

## [1.0.0.35] - 2026-10-01

### Added
- Translate: the subtitles open in the editor into another language, with a language model running inside the app through llama.cpp (LLamaSharp 0.27.0). Nothing is uploaded and no other program is needed. The translation opens in the Subtitles tab as a new, unsaved subtitle with the same timings and the new language in its suggested file name, so it can be reviewed before saving. If the original isn't saved yet, the app offers to save it first, so a fresh transcription isn't lost. Progress shows the time left and the latest lines with their translations, and Cancel stops it.
- How it translates: cues go to the model 16 at a time, numbered, with the 6 lines before them and their translations as context, so names and tone stay the same through an episode. A grammar makes the model answer with exactly one numbered line per cue: it can't skip, merge or add commentary. A batch that comes back short is retried in halves, then line by line; a line that still fails keeps its original text and is listed in the Log. Positions ({\an8}), italics and two-speaker dash lines are kept; long lines are wrapped to two lines of 42 columns; music notes and lines with no words are left as they are.
- Language models: a list to download from Hugging Face. Gemma 3 12B is recommended (natural dialogue, good with Korean and Japanese, fits a 12 GB graphics card); Qwen3 8B and Gemma 3 4B are also offered. Downloads are checked against the size and SHA-256 Hugging Face publishes and continue where they stopped, like the Whisper models. "Use a model file" adds a .gguf you already have, after reading its header to make sure it is a chat model. Models are kept in models\llm next to the app.
- Runs on the graphics card through Vulkan, the same device chosen for AI Transcribe, otherwise on the processor. If the model doesn't fit in the graphics memory, part of it (then all of it) runs on the processor, and the app says so. The Log says which device was used, how many layers went on it, and how many cues a minute it translated. Only one model is kept in graphics memory at a time: Whisper's is freed before translating and the language model before transcribing.
- Which engine: the same "ask, or remember the answer" as AI Transcribe, for when an online translation engine is added; "Ask again" for it is in Settings, with the language models folder.

### Changed
- Help: AI Transcribe and Translate are now marked as available.

### Notes
- The EXE is larger: llama.cpp's Vulkan library alone is about 62 MB. The avx512 and multimodal builds that come with LLamaSharp are left out.
- When the translator starts, LLamaSharp asks Windows' "vulkaninfo" once if it is installed (it comes with some graphics drivers). The answer isn't used: the app chooses the library and the device itself.

## [1.0.0.34] - 2026-09-30

### Fixed
- AI Transcribe: finding the speech took almost 3 minutes on a 65-minute episode (167 s), longer than Whisper itself (87 s on the graphics card). The speech detector was given 8 processor threads, but it is a tiny network run tens of thousands of times one step after another, and sharing each step across threads cost far more than the step. Measured on the same audio: 8 threads 18 times slower than 1. It now runs on one thread: about 15 s for an episode, with exactly the same result.
- The Log no longer lists every stretch of speech the detector found (632 lines for one episode). The summary line ("Speech found in 632 places, 25:04 of 1:04:59") stays.

## [1.0.0.33] - 2026-09-30

### Fixed
- AI Transcribe wrote lines over music that nobody says. On the first full episode, the opening music came out as "다음 / 영상 / 에서 / 만나 / 요." (Whisper's "see you in the next video", learned from the end of online videos, one word per cue, twice), with a caption credit ("한글자막 by …") further on and a first cue held on screen for almost 10 seconds. Two changes:
  - A speech detector is now built into the app: Silero VAD, 885 KB, MIT licence, the version whisper.cpp converts. It finds where people are actually speaking and only that goes to Whisper. Build 32 judged by loudness, which counts music as sound. On a test clip of 20 s of music followed by speech over music, nothing is written over the music any more, and the speech under the music is all there and correctly timed. It takes about a second per hour-long episode. Cue edges are also trimmed to the detected speech. If the detector can't run, loudness is used as before, and the Log says which was used.
  - Whisper's well-known invented lines are left out, also when they come one word per segment: "다음 영상에서 만나요", "시청해주셔서 감사합니다", "구독과 좋아요", caption credits ("한글자막 by", "자막 제공", "Subtitles by the Amara.org community"), "Thanks for watching", and the same in Japanese and Chinese. Everyday words on their own ("감사합니다", "Thank you") are not touched. A cycle of lines repeated over and over is kept once. The Log says how many lines were left out.

## [1.0.0.32] - 2026-09-30

### Added
- AI Transcribe: turns the speech in a video or audio file into timed subtitles with Whisper, running inside the app through whisper.cpp (Whisper.net 1.9.1). Nothing is uploaded and no other program is needed except FFmpeg. The result opens in the Subtitles tab, unsaved, to review and save. Progress shows the time left and the last lines heard, and Cancel stops it straight away. You can:
  - pick the file and, when there are several, the audio track;
  - choose the language spoken, or let it be detected;
  - write the speech out in that language, or translate it into English subtitles as Whisper listens;
  - try just the first 2, 5 or 15 minutes before a whole episode.
- Whisper models: a list to download from whisper.cpp's page on Hugging Face. Large v3 Turbo is recommended for writing out speech, and Large v3 for English subtitles of other languages; compressed versions, Medium, Small and Base are also offered. Each download is checked against the exact size and SHA-256 that Hugging Face publishes, and a damaged one is deleted rather than installed. An interrupted download continues where it stopped. "Use a model file" adds a ggml-*.bin you already have, after reading its header to make sure it is a Whisper model. Models are kept in models\whisper next to the app. The tab warns when a model doesn't suit the task (Turbo for translating, English-only models, very small models).
- Runs on the graphics card through Vulkan (AMD, NVIDIA and Intel), otherwise on the processor. The app asks the Vulkan driver for the devices itself and points whisper.cpp at the graphics card, so on a laptop it won't pick the slower GPU built into the processor. The choice is in the tab and in Settings; a change takes effect after restarting the app. The Log says which device was actually used and how many times faster than real time it ran.
- Fewer Whisper slips (the Log says how much was left out):
  - long silences (2 s or more) are cut out before Whisper hears the audio, then the times are mapped back, so it no longer drifts across a pause, skips the next sentence or invents lines over silence;
  - lines Whisper itself rates as probably not speech (and isn't confident about) are left out;
  - a line repeated over and over when Whisper gets stuck is kept at most twice;
  - the language is detected once and kept for the whole file.
- Subtitle-shaped cues: long sentences are split at sentence ends or commas near the middle, each cue is at most two balanced lines of 42 columns (Korean, Chinese and Japanese characters count double), and no cue lasts more than 7 seconds. Splits are timed from the words' own timestamps where they can be trusted, cue edges are trimmed to where the sound is, and there are no overlaps.
- Which engine: when an online transcription engine can be used (its API key saved in Settings), the app asks whether to run on this PC or online, and can remember the answer ("Ask again" in Settings forgets it). No online engine is included yet, so for now it always runs on this PC without asking.
- Crash recovery also covers Transcribe: an interrupted one can be restarted from the restore prompt.

### Changed
- Settings > Engines and tools: the "Local Whisper (offline transcription)" box for an outside Whisper program is replaced by the AI Transcribe card (device, models folder, remembered engine), since whisper.cpp is now built in.

## [1.0.0.31] - 2026-09-30

### Fixed
- AI fill left faint ghost letters where bold text was removed from a dark, smooth background (the yellow "HollyMovieHD.Com" ad line at 34:29 in Episode 1). The model was given the text as letter-shaped holes, and on a dark, plain background it echoed those shapes back faintly. Where the picture around the text is smooth, each line is now repainted as one solid shape: the gaps between letters and words are closed, and the shape is grown by a few pixels so the text's soft rim isn't left behind (the model drew that out as a thin line). Over detailed pictures (faces, clothing, streets) nothing changes, and the real picture between the letters is still kept, because repainting it there makes the result less faithful. Where the two kinds of patch meet along one line, they now fade into each other instead of leaving a short vertical edge. On the saved 34:29 frame, the fine detail left behind the ad dropped from about twice the picture's own level to the same level as the picture above it. The two saved dialogue frames come out exactly as before.
- The Log's AI timing line says how many patches were repainted with the gaps closed.

## [1.0.0.30] - 2026-09-29

### Fixed
- A second line in another colour survived removal: for example, a website ad burned in with the subtitles, a white line ("Watch Movie, TV-Drama, Anime Online With English Subtitles") with a bold yellow web address under it ("HollyMovieHD.Com | GOHD.CC"). The text finder assumed one letter colour, took the most common one, and dropped anything else as bright background, so the other line was never found, read or removed. It now also accepts a second letter colour when that is clearly a subtitle colour (white or a strong yellow, not beige or skin), clearly different from the first, and a real share of the letters; the same letter-shape checks still apply. On a test frame with that layout, both lines are now found completely and removed with nothing left, and nothing outside the subtitle area changes. The real frames saved from the episode read exactly as before.

### Added
- Burned-in subs, step 3: "Leave out website ads (lines with a web address)", on by default. A reading with a web address in it (like HollyMovieHD.Com, GOHD.CC, www..., https://...) is left out of the extracted subtitle, so the ad's other line doesn't become a cue. The Log says how many were left out. Dialogue with dots ("5 p.m.", "3.5 million", "I want to. In fact...") is not affected. Detect's "Text found in the samples" leaves ads out too. The ads are still removed from the picture by step 4.

## [1.0.0.29] - 2026-09-29

### Added
- Crash recovery. While the app runs, the session is saved every few seconds whenever something has changed, and straight away when a Create video or Extract starts. It goes to subt_session.json next to the app, written to a temporary file, flushed to disk and then swapped in, so a crash or power cut mid-save leaves the previous copy intact. It includes:
  - the file list, the selected file and the open tab
  - the Burned-in video with its Detect result (no need to Detect again), subtitle area, clean-up, extraction speed, removal method and the frame being checked
  - the subtitle editor's document, cue by cue (times to the tick, tags, ASS styles), with its unsaved changes
  - a Create video or Extract that was running
- A normal close deletes the file. If it's still there at the next start, the app or the PC stopped unexpectedly, and a window lists what can come back: "Restore", or, when a Create video or Extract was running, "Restore and restart Create video" (the default), "Restore only" or "Start fresh". A job can't continue mid-way, but it restarts on its own; Create video goes to the same file, replacing the unfinished one, without asking for a name again. Files that no longer exist are reported. Hand-off files are imported after the restore.
- Settings > General: "Offer to restore my session after a crash" (on by default). Off, nothing is saved and nothing is offered.

## [1.0.0.28] - 2026-09-29

### Fixed
- AI fill quality, from the first full episode:
  - A kerb or a car door that "jumped" partway along the text. The text is covered by overlapping square patches, and each invents the hidden picture a little differently; the later patch simply overwrote the earlier one, leaving a straight vertical step. They now hand over gradually, but only in a narrow band (16 px at 256) at the middle of the overlap. A wide 50/50 blend would show both inventions at once, like a doubled passer-by. On frames saved from the episode, the step where one patch took over dropped from 3.7 to 0.6 and from 1.9 to 0.7 brightness levels, below the picture's own column-to-column detail (0.7 and 0.9). The hand-over adds under 0.1 to the picture's own detail.
  - A faint lighter rectangle, for example on a road. In a frame, patches with a smooth background got the ordinary fill while their neighbours got the AI, so the method changed at a patch edge. Now if any of a frame's patches needs the AI, all of them get it. This means somewhat more AI work on such frames; frames with only smooth backgrounds still skip it.
  - A faint outline of the letters. The AI's result can be slightly brighter or darker than the real picture right next to the text. That difference is now measured along the edge of the text, spread smoothly across the repainted area and mostly removed (60%: removing all of it made the edge smoother than the picture itself). On the saved frames, the step at the edge dropped from 2.6 to 1.2 and from 3.4 to 2.1, against 1.6 and 1.5 between neighbouring pixels of real picture.
- Not fixed: when there is detail the AI can't see (small figures walking behind the text), it still invents something, which can look smeared. That is the limit of the model.

## [1.0.0.27] - 2026-09-29

### Fixed
- "Text found in the samples" showed garbled lines ("T e surgery as as c ss", "Öoyjrul"). Detect reads its sample frames whole, before it knows where the subtitles are or what colour they are (that is how it finds them), and the list showed those first readings, background and all. Once Detect has found the area and the colour, each listed moment is now read again the way extraction reads it: the subtitle area at the reading scale, with the background clean-up for white or yellow text. The list shows one line per moment. Moments that don't read as a subtitle that way (a sign, a stray reading) are left out. On the test video, every line now matches the real subtitle at 97% or better. Detect takes a few seconds longer: one extra reading per listed moment.

### Changed
- AI fill: the sessions for 320- and 384-pixel patches (two-line subtitles) are built in the background right after the model loads. The first preview no longer pauses about 7 seconds for one partway through. Patches at other sizes keep running while they are built.

## [1.0.0.26] - 2026-09-29

### Fixed
- The before / after players (and any video opened paused at a time) showed black until Play was pressed. Each player started the video, jumped to the time and paused at once, before VLC had drawn a single frame. Now a player starts right at the time and plays silently until VLC reports a frame there, then pauses and settles on the exact time with the sound back on. That usually takes a fraction of a second. If VLC never reports a frame, it pauses anyway after 2 seconds, so it is never left playing. Pressing Play or moving the slider meanwhile works as expected.
- "Check a frame": the black bars on both sides of the enlarged text strip are gone. They were only the strip's backdrop, but looked like missing pictures.

## [1.0.0.25] - 2026-09-28

### Changed
- AI fill keeps the graphics card busier. Per the Log of the first full episode on an RX 6850M XT (71 minutes), about 13 of those minutes went to work the card waited for: text search, preparing and pasting patches, and reading frames.
  - The AI now runs as its own stage. Text search and the ordinary fill for the next batch of frames happen while the card repaints the current one. There are four batches in flight (reading, text, AI, writing), up from three.
  - Inside the AI stage, the patches for the next model call are prepared while the card runs the current call, and results are pasted back on all processor threads (one frame per thread, in order within a frame).
  - AI batches hold up to 32 frames (was 16), limited by memory rather than by the number of processor threads, so fewer model calls are padded with blank patches.
  - A 320-pixel patch size sits between 256 and 384, for text a little too tall for 256, at about 60% of the 384 cost.
  - On graphics cards with 10 GB or more, the first load also measures 16 patches per call. It's kept only if it's at least 10% faster per patch. The remembered choice is measured again once because of this.
- The Timing line in the Log shows the stages separately (text stage: waiting for frames, text search, waiting for the AI; AI stage: busy, graphics card time, waiting for the encoder), and how many patches ran at each size.

## [1.0.0.24] - 2026-09-28

### Fixed
- 1.0.0.23 fell back to the processor ("Non-zero status code returned while running Sub node ... The parameter is incorrect"), so a 10-second preview took 8 minutes. Besides its inputs and output, the model file records the shape of every intermediate step (18,077 of them), all worked out for 512 × 512. The processor ignores those records, but DirectML checks each step's result against them, so at 256 pixels the very first step failed. With a flexible size the records are now dropped; ONNX Runtime works every shape out from the inputs. The result is unchanged (checked against the model edited with the onnx library).
- When the plain setup failed, the loader went straight to the processor without trying the other setups. It now tries every setup before making the batch smaller, and stops halving when every failure has the same cause, because then it isn't the card's memory. If the graphics card can't take a flexible size at all, the model is used at a fixed 512 pixels, as up to 1.0.0.22; the processor is the last resort.
- The remembered choice now includes the patch size (256 or 512). The choice saved by 1.0.0.23 is measured again.

## [1.0.0.23] - 2026-09-28

### Changed
- AI fill runs each patch at its own size instead of always enlarging it to 512 × 512 pixels. The model file declares a fixed 512 input, but the model works out its sizes from the picture it's given, so the app marks height and width as flexible when it loads the model (the file on disk is unchanged). Patches run at 256, 384 or 512 pixels, whichever is the smallest that fits. For subtitles up to about 116 pixels high, which covers most videos including 1440 × 604, that's 256: a quarter of the pixels. It measured 4.1 times faster on the processor. On frames saved from an episode, the text is gone just as cleanly and nothing outside it changes; the result is, if anything, slightly crisper, because the patch is no longer enlarged and shrunk back. How much faster it is on a graphics card will show in the Log.
- The graphics-card setups are now measured on 256-pixel patches, and the "fixed" setups build one session per patch size, as needed. The choice made by 1.0.0.22 is measured again once, because the setup file's version changed.

### Fixed
- "Profile failed: Could not find file ...\system32\onnxruntime_profile_...json": the profile's location was set after profiling was switched on, which is too late (ONNX Runtime reads it at that moment), so it went to the default relative name. The profile now goes to the app's temp folder and is summarised into the Log.

## [1.0.0.22] - 2026-09-28

### Added
- AI fill reuses results across frames. A subtitle stays on screen for a second or more, and in many shots the picture behind it hardly changes. When a patch's surroundings still match a patch the model repainted in the last 2 seconds (same place, text within the repainted area), the repainted pixels are reused instead of running the model again. The comparison is always against the frame the model actually ran on, so small changes never add up. It needs a mean difference of 2 brightness levels or less around the text, with almost no pixels changing sharply; a camera pan, a lighting change or someone walking behind the text runs the model again. How much this saves depends on the scene. The status line and the Log report how many patches were reused.
- The first time the AI model loads on a PC, the app measures three ways of setting it up on the graphics card and keeps the fastest. The three are: 1.0.0.20's plain setup, a fixed batch size, and 1.0.0.21's fixed batch with the weights expanded, which turned out slower than 1.0.0.20 on an RX 6850M XT (about 310 ms per patch against about 190). The choice is remembered in models\directml-setup.txt, so later starts skip the measuring; delete that file to measure again. The first load takes about a minute.
- One call of the chosen setup is profiled into the Log: how many steps ran on DirectML, how many were handed to the processor, and which kinds of step took the time.

### Changed
- At start-up, the libraries unpacked by older builds of the EXE in %TEMP%\.net\SubtitleStudio are deleted, several hundred MB per build. This only happens when no other copy of Subtitle Studio is running, and only to folders holding Subtitle Studio's own files. The Log says how much was freed.
- subt_errors.log starts over after 2 MB, keeping the previous one as subt_errors.old.log, like the activity log.

## [1.0.0.21] - 2026-09-28

### Changed
- AI fill should be faster on the graphics card (1.0.0.20 managed about 2 frames per second, around 16 hours for an episode):
  - The model's session is built for a fixed number of patches per call. With every size known up front, ONNX Runtime works out the Fourier matrices and all the size arithmetic once at load time, instead of on every call: about 8,300 steps per call become about 2,900. Most of the removed ones are small steps that DirectML hands back to the processor and waits for. The model's compressed (int8) weights are also expanded once at load instead of on every call, which uses about 210 MB of graphics memory. A short last call is padded with blank patches. The results are the same as before: checked against the unmodified model, the largest difference is 0.003 of a brightness level.
  - Reading frames from ffmpeg, removing the text (including the AI) and writing to the encoder now run at the same time, with three batches of frames in flight, instead of taking turns. The graphics card no longer waits while frames are decoded and encoded.
  - AI fill takes up to 16 frames per batch (was 4), so the model gets full calls.
  - Preparing patches for the model is about 3x faster, and runs on all processor threads.
- The Log records how fast the AI model is when it loads (milliseconds per patch, after the first run compiles the shaders). At the end of each preview or video it also records where the time went: waiting for decoded frames, text search and fill, AI (model time, calls, milliseconds per patch), and waiting for the encoder.

## [1.0.0.20] - 2026-09-28

### Fixed
- AI fill failed on the graphics card with "Non-zero status code returned while running MatMul node ... rttn/MatMul_5 ... The parameter is incorrect". The LaMa model does its Fourier transforms as 144 five-dimensional matrix multiplies, and DirectML only multiplies up to four dimensions. When the model loads for DirectML, those 144 steps are now rewritten in memory into the equivalent four-dimensional form (swap the multiply's operands, then add the extra axis afterwards). The result is the same picture: on a saved frame the largest difference is under 0.001 of one brightness level. The model file on disk is not changed, so its SHA-256 check still holds.

### Changed
- Loading the AI model now includes a warm-up run on blank patches. It compiles the graphics card's shaders up front, so the first frames aren't slow, and it proves the batch size fits. If the batch from the hardware plan fails, the app retries with half as many patches per call (8, 4, 2, 1). If the card can't run the model at all, the app uses the processor, and the Log says why.
- The Log shows each loading step under "AI": the model rewrite, each warm-up attempt with its batch size, and the device in use.
- If the AI model fails partway through, the message starts with "AI fill failed" and names the device instead of showing the raw ONNX Runtime error. The full error is still in the Log.

## [1.0.0.19] - 2026-09-28

### Added
- Log tab (between Settings and Help): everything the app did, newest at the bottom, colour-coded by level. Every status message; each Detect, Extract, Preview and Create video with its settings, frames per second and time taken; which encoder passed its test; which graphics card the AI model loaded on (with a warning if it fell back to the processor); AI patches repainted; free space and drive type checks; unexpected errors. "Show details" adds the exact ffmpeg command lines and anything ffmpeg printed. "Copy all" puts it on the clipboard to paste into a message; Ctrl+C copies selected lines. Everything is also written to subt_activity.log next to the app (it starts over after 2 MB, keeping subt_activity.old.log).
- Hardware detection (Settings > Engines & tools > This PC, and the first lines of the Log): processor and threads, total and free memory, graphics card and its memory, and the drive the app is on (NVMe SSD / SSD / hard drive / USB / network, model and free space). Plain Windows APIs, no admin rights.
- Removal is sized to this PC: all processor threads work on frames in parallel; the number of frames held in memory at once is an eighth of the free memory (256 MB to 2 GB) instead of a fixed 512 MB; AI fill sends 1 to 8 patches per call depending on graphics memory (8 on a 12 GB card, was 4).
- Before Create video: if the output drive is short of space for the new video (about the original's size plus 30%), the app asks before starting instead of failing near the end; a note is logged when the original or the output is on a network, USB or optical drive.

## [1.0.0.18] - 2026-09-28

### Added
- Burned-in tab, step 4: "AI fill on the graphics card (best, slowest)". An AI inpainting model (LaMa) repaints the picture behind the text where it has detail (buildings, grass, faces, the edge of a car door) instead of averaging it into a smear. Smooth, out-of-focus areas keep the ordinary Fill in, which looks the same there and costs nothing. On frames saved from an affected episode the text is gone with nothing outside it changed, and lines through the text (a lanyard, a door edge) continue instead of blurring.
  - Runs inside Subtitle Studio with ONNX Runtime (built into the EXE) on the graphics card through DirectML: AMD, NVIDIA and Intel. It uses the card shown in "Hardware and text recognition" (on laptops, not the integrated one), and falls back to the processor if the card can't be used. No other program is needed.
  - The model file (LaMa from the OpenCV model zoo, Apache-2.0, 90 MB) is downloaded by the app once, on request ("Download model"), checked with SHA-256 and kept in a models folder next to the app. "Use a model file..." takes a copy you already have.
  - The text area is covered with square patches; patches go to the model in batches. The status line reports how many patches the AI repainted.

### Changed
- AI acceleration uses DirectML on every graphics card, including NVIDIA (CUDA would need NVIDIA's toolkit installed separately).
- The EXE is larger (ONNX Runtime with DirectML).

## [1.0.0.17] - 2026-09-27

### Fixed
- Burned-in tab: the before / after players were always shown on top of the frame view, as empty black or grey boxes over the frame and Check a frame, even before any preview existed. Their show / hide setting was bound in the wrong place and never applied. They now appear only after a preview or Create video, and the Frame button switches back. Every view is now checked for this mistake before a build ships.

## [1.0.0.16] - 2026-09-27

### Added
- Burned-in tab, step 4 "Remove from the picture": writes a new video without the burned-in subtitles. The original is never changed; audio, subtitle tracks, chapters and metadata are copied unchanged, and the result is added to Source / Files.
  - Every frame's subtitle area is checked with the same text finder extraction uses; only frames with text are touched, and only the text (letters, outline, shadow) is replaced. Frames are processed on all processor cores at once.
  - Two methods: "Fill in (sharpest)" rebuilds the text pixels from the picture around them; "Fill in + soften (smoothest)" adds a light blur over the area to hide remnants on busy pictures.
  - Preview 10 s: renders 10 seconds from the frame shown in Check a frame, in a few seconds.
  - Before / after: the original (with sound) and the result (muted) play side by side inside the tab, kept in step (play, pause, seek, 2 s steps). Switch back to the still frame with the Frame button.
  - Encoding uses the graphics card's own encoder when it works (AMD AMF, NVIDIA NVENC, Intel Quick Sync; checked with a short test encode), otherwise the processor (x264). High quality H.264; the same container as the original (MP4 / MOV / MKV), else MKV. Progress with frames per second and time left; Cancel removes the unfinished file.
- Extraction speed "Frame-exact: every frame": cue times exact to the frame (1/24 s at 24 fps), about three times slower than Precise timing.

### Coming next
- AI fill on the graphics card (ONNX Runtime with DirectML / CUDA) for the best result over detailed backgrounds.

## [1.0.0.15] - 2026-09-27

### Fixed
- Burned-in reading lost letters where thin white subtitles with only a faint shadow cross a light background (a face, a white collar), and dropped dimmer-looking speaker labels such as "[driver]". The clean-up now also recognises letters by their exact colour: strokes of precisely the subtitle's white, bounded by anything of another colour, are kept even without a dark edge. Colour fringes from video compression (slivers much thinner than a letter stroke) are ignored. On frames saved from an affected episode, "[driver] Excuse me, which way is the hospital?" and "Look at you. You haven't changed at all." are now read exactly (before: "Excur- me, vvmch way is the hospital?" and "Look at You ha Ilt anged"). Those frames are now part of the automatic checks.

## [1.0.0.14] - 2026-09-26

### Fixed
- Burned-in extraction broke one screen line into several stacked lines when words in the middle couldn't be read ("Look at you. You haven't changed at all." came out as "-ook at / You ha / inged a:"). Pieces at the same height are now joined left to right on one line.
- The detected subtitle area could cut off the top line of two-line subtitles with wide line spacing; it now leaves room for normal spacing.

### Added
- Burned-in tab, Check a frame: "Save images" writes the frame, the subtitle area and what the text reader sees as PNG images, plus the readings and settings in a text file, to a subt_frames folder next to the app, and opens the folder. Useful to share when reading goes wrong.

### Known limits
- White subtitles with only a faint shadow lose letters where they cross something equally light (a white shirt, a bright face). Being worked on with real frames from affected videos (improved in 1.0.0.15).

## [1.0.0.13] - 2026-09-26

### Added
- Subtitles tab: "Overlay" switch next to Follow (and Ctrl+H) to hide the cue text drawn over the video, so the bare picture shows, for example to compare burned-in subtitles with what was extracted. Remembered between sessions.

## [1.0.0.12] - 2026-09-26

### Fixed
- The subtitle preview opened in a separate "VLC (Direct3D11 output)" window, and the player in the Subtitles tab stayed black. This happened when a video was opened while the Subtitles tab wasn't on screen (for example, straight after Extract in the Burned-in tab): VLC had nowhere to draw and made its own window. The video now waits until the Subtitles tab's player is on screen, and stops when you switch tabs (it picks up at the same spot when you come back).
- Burned-in extraction kept misreads of the picture such as "hcnksj": words of four or more letters with no vowel are treated as misreads.

### Added
- Burned-in tab, "Check a frame": step (1 s) or drag to any moment and see the subtitle area exactly as the text reader gets it, what it reads there as subtitle text, and all the text it found before filtering. Updates as you move the area or switch the clean-up or language. Clicking a line under "Text found in the samples" jumps to that frame.

## [1.0.0.11] - 2026-09-26

### Changed
- Burned-in subtitle reading is much more accurate. On a test film with moving, colourful picture behind the text, correctly read subtitles went from 0 of 8 to 7 of 8 (the eighth, white text with only a shadow over a near-white light, is left out rather than garbled):
  - Clean-up before reading: only light text with a dark outline or shadow is kept, of the subtitle's own colour, and the picture behind it is removed. The text reader gets clean black text on white. On by default when Detect finds white or yellow subtitles; can be switched off for coloured ones.
  - The subtitle area is read at full resolution, and small text is enlarged (up to 3x) instead of being shrunk to 1280 px wide.
  - Each subtitle is read several times while it's on screen, including once from several frames combined (the text stays put while the picture moves), and the reading that agrees best wins.
- Detect finds a much tighter subtitle area: it looks for where text sits at the same line in many frames and says something different each time, and sizes the area for two lines. Signs, screens and captions elsewhere in the picture no longer stretch it (before, it could cover half the frame).
- New "What the text reader sees" strip under the frame: the subtitle area exactly as it will be read, updated live as you move the sliders or switch the clean-up.

### Fixed
- End credits and other text were extracted as subtitles. Now dropped: text that moves (rolling credits), blocks of more than three lines, text off-centre or much larger or smaller than the subtitles, and readings that look like garbage (for example "rcJrjye me, hlCh").
- The same subtitle was split into several short cues when some frames were misread. Readings with stray symbols around the text now count as the same subtitle, one misread frame is bridged, and neighbouring cues with the same text are merged. Cues shorter than 0.7 s are dropped.
- Start and End times in the subtitle list were cut off ("00:00:01,00"): the columns are wider.

## [1.0.0.10] - 2026-09-26

### Fixed
- Publishing failed since 1.0.0.7 (NETSDK1083 / NETSDK1082 for win10-arm and other UWP runtime identifiers). Root cause: targeting the Windows 10 SDK (for Windows OCR) made NuGet pick LibVLCSharp 3.8.5's WinUI build, which pulls in Microsoft.WindowsAppSDK and SharpDX; their build scripts add legacy UWP runtime identifiers. Updated to LibVLCSharp 3.10.1, which has no WinUI build and targets .NET 10 directly. The UseRidGraph workaround from 1.0.0.8 is removed.
- Removed the System.Security.Cryptography.ProtectedData package (warning NU1510): it is part of the .NET 10 Windows Desktop runtime.

## [1.0.0.9] - 2026-09-26

### Changed
- Moved to .NET 10 (the current long-term-support release): the app now targets net10.0-windows10.0.19041.0 and builds with the stable .NET 10 SDK pinned in global.json. Nothing changes for running it: the EXE is still self-contained and needs nothing installed.

## [1.0.0.8] - 2026-09-26

### Fixed
- 1.0.0.7 failed to publish on newer .NET SDKs with NETSDK1083 ("RuntimeIdentifier 'win10-x64' is not recognized"): the Windows SDK reference (needed for Windows OCR) still names legacy runtime identifiers. The project now loads the full runtime-identifier graph (UseRidGraph).
- The repo is pinned to the stable .NET 10 SDK with global.json (10.0.3xx, no previews), so local builds and CI use the same SDK. The app still targets .NET 8.

## [1.0.0.7] - 2026-09-26

### Added
- New "Burned-in subs" tab (between Subtitles and AI Transcribe) for subtitles that are part of the picture.
- Detect: reads 36 frames spread over the video with Windows' built-in OCR and reports whether burned-in subtitles are present, where (top or bottom) and what they say. Text that never changes (channel logos, watermarks) is ignored. A sample frame is shown with the subtitle area highlighted; the area can be adjusted with two sliders.
- Extract to subtitle: reads the subtitle area through the whole video (2, 4 or 8 checks per second, decoded on the graphics card when possible), skips frames where nothing changed, merges OCR jitter and one-frame misreads, and opens the result as a new unsaved subtitle in the Subtitles tab, paired with the video and named for it. Progress with time left, and Cancel.
- OCR language picker (any OCR language installed in Windows).
- Graphics card detection (NVIDIA, AMD, Intel) with the AI backend it will use: DirectML on AMD / Intel / NVIDIA, CUDA also offered on NVIDIA, processor fallback. Shown in the Burned-in tab and in Settings > Engines & tools.

### Changed
- Targets the Windows 10 SDK (net8.0-windows10.0.19041.0) to use the built-in Windows OCR. Requires Windows 10 1809 or later.

## [1.0.0.6] - 2026-09-26

### Fixed
- If Subtitle Studio fails while starting, it now shows the reason, logs it and exits. Before, the error was swallowed and the process kept running with no window, which locked the EXE (the next build then failed with "Access is denied").
- build_and_launch.bat detects a running Subtitle Studio (any version) and offers to close it before publishing, and stops with a clear message if the publish folder is still locked.

## [1.0.0.5] - 2026-09-26

### Fixed
- 1.0.0.4 crashed on startup ("A TwoWay or OneWayToSource binding cannot work on the read-only property 'AudioProgress'"): the audio progress bar bound two-way to a read-only value. Bound one-way; every view is now checked for this mistake before a build ships.

### Changed
- The published EXE carries its version in the name, like Video Metadata Editor: "SubtitleStudio v1.0.0.5.exe".
- The version is shown as "v1.0.0 build 5" under the app name in the toolbar, in the title bar, the status bar and Help.

## [1.0.0.4] - 2026-09-26

### Added
- Video preview in the Subtitles tab (LibVLC: plays MKV, WebM, MP4, AVI and more). Shows the paired video with the cue under the playhead drawn on top, updated live as you edit; VLC's own subtitle rendering is switched off so nothing doubles up. Play/pause, 2 s steps and a seek bar; picking a cue jumps the video to it; Follow selects the cue under the playhead while playing; drag the splitter to resize the video.
- Start / End buttons set the selected cue's times from the playhead.
- Sync tools: shift all or selected cues by a signed offset; re-time for frame-rate drift (25 / 24 / 23.976 / 29.97 presets); two-point sync from two cues lined up with the video (fixes offset and drift together).
- Audio-based sync (needs ffmpeg): Detect offset compares the cues with where speech occurs and offers the shift; Snap to speech moves cue edges to the nearest start/end of speech within 0.25 to 1 s. The audio is analysed once per video, with progress and Cancel.
- Undo / redo (Ctrl+Z / Ctrl+Y, up to 50 steps) for cue add/delete/split/merge/sort, playhead timing and all sync operations.
- Shortcuts: Ctrl+Space play/pause, Ctrl+Left / Ctrl+Right seek.

### Changed
- The EXE now carries LibVLC and is noticeably larger. It stays a single portable file: on first launch it unpacks once to a cache under %TEMP%\.net\SubtitleStudio (later launches reuse it); settings still live next to the EXE.

## [1.0.0.3] - 2026-09-25

### Added
- Subtitles editor: open SRT, VTT, ASS, SSA and MicroDVD SUB (encoding detected: UTF-8/16/32 with or without BOM, else Windows-1252); cue list with number, start, end, length and text; edit times and text in the list or in the side panel; add, split, merge and delete cues; sort by time.
- Checks: negative or zero durations and cues before 0:00 (errors), empty text, out-of-order cues and overlaps (warnings; overlaps are not flagged for ASS/SSA, where they are normal). Errors ask for confirmation before saving; F8 jumps to the next problem.
- Saving: pair with a video from Source / Files to get VideoName.lang[.forced][.hi|.sdh].ext next to it; format, language and flags set per file. Converting formats keeps italic/bold/underline and {\an} positions; ASS/SSA styles, layers and header, and VTT cue ids/settings/STYLE blocks round-trip unchanged within the same format. Saves are atomic, and a changed format never overwrites the original.
- Source / Files: double-click a subtitle, or use Open in editor / Edit (for subtitles found next to a video) / New subtitle (for a video). Sidecar list refreshes after saving.
- Image-based VobSub .sub/.idx and .sup are recognised and explained instead of opened as garbage.
- Shortcuts: Ctrl+S, Ctrl+Shift+S, Ctrl+O, Ctrl+N, Insert, Delete, F8. Closing the window with unsaved subtitle changes asks first.

### Changed
- Durations of files listed while ffmpeg was missing are read automatically once ffmpeg is found.
- Scanning a large folder shows a live count of files checked in the status bar.

## [1.0.0.2] - 2026-09-25

### Fixed
- Build failed with CS0246 ('Stream' not found): the WPF SDK removes System.IO from implicit usings. Added a project-wide global using for System.IO.

## [1.0.0.1] - 2026-09-25

### Added
- Project skeleton: WPF on .NET 8, single-file self-contained portable x64 EXE; version driven by one FullVersion property and shown in the title bar and status bar.
- MVVM shell with seven tabs (Source / Files, Subtitles, AI Transcribe, Translate, Dubbing, Settings, Help); each tab is its own view with its own MainViewModel partial, and work lives in Services.
- Source / Files: add files, add folder (optional subfolders), drag and drop anywhere on the window, Delete key to remove rows; list shows name, type, format, duration (via ffprobe) and sidecar subtitles detected by Plex/Jellyfin naming (lang, forced, hi, sdh).
- Hand-off from Video Metadata Editor: video path on the command line is imported at startup; if Subtitle Studio is already running the path is forwarded to the open window over a named pipe instead of starting a second copy.
- Settings (auto-saved to subt_settings.json next to the EXE): OpenAI API key encrypted with Windows DPAPI and masked once saved (Edit / Remove), ffmpeg and local Whisper paths with auto-detection, default output format and language with a sidecar-name preview, behaviour toggles, dark / light theme.
- Design tokens for dark (default) and light themes with a live switch and a matching native title bar; restyled buttons, inputs, lists, grid, tabs, tooltips and slim scrollbars.
- Help: features, supported formats, workflow, hand-off instructions, colour/icon legend and this revision history. Contextual (i) hints with a global on/off switch; hook for a later first-run guided tour.
- Engine interfaces for later builds: ITranscriptionService, ITranslationService, ITtsService, ISubtitleFormat, ServiceQuotaException.
- Repo tooling: build_and_launch.bat, publish-release.ps1, GitHub Actions build workflow, application icon.

# Task passage-auto

## Specification

Start with [Passage 11](./passage-11.md). From now on the Windows Passage performance package should start unattended testing on opening Passage.exe. Keep existing manual controls via Escape and all development probes. Preserve route, visuals, timing and power instrumentation. No upload, installation or external script required. Keep older packages intact.

Run Native with 150 moving guests for 30 uninterrupted 20 s intervals at 1920×1080 then 1280×720, followed by 1080p four-preset comparison and ten diagnostics. Use the actual rendered dimensions. Write one self-describing data.csv beside the game, with understandable fallback if unavailable, and show where to find it. Include build, run, stage and every existing column. Never present partial or stale data as a successful new run. Preserve previous results safely. Esc, interrupted trial, unsupported dimensions or I/O failure must be legible. Check 74 rows, cancellation and rerun, manual and probe regression, visual progress and final screen. Battery testing on the actual Iris Xe remains external.

## Plan

One lead and three fresh specialists in D:/GameDev/neverwas, no active owner. This is tooling for 11, no new milestone. Check root and assignment before editing. No inherited context. Under NeverwasPrototype/Assets/Neverwas, start together.

- auto_flow owns Passage/ReceptionAuto.cs and meta, Passage/Passage.cs and minimal lifecycle or GUI wiring in other Passage files except ReceptionBenchmark.cs and ReceptionProbe.cs. Own launch, stages, UX, cancellation, display settling and restoration. Use galleryStudy in standalone Windows by default after SetupReceptionProbe unless testing or -passage-manual. No hidden changes to timing. Coordinate APIs with auto_file.
- auto_file owns Passage/ReceptionBenchmark.cs and Passage/ReceptionReport.cs plus meta. Capture each completed stage in memory and suppress manual per-stage exports in auto mode, implement safe validated CSV output and history. Keep existing controls and probes.
- auto_verify owns Tests/PlayMode/ReceptionAutoTests.cs and meta. Derive counterexamples, coordinate test seams with both, independently review integrated result. No Unity runs by specialists.
- Lead owns Editor/MakePassage.cs as needed, delivery instructions, task and project record, future workflow note, all Unity runs and packaging. Provide separate BuildGalleryAuto output in Builds/Passage-11-Auto, keep original ZIP. Check source, player, normal and interrupted outputs, full and update archives, regression tests, nw.py check and diff. Recheck after fixes.

Interface to agree directly. auto_flow defines bool autoRunning, uses RunBenchmark(null,profile,intervals), waits for benchmarking false. auto_file defines nested AutoReport and handles capture instead of file for autoRunning. Stage numbers 1..4, labels Stress, Stress, Comparison, Profile. Add version, stage, test type, run id. auto_flow coordinates status/error with writer. Reuse the same MeasureReception. No developer output in public run.

Skills (3) neverwas-plan for lead, neverwas-unity for writers and lead, neverwas-evidence for reviewer. Tools (7) PowerShell and Git for all, Python and nw.py for lead checks, collaboration for assignments, Unity Editor and Windows player by lead only.

## Evidence and handoff

### Integrated candidate A

One lead plus auto_flow, auto_file and auto_verify worked in parallel with no inherited conversation. The player defaults to the four automatic stages in Windows gallery builds. BuildGalleryAuto writes a separate output and shares the gallery defines. The older ZIP remains unchanged. Escape goes to the existing menu during a run. Developer probes, the Editor and the -passage-manual flag bypass automatic launch. No scene or rendering changes. No new chapter or scenario work.

ReceptionAuto.cs owns display settling and progress, with wiring in Passage.cs, PassageSound.cs and ReceptionRendering.cs. The Windows player requests temporary system and display wakefulness during the run, releases it at stop and caps the completion panel at 10 FPS. The panel shows the exact saved path. F1 returns to manual mode. Restoration requests the entry display mode and size. An unavailable target size stops the sequence. Windowed 1080p is requested when the display is a different size. Loss of focus during active timing cancels the run.

ReceptionBenchmark.cs feeds the existing rows to ReceptionReport.cs. The four new columns are Build, RunId, Stage and Test. Each stage uses the existing warm-up and measurement code. The first two stages retain each interval and the last two retain each preset, including NoCrowd and Empty10 with zero guests. Real walker shortfalls and frame misses remain visible. All four stages must finish before a closed temporary file is renamed to data.csv. Results stay local. Fallback is Documents/Passage. A previous recognized report moves to history at launch. A locked or unrelated file can remain in place. Use the path on the completion panel. No automatic upload.

auto_verify independently reviewed the integrated stage ordering, file handling and use of MeasureReception. Standalone NUnit fixtures with Mono/Roslyn passed four tests for round trip, repeats, partial, malformed order, occupied destinations and write errors. The lead checked compiled player PDB SHA-256 source records for all 22 Passage runtime scripts including the final display guard added during Editor startup, after the initial fingerprint. See Artifacts/passage-auto/pdbA.txt. Metadata and whitespace checked. Auxiliary verification used Windows APIs for isolated test desktop, FFmpeg for viewing the captured player window, and Mono/Roslyn for the standalone fixtures.

The full archive of 170 files and both updates in Builds matched byte for byte when reconstructed from the 11 and 10 archives. See Artifacts/passage-auto/A-hashes.txt and package.py. First real launch from extracted A started 1920 × 1080 borderless with no keys. Closing the test window during the first timed interval left no data.csv and logged cancellation in A_cancel.log. See A_cancel-progress.png.

### Full launch and return

The second launch completed in 1,519.84 seconds including startup and closure. The 1080p borderless Native run and 720p windowed Native run took 600.100 and 600.074 measured seconds respectively. All 60 intervals recorded 150 walkers. With both complete and comparison underway, there was still no data.csv. The game returned to 1080p for comparison and profile. At completion exactly one data.csv was present and the panel showed the correct location. All 74 rows and 40 columns checked, including the 36 existing columns, one RunId, each stage and preset in order, observed walkers, timing arithmetic and matching per-trial log values. See A_full.log, A_full-complete.png, A/Passage-11-Auto/data.csv, verify.py and verified.txt under Artifacts/passage-auto. This was a GTX 1060 on AC with Direct3D 12. It verifies the workflow only.

Unity 6000.3.30f1 passed 59/59 Play Mode and 85/85 Edit Mode without skips in playA.xml and editA.xml. Coverage includes focus loss during a real warm-up, restoration and manual stress startup. Reconstructed the small update from 11 and checked against every full archive member on disk. Reran with the completed report in that copy and interrupted it. The report moved to history with a matching hash and the main data.csv was absent. See patch.py and patched_cancel.log.

The gallery-portable probe on the patched player at 720p D3D11 passed all four manual comparison presets with a timestamped export and no automatic report. See patched_b.log. The lead ran nw.py check and git diff --check. Only existing line ending warnings remained. Added the ongoing delivery requirement to AGENTS.md.

**Limits and next action** · Physical key presses, unsupported displays and laptop sleep policy were not tested. The Windows wake request is temporary and depends on OS policy. No battery or Iris Xe on this host. On the unplugged laptop, extract Builds/Neverwas-Passage-11-Auto.zip or apply the matching update, open Passage.exe once and keep the window active until completion. Send the displayed data.csv to evaluate both native runs against the sustained 60 FPS goal.

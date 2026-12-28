# Task titanic-m1

## Specification

**Goal** · Deliver the [first experiment](../planning/phase-2.md#first-experiment) for [Titanic P](../chapters/titanic.md) in a separate Windows player. Session 01a2b8b0-6349-7473-ad7a-4d5cf16c17b7. Keep London, settings, saves, Phase 1 evidence and the paper rules intact. No disk decisions, finished models, stair or recruitment.

**Sequence and intent** · M1a, playable rough spatial layout. Let Alf learn the gesture and give it back. Test whether the recipient makes the stakes of guiding Ada legible. All three events use temporary poses and captions. Exploration and the account retain the encounter after skipping. The lamp and deadline are fictional composites. Use the [chapter evidence](../chapters/titanic.md#1-chapter-choice) and keep the people fictional.

**Boundaries** · One clock owns the guide and boarding. Opening returns at the deck entrance with control. Handing Ada over or missing the party leads to the same sinking from the boat. Return by Alf on Carpathia. Screen time is free. Pause and focus loss suspend the presentation. Retry resets the experiment. Keep every skip separate from interaction.

| Entry | Expected return | Control |
| --- | --- | --- |
| Reunited, begin +79 or +80 | Ada received +109/+110. Alf takes her hands. Account and Continue available | Ivy and George lost |
| Begin +81 or leave Ada | Miss. Alf takes Ellis’s hands. Account and retry only | Alf and Ellis live |
| Cancel before confirming | No cost, same deck | Skip cannot confirm |

**Acceptance** · Compare before, on and after the deadline, ticks and jumps, cancellation and restart (T01–06). Check first input, watch, skip, interrupted play, mute, free look, account identities, mixed result and retry (T07–10, T13–14 adaptations) in tests and the player. Retain the setup after a miss. No human playtest claims.

## Plan

**People** · One lead owns this record, project record, Unity integration, scene, input, UI, build, Play Mode and player probes. Six specialists in two waves. First, the cutscene director checks intent and coverage, cinematic artist proposes rough timed framing and the independent cutscene reviewer derives failure controls. All three read-only, returning for handoff review. Second, simulation engineer owns TitanicAttempt.cs and Edit Mode tests, two runtime artists own separate temporary Unity staging files for figures and scenery. Lead supplies the common primitive helper, integrates after their handoffs and runs Unity exclusively.

**Skills** · Five. Lead uses neverwas-plan to organize and neverwas-unity to build and verify. Editorial team uses neverwas-cutscene to stage the transition. Simulation engineer uses neverwas-determinism to compare steps and jumps. Reviewer uses neverwas-evidence for the integrated result.

**Tools** · Eight. Git and PowerShell for all inspections and source edits, collaboration for lead dispatch, nw.py for planning and checks, Unity Editor and Windows player for lead integration and verification, view_image for visual checks and Codex app for lead handoff.

**Order** · Agree on gesture, branches and timed layout. Run a failing rule test before implementation. Build temporary views in parallel with rules and integrate on green. Reopen the dedicated scene, test both outcomes and compare captures and standalone checks. Independent review, fix and recheck, run nw.py check and inspect changes. Hand off under the [session instructions](./titanic-sessions.md).

**M1a timed boards** · Director and artist agree on these proxy shots. Captions replace temporary voice. Lead owns the camera, artist owns contacts. The full skip returns facing the same people as the timed version.

| ID | Screen seconds | First-person staging and exit |
| --- | --- | --- |
| O1 | 0–6 | Alf left, Ada right. She warms his hands, he turns them over hers. Cut to Ada and lamp, free movement. |
| X1 | 0–6 | A committed crossing costs 30 seconds in the simulation. Follow Ada to the lamp in six screen seconds. Skip preserves the cost. |
| L1 | 0–3 | After guided walk, receiving hand on right takes her arm and names her, or draws back. No transfer for an unoffered guide. |
| B1 | 0–8 | Look over gunwale as hull lights vanish. Hold empty sea. Identical for both fates. |
| C1 | 0–5 | Alf takes Ada’s hands or reaches for Ellis. End facing Alf with movement and conversation. |

**Second wave** · Simulation engineer owns rules. Cinematic artist and Unity world specialist implement proxy staging respectively in TitanicCast.cs and TitanicSet.cs. Only the lead operates Unity and writes scene files. The shared reference is M1a above.

## Evidence and handoff

**Work delivered** · Unity 6000.3.30f1. A separate Titanic scene, MakeTitanic editor build method, pure TitanicAttempt, controller, overlay, primitive kit, cast, sets, test player probe, Edit Mode and Play Mode tests. No new packages, timeline assets, shared settings or profile writes. One lead and five distinct specialists across two three-person waves. The cinematic artist returned to implement the figure poses. The lead took over the cast file after handoff for corrections. Additional tools were apply_patch for edits and the Unity Mono compiler with NUnit for the isolated red test.

**How to play** · Enter begins. Space skips a shot. Walk using WASD, look with mouse or arrows and press E by Ada. Enter commits. Escape cancels an offer. T waits ten seconds on deck. Compare guiding promptly against waiting past the party. On Carpathia approach Alf with E and press R for the account. R then Enter gives up the attempt. Continue ends this experiment without writing. Escape or P pauses. F2 changes text size. Q quits at the title, pause or end.

**M1a** · The simulation engineer compiled the tests before the class existed and checked that an exclusive deadline mutant failed at +110. The five direct cases then passed. Unity passed 21/21 Edit Mode and 11/11 Play Mode including London controls (Artifacts/m1a-EditMode.xml and m1a-PlayMode.xml). The Windows development player logged six expected outcomes and zero failures including the idle case. Hidden-window screenshots were blank. Two further capture attempts returned null textures and were stopped. Exclude those images from visual evidence.

**Review and revision** · Both the director and independent reviewer identified a false grip at the start of the missed handover. M1b keeps the hands apart, turns Ada away, leaves Alf offering his hands on a skipped loss and keeps the neighbour in the initial conversation. Added hand distance checks at 0 and 1.8 seconds and final-frame skip followed by fresh E. Switched the development capture to an offscreen camera texture.

**M1c evidence** · M1b still returned empty images in a hidden window. M1c explicitly renders the camera and checks for empty frames. Used a GTX 1060 6 GB at 1280 × 720 with D3D11 and audio off. See ignored Artifacts/dev-m1c-player.log, dev-m1c-captures, m1c-EditMode.xml and m1c-PlayMode.xml. Rebuild via MakeTitanic.Build with NW_BUILD set to a fresh dev- name. Launch that development build with -titanicCheck -noaudio, setting NW_M1_CAPTURES to an empty local output directory for camera stills.

**Local Windows build** · `Builds/Titanic-M1/Neverwas.exe` from the M1c sources with NW_BUILD=M1. The runtime assembly contains TitanicController and omits StartProbe. The hidden D3D11 launch reached input initialization and scene startup without errors before the test process was stopped. See Artifacts/M1.log and Titanic-M1-startup.log. The functional runs below used the matching development build. Project checks and git diff --check passed, with line-ending warnings on planning docs. The limited experiment took one automated session of roughly 18 minutes including builds and failed captures. The next delivery still needs real route measurements.

| Check | Result |
| --- | --- |
| Rules and transitions | 21/21 Edit Mode and 11/11 Play Mode passed. Includes five Titanic rule cases and two scene tests. The actual saved scene reopens without adding it to London’s build list. |
| Windows controlled inputs | Six watch/skip runs with command starts +79, +80 and +81. All three paired comparisons agreed on 360, room position (0, 0.04, -1.55), account and eligibility. Ada lived in the first two pairs. No action gave retry only. Zero failures. Compared cancellation, movement on both ships, pause, repeated attempts, names and decisions. |
| Gesture comparison | Director and independent reviewer inspected M1c. At L1 the first poses keep the hands separate and only +110 has a grip at 1.8 seconds. The success grip is partly obscured. At C1 the returning player finds Alf with Ada or reaching towards Ellis. Keep this gesture through the next rough build. |
| First input | Last-frame skip, held Space and released E then fresh E return to the right conversation. Focus loss tested via callback. Gameplay and presentation tests advance controlled intervals. No wall-time latency measurement or blind player observations. |

**Limits** · Silent proxy performances. Camera stills exclude GUI. Check captions, large type, physical keyboard focus and continuous pacing on an interactive desktop. No release QA or G07/G08 claim. The temporary test skips ahead after the one available intervention, holds Ivy and George lost and treats the guide as a single paid action. No mid-crossing interruption, late launches, full crowd, account storage or epilogue implemented here.

**Next** · Start M2 by testing a missed reunion. Getting the witness and guiding Ada at +50 must still land at +110. The same command at +51 misses. Keep the direct guide +80 control. Preserve the full six minutes on early ascent, support interrupted guidance and change retry to the foot of the stair. Test the proposed ten-second walks against measured geometry. Keep the existing movement and single camera for this test. Re-estimate integration after the walks. Automated work in one local session does not establish person-day savings or player attachment.

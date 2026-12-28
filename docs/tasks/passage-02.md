# Task passage-02

## Specification

**Intent** · Revise the [URP study](titanic-urp.md) in its original 30 seconds. A civilian passenger in April 1912 hears another person at C 32. His attention shifts from the door to you. Can you tell he is concerned with the sound muted? The playable alternative starts looking at him with the same optional reply.

**Coverage** · Reuse Passage 01 shots A–F, approach 0–6.89, two knocks and stop to 10.45, door insert to 14.2, listen to 20, look back to 25, handoff at 30. Single branch. No chapter state, profile or outcome. Preserve URP, the passage and input, M5 and the 01 builds. Retain the licensed skinned character and improve the in-engine costume, shading, expression and movement. No source mesh editing. Check against dated civilian menswear references.

**Proof** · Compare full body, profile and close frames. Correct the fixed smile, stiff movement, open fingers and modern costume. Check contact, expressive eyes and replay in motion, including the failure case of skip during the turn. Test watch, early/middle/late skips, pause, replay and door response. Deliver a separate Windows player, movie, before/after and independent review. Record gaps.

## Plan

**Session** · The separate projectless chat 01a2ba7c-6eab-7b80-a39d-433ef01c9488 could not access this checkout and is awaiting approval. It has no write assignment. Use fresh specialists without parent context in the authorized workspace. No changes to permissions. Do not resume the duplicate.

**People** · One lead owns integration, research, look development, scene and build, checks, captures, task and handoff. Five specialists in fresh sessions. First wave in parallel, read-only on Passage 01 E. cutscene_director sets performance beats and continuity, cinematic_artist checks timing and blocking against images, cutscene_reviewer derives failure cases and later reviews the integrated captures and evidence. Then unity_integrator owns body performance code only, and cinematic_artist in a separate implementation session owns face animation only. Lead coordinates the shared API and owns Unity processes. No simultaneous edits to shared files.

**Skills and tools** · Four skills. Lead uses neverwas-plan, lead and implementers use neverwas-unity, film team uses neverwas-cutscene and reviewer uses neverwas-evidence. Nine tools. Git and PowerShell for all to inspect source, view_image for visual checks, apply_patch for writers, web for lead reference research, Unity and nw.py for lead testing, Python and FFmpeg for lead evidence capture.

**Order** · Review A–F and agree timing, rehearse visual changes and performance in parallel, integrate in player, inspect and correct, verify replay and skip, obtain independent review, run checks again, record delivery.

## Evidence and handoff

**Status** · Started from the approved Passage 01 demonstration. No separate authoring in the blocked app chat.

**Delivered locally** · Passage 02 B in `Builds/Passage-02/Passage.exe`, `Builds/Passage-02.mp4` and `Builds/Passage-02-comparison.jpg`. The comparison uses matching crops at 22.25, 5 and 17.5 seconds. The Windows archive `Builds/Neverwas-Passage-02.zip` passed CRC and a byte check on all 170 files, SHA-256 5fd7d7816fd3f1773114e52b388b30886760b1b7b5706aaebb573f838f079a5a. The 01 and M5 archive hashes still match their records.

**Working arrangement** · One lead, three editorial reviewers followed by separate body and face specialists, each started without parent history. Lead took over the performance files after handoff, ran Unity sequentially and kept the existing Passage scene as the working source. The projectless chat received no approval. The authorized checkout supplied all working access. A specialist also used Roslyn to check compilation. Automatic review denied temporary package cleanup in ignored Artifacts/passage02/face. Those analysis files remain outside the player.

**Look and performance** · The [FIT timeline](https://fashionhistory.fitnyc.edu/1910-1919/) supports a high collar and three-piece lounge suit. [April 1912 menswear trade coverage](https://www.siamcostumes.com/cutters_guides/pdf/the_mens_wear_review_april_1912_part1.pdf#page=79) supports a blue four-in-hand. The [period portrait collection](https://tile.loc.gov/storage-services/public/gdcmassbookdig/sinkingoftitanic00unse/sinkingoftitanic00unse.pdf#page=6) informed swept grooming. The passenger, palette, beard and watch chain are artistic choices. Keep the existing CC0 Walker rig and maps. PassengerLook and Worsted provide fitted costume, skin and hair treatment on the runtime copy. PassageFace adds seven expression controls. PassageActing curls the fingers, eases the final step and turns gaze, head and shoulders in sequence.

**Rehearsal** · A showed C 34 lettering on the cheek, a dark patch above the tie and excessive downturn at 22 s. The body specialist identified a reversed footfall. B corrected depth testing in Plate, separated neck and tie shading, softened the face, changed head angle and corrected the gait. Look back begins at 20.07, head at 20.25, shoulders at 20.53 and blink at 22.51. The door remains available after the turn or skip.

**Checks** · Evidence in Artifacts/passage02. B.log passed pause, six skips including 20.42 and 24.4, reply and walk. editB.xml passed 85/85 and playB.xml passed 25/25. T07 compares expression weights, T08 replays during the reply and T09 checks muted reaction, planted ankles and replay from a blink. The independent reviewer checked all 120 close-up frames and the return, including skip20 and skip24. Concern read on mute. Lead inspected approach and expression samples and the comparison. FilmB captured 720 clean frames, with player audio samples mixed offline. Decoded all 30 seconds at 1080p24 with stereo and extracted three subtitles. The repository check passed after Unity generated metadata. The intermediate check during file replacement briefly lacked PassageActing.cs.

**Limits and next check** · Stylized underlying anatomy, painted eyes, fine collar seams and some texture compression on closed lids at frame 0542 remain visible. The renderer reduces the local light shadow resolution to fit the atlas. No physical held-key, focus switching, sustained performance, crowd or human interpretation study. Compare the silent approach and close-up before deciding on a dedicated head and eye rig. No later milestone started.

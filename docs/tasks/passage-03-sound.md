# Task passage-03-sound

## Specification

**Intent** · Revise only the audio of [Passage 03 C](passage-03.md). The open spaces between knocks sound like a steady buzz to the user. The previous bed combines 49 and 98 Hz tones with filtered noise. Bring out irregular swells, water slipping along the hull and the more distant low vibration of a ship underway, heard inside a carpeted passage. Blend shoes and the wooden door into this acoustic space.

**Coverage** · Retain the same fictional cabin C 32, single branch and A–F at 30 seconds. Keep the passenger and all visuals, subtitles, times, gameplay, controls, Unity URP, chapter and saves unchanged. Keep version C and its builds available. Only change the mix and associated tests, resources, diagnostic outputs and player destination.

**Proof** · Listen to the quiet stretch and loop boundary, with no exposed steady pitch or abrupt restart. Compare mono and stereo. Check soft knock, two pairs, reply and walking sounds against the wash. No clipping, stale cues on skip or reset, or lost captions on mute. Check watch and interrupted return, Unity suites, independent review, extracted build and picture stream identity.

**Optional picture revision** · The user also authorized visual improvements where worthwhile. Retain a separate audio-only movie with the original encoded picture. In the player and a second movie refine only the corridor finishes that draw attention in the approach and door insert. The flat black C 32 placard, protruding screws and stark globe hardware look unfinished in C. Aim for a well-fitted enamel nameplate with inset detail, warm aged brass and a more convincing lamp. Keep the same shots, character, labels and readable contrast. No changes to blocking, passenger performance, controls, environment layout or new source models. Check C 32 at 12.5 s, other doors, sightlines and skip. Discard changes that reduce clarity.

## Plan

**People** · One coordinating lead owns records, fresh briefs, isolated Sound takes, comparison, movie remux, archive and checks. Three specialists. Parallel read-only cutscene_director on acoustic perspective and cutscene_reviewer on failures, then fresh child sound03 owns Unity integration and sole editor runs. Use the current verified checkout per the Passage 03 fallback, as the app cannot address this remote project. No new visual milestone or other session owner.

**Ownership** · sound03 owns Passage/PassageSound.cs, related Passage/Resources media and metadata, Sources.txt, PassageCheck.cs for evidence location, Editor/MakePassage.cs for the output path, Tests/PlayMode/PassageTests.cs and ignored Artifacts/passage03sound player checks. Preserve scene, previous recordings and unrelated edits.

**Skills** · Five. neverwas-plan for lead, neverwas-cutscene for reviewers, neverwas-evidence for proof, audiogen:generate-audio for lead takes and neverwas-unity for integration.

**Tools** · Twelve. PowerShell and Git for all, nw.py and collaboration for lead checks and coordination, apply_patch for edits, Sound and Node for lead recording transfer, Python and FFmpeg for media and analysis, audio and view_image for review, Unity for the integrator.

**Order** · Reproduce on C. Review and prepare sources together. Integrate, audition exported samples, revise as needed, package and compare. Independent reviewer checks the final mix. Stop after this sound revision.

**Expanded assignments** · One lead and five specialists in total. After the sound review, sea_brief and visual_brief run a parallel read-only cutscene direction and cinematic art check on 03 C. Then visual03, a fresh Unity integrator, owns the working PassageHall.cs and associated finishes and shaders, plus build and capture under Artifacts/passage03sound after sound03 releases Unity. Preserve the audio revision. Recheck the combined revision with sea_check and both suites. Lead compares images, PCM and handoff, encodes the additional movie and packages the player. Same skills and tools.

## Evidence and handoff

**Handoff** · Started from 03 C. All assignments use fresh context. sound03 finished the mix and released the editor and sources to visual03, now sole Unity writer for the combined check. The earlier app project rejection still leaves the fresh child route as the working choice. No pending successor for this revision.

**Sound A** · The director and reviewer heard the original hum. From 14–19 s, the two steady tones accounted for about 63.4% of mono energy. The lead auditioned both new Sound takes. PassageSound now plays C32Hull, a stereo wash with a four-second crossfade. Filtered low water supplies the hull vibration. Three shoe contacts and two carpet brushes from C32Shoes share 13 and 31 ms damped reflections with the existing C32Knocks. Play Mode checks the soft knock and reply against every possible 100 ms window, including the loop join. A passed 85 Edit Mode tests, 26 Play Mode tests and seven standalone skips at 1080p.

**Listening** · The reviewer and lead heard separate pairs at 6.89 and 12.20 s, a quieter hit at 19.92 and a smooth loop. The closest splashes sounded forward at 14 and 22 s. B gently attenuates seven short details near 14, 22 and 26 s. See Artifacts/passage03sound/polishB.txt. All other parts of the loop match A.

**Combined revision C** · The lead and two visual reviewers spotted projecting screws on the C 32 insert and an oversized brass base on the approach. PassageHall now turns the edge profile around the enamel, recesses the screw heads and fits a shallow lamp base and turned cup. Plate.shader filters both edges of the fine line for distance. Check 0030, 0075 and watch in Artifacts/passage03sound/check. The passenger, blocking, shot timing, cabin locations and choice are unchanged. The hardware is an artistic interpretation for this fictional corridor.

**Media** · Builds/Passage-03-Corridor.mp4 combines both edits. Passage-03-Sound.mp4 keeps 03 C’s original video stream and three captions. Both decoded 720 frames in 30 seconds at 1080p24 and share identical AAC packets. Passage-03-Sound-comparison.mp4 repeats 3.5–22.5 s on the original picture, switching mixes at 19 s. Passage-03-Fittings.jpg compares the same two shots. Builds/Neverwas-Passage-03-Sound.zip contains 170 byte-checked files, SHA-256 c111b99c3960adb7626b938d017367151c2165a9232a3c45ddb528ad81ff2ca5.

**Review** · One lead plus sea_brief, sea_check, sound03, visual_brief and visual03. The independent reviewer passed the integrated mix, original-picture version, archive contents, labels and handoff. Mono energy in the two old tonal bins fell to 0.035% at 14–19 s. The soft knock clears the strongest 100 ms swell by 2.57 dB. The revised loop has 2 dB or more peak headroom with the reply or footsteps at any offset. C matched B’s bed, cue, response and combined PCM byte for byte. See verifyFinal.txt, checkC.log, movieC.log and corridor-decode.log. An early comparison started before walk.jpg was saved. Rechecking after capture resolved it.

**Final checks** · The lead verified 26/26 Play Mode and 85/85 Edit Mode tests with no skips in playC.xml and editC.xml. The extracted player repeated all seven skip checks at 1920 × 1080, and its four PCM exports matched the original player. See extracted/Artifacts/passage03sound/package.log. The existing URP shadow atlas reduction warning remains. No physical input, focus switching, live speaker sync or unaided listener study. Next check the quiet knock and reply through laptop speakers during a physical pause and resume. No successor launched.

# Task titanic-urp

## Specification

**Sequence** · Passage 01, original stand-alone visual study adjacent to [Titanic P](../chapters/titanic.md). The M5 fixed opening and simplified cast obscure personal reactions. Deliver a 30-second Unity 6 URP Windows player, explorable passage, and captured footage. Keep both chapters, pipeline settings, saves, M5 and rescue rules unchanged. No UE or HDRP migration.

**Intent** · A passenger hears someone behind a closed door while others would walk past. Can his change of attention make you check that door? Frame a reaction and its cause. The playable alternative starts facing the same passenger and door with the cue repeatable. Fictional staging and borrowed costume stand-in. No historical deck reconstruction claim.

**Boundary and proof** · One pre-outcome branch only. Launch into the cut. Passenger in a suit beside a numbered cabin in a warm, lamp-lit wood and ivory passage with cool light from portlights. Show movement, a knock and a visible response. Watch, skip early, mid-action or late, and repeat for identical starting pose, access and control. Pause/focus must freeze time, held skip cannot trigger an interaction. Test silent readability. No outcome, clock, save, forced story change or prior knowledge. Capture the integrated player, inspect motion, test the walk and check for errors.

## Plan

One lead and three parallel specialists in clean contexts. Lead is sole Unity integrator, owns new Passage files, scene, imports, lighting, player, assembly, Windows build, captures and records. Use existing licensed rigged character and surfaces with Unity modular layout. No new Blender source or model production. Keep demo assets out of shared Resources.

- cutscene_director owns editorial intent and single-branch coverage read-only, then edit review.
- cinematic_artist owns timed panels, performance and blocking advice read-only, then timing review.
- cutscene_reviewer independently challenges failure paths read-only, then inspects delivered evidence.
- Four skills. Lead uses neverwas-plan and neverwas-unity, film team and lead use neverwas-cutscene, reviewer uses neverwas-evidence.
- Nine tools. Git and PowerShell for inspection by all, nw.py for lead checks, web and curl for lead reference and asset sourcing, Unity for implementation and tests, Python and FFmpeg for capture automation and encoding by lead, view_image for frame review by team.

**Order** · Agree brief and shot timing from parallel review. Rehearse in a timed layout with watch/skip. Inspect layout before finishing performance, sound, materials and camera. Build in isolation, check in player, compare transitions, review motion and evidence independently then recheck fixes. Lead owns handoff and nw.py check.

### Timed layout A

Director proposed a continuous gesture, artist proposed a return knock with visible contact. Keep the passenger listening. Reserve the answering knock for the player. The cabin number gets a cut to make the source of the interruption clear. Camera stays on the approach side of the passenger. Lower frame stays clear for captions. One route and no outcome variants.

| Shot | Time | Image and sound |
| --- | --- | --- |
| A | 0–4.6 | Low forward move down the passage. Engine bed, approaching footfalls. |
| B | 4.6–10.45 | Compress distance. Two knocks at 6.89 and 7.22. He stops and turns to his left. |
| C | 10.45–14.2 | Number plate. The sound repeats inside the closed door. |
| D | 14.2–20 | Profile lean toward the door, then a soft knock. |
| E | 20–25 | He looks back toward the viewer. |
| F | 25–30 | Return to first-person eye level. Same clear aisle and optional reply after skip. |

The lead owns the playable timing and capture. Passage uses the existing commercial-use CC0 passenger rig and maps detailed in the scene folder. Built-in Animation is a dependency discovered by the first failed compile. Add that module to the project manifest and lock only.

## Evidence and handoff

**Assembly** · The lead assembled the study in `Assets/Neverwas/Passage` with the scene builder in `Editor/MakePassage.cs`. Use the Neverwas menu build command for the saved scene. The first wave worked from clean briefs. The director and artist reviewed the timed stills. The independent reviewer challenged gaze, framing, focus and caption coverage. The asset is a licensed rig with a walk cycle. The performance layers live in the scene. No Blender work or engine comparison.

**Rehearsal** · `Artifacts/passage/rough.jpg` preserved the failed A player sampling. A hidden-window screenshot also failed. A separate test desktop allowed frame capture. B switched the walk clip to legacy sampling and restored the same physical pose on skip. `reviewB.jpg` shows the stop and glance. A straight walk into the passenger failed after that return. B also held a broad stride and a smile. C changes the return heading, stance, glance framing and facial animation. The door action uses a viewport check. The observer can answer twice with a pause between exchanges.

**Finishing** · C passed the walk test. D added the view through the portlights, changed the wrists and held the approach to the door until the profile shot. The director checked C 32 in the full frames at 7, 9 and 21–24 seconds. The artist checked the risk of losing the turn back across the cut. The lead inspected the sequence of motion samples and the encoded film at intervals. The reviewer caught a caption near C 34 that left the source of the reply ambiguous. E names C 32. The reviewer passed the corrected walk at 2.4 seconds and the unchanged watch comparison.

**Local delivery** · `Builds/Passage/Passage.exe` and `Builds/Neverwas-Passage-01.zip` are E. The archive passed CRC and byte comparison on 170 files. SHA-256 b08c047e8ca58157b2ca1bc0af7e7dff5a47f4997d57b354d90ef76ce3f7910c. The frozen M5 archive still matches its recorded hash. `Builds/Passage-01.mp4` is D's clean 720-frame player capture at 1920 × 1080, 24 fps with the same sound samples mixed offline and a selectable English subtitle track. Checked duration, decoded sound around the first knock and extracted all three subtitle intervals. E changes only the post-cut reply text and file formatting.

| Revision and source under Artifacts/passage | Result |
| --- | --- |
| D, editD.xml and playD.xml | 85 Edit Mode and 24 Play Mode passes. T07 checks focus callbacks, skip, gaze, facing away and answering. T08 checks walking and replay mid-reply. |
| E, playE.xml | All 24 Play Mode cases passed again after the caption correction. Repository and whitespace checks passed. |
| E, E.log and check | Watch and skip at 0, 7.14, 14 and 29.98 s restore the same position and view at 30 s on the presentation clock. Paused tick stays still. Combined input cannot answer during skip. E then forward passes the passenger and the reply still names C 32. |
| D, timingD.log | 3,243 frames in 30.01 s on the GTX 1060 6 GB, uncapped 1080p request. Separate from offline movie output. The ordinary player targets 60 fps. URP halves additional shadow resolution to fit its atlas. No sustained performance claim. |

**Limits and next review** · C 32 is fictional. The door remains closed and no passenger outcome is implied. No physical held-key, live Windows app switching, missing-binding injection, enlarged-caption or unaided player trial. The fixed costume, sparse architecture and limited facial actions remain visible. Review the cut and the same space at walking distance before scaling up to crowds. M5 and its G08 status stay unchanged.

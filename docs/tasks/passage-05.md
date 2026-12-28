# Task passage-05

## Specification

**Goal** · Compare lighter characters against [Passage 04 B](passage-04.md) character rendering at the same 150 active passengers in a playable 1080p Unity URP study. Keep the gallery, sound, lighting, initial 72, route, animation intent, wardrobe and display settings fixed. No chapter, asset authoring, source rig, package, project setting, prior build or save changes.

**Expected behavior** · Open with 150 on lighter settings. Walk, look, switch original and light in place (Q), reset, pause and mute. Keys 1 to 5 choose 0, 12, 36, 72, 150. Inspect a face, a walker and distant groups. Maintain identity, expressions at conversation distance and motion. Avoid extra bodies on repeat switches, popping or walking through bodies. Both settings use the same character rig.

**Acceptance** · Same Windows executable at 1080p, 20 s tour each at 150 on both settings, aim for 60 fps and p95 <=16.67 ms on the GTX 1060, report actual results even if missed. Separate timing from offline captures. Preserve 72 as control. Report counts including frustum, geometry, fps, p95 and missed frames. Check matched close and wide frames, near/far reversal, repeated switches, frozen controls, collision, reset, original tests, separate zip and visual comparison.

## Plan

**People** · One lead coordinates, runs Unity and verifies, packages and owns this record, project record and ignored evidence. Four fresh specialists. Wave 1 in parallel under NeverwasPrototype/Assets/Neverwas. crowd05 owns milestone implementation and integration in Passage/Reception.cs, ReceptionMotion.cs, Passage.cs, PassageSound.cs (labels only) and Editor/MakePassage.cs plus new runtime layout files with metadata. Owns controls, guest placement and animation cost. dress05 owns runtime reduction and rendering in Passage/ReceptionDress.cs, Worsted.shader and new dress helpers with metadata. probe05 owns verification modes in Passage/ReceptionProbe.cs and new probe helpers with metadata. Wave 2 verify05 independently challenges integrated build and owns new Tests/PlayMode/ReceptionScaleTests.cs with metadata. Only lead runs Unity. All changes stay in shared checkout.

**Skills (3)** · neverwas-plan for lead, neverwas-unity for runtime writers and tests, neverwas-evidence for independent reviewer and lead. **Tools (9)** · Git, PowerShell and Python for inspection and evidence, nw.py for lead planning and checks, Codex app for ownership, collaboration for fresh sessions, Unity Editor for builds and tests, Windows player for measurements and FFmpeg for lead's comparison.

**Order** · Records, session lists and lock checked. No 05 owner. Desktop creation sees only unrelated local project, remote D:/GameDev/neverwas uses fresh child fallback, fork_turns none. Superseded 02 stays untouched. Verify root and assignment first. Inspect shared implementation, build, test, challenge results, correct and recheck with owners. Stop at 05.

**Contract** · MakePassage.BuildScale to Builds/Passage-05/Passage.exe with NW_RECEPTION and NW_SCALE defines. Editor defaults unchanged, add static previewScale alongside previewReception. crowd05 supplies instance bool scaleStudy and bool lightGuests, void ToggleDetail() in place even during testing, respects pause. DressGuest(renderer,id,near) reads lightGuests. Keep existing near bool for expressive stage (try ~2.4 m light, original thresholds for original), support existing blend indices on light near. Coordinate additional tier directly if needed. Probe uses NW_PASSAGE=scale-check, scale-timing, scale-movie. Under Artifacts/passage05/check and movie use subfolders original and light with same JPEG names as 04, 480 frames each movie. Timing writes timing/ms-{original|light}-{72|150}.txt and summary logs. Keep 04 modes intact. No competing Unity runs.

## Evidence and handoff

**Implementation** · One lead and four specialists in fresh sessions. The remote checkout used the child fallback. crowd05 handled the separate build, placement, controls and labels (the label lives in PassageSound.cs). dress05 handled runtime mesh reduction. probe05 built the matched route, probes and measurements. verify05 added three independent Play Mode cases and reviewed the output. The lead ran Unity and prepared the comparisons. The saved scene still opens Passage 03 and 04 keeps its 72-person pool. See Artifacts/passage05 for raw local evidence.

**Layout** · The original 72 stay in place. Another 26 groups of three occupy the sides and entrance. At 150, 144 guests converse and six walk the established oval. A spacing check found 0.88 m between the closest standing pair and 0.96 m from the walking circuit to the closest stationary guest. Independent 240 Hz route reconstruction gave 0.838 m minimum horizontal camera clearance. The live player resolves collisions separately.

**First build A** · Original used 167,729 vertices near and 12,549 far. Light used 29,819 near and 5,740 far. Only these runtime meshes and the range of the expressive tier changed between settings. At 150 the first uncapped light-first run gave 99.48 fps and 12.748 ms p95 for Light, 52.02 fps and 21.778 ms p95 for Original. Both completed the switching and movement checks. verify05 recomputed both timings from samples. Paired captures showed broken jacket backs and a sleeve stretching to the waist at wide150, a damaged ear at tour0460 and a jagged tie at tour1150. Returned the reduction code to dress05. See takeA/check, takeA/quick, checkA.log and quickA.log. Exclude these timings from final results.

**Revision B** · Keep the full head on the expressive tier. Use finer cells around the hands, collar and lapels. In both light meshes, separate cells by the dominant bone so a moving hand cannot drag a neighbouring coat along. The same source, material, eight near shape channels and hall lighting serve both settings. The grid simplification runs once on load. The player holds all four meshes for live comparison. No memory or startup saving established.

| Setting | Near vertices | Far vertices | Enter near | Leave near |
| --- | ---: | ---: | ---: | ---: |
| Original | 167,729 | 12,549 | 5.25 m | 5.85 m |
| Light | 66,989 | 11,445 | 2.40 m | 3.00 m |

The camera also has padded entry and exit boundaries. Standing guests outside the near tier animate at 15 Hz. Walkers still sample each frame. The timing difference includes how often characters receive expression updates. It cannot be attributed to vertex counts alone. The light counts exceed the initial proposal because the first pass visibly damaged clothing. At tour0460, 41 guest bounds intersected the frustum with both settings. Original had 11 detailed characters and 2,221,489 character vertices in those bounds. Light had four and 691,421. The nearest face retained its expression. The first pass's broken ear, jacket backs and stretched sleeve were corrected in the matched frames. Fingers, cuffs, distant faces and hems still lose definition.

**Measured performance** · Standalone Windows D3D12, GTX 1060 6 GB, 1920 × 1080 at render scale 1, vSync off, uncapped. Each measurement follows two seconds of warmup with the same 20-second camera walk. NW_PASSAGE=scale-quick ran 150 Light then Original at 86.10 and 51.86 fps. NW_PASSAGE=scale-timing ran 72 then 150, Original first for both, yielding 51.29 and 84.06 fps at 150. Pool both 150 runs per setting, divide total frames by elapsed time and use nearest-rank p95 of the end-of-frame intervals. No screenshots during timing. The playable version targets 60 fps.

| Active | Setting | Peak in frustum | Peak detailed in frustum | Frames | Elapsed s | Avg fps | p95 ms | Over 16.67 ms |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 72 | Original | 72 | 12 | 1,236 | 20.00338 | 61.79 | 18.670 | 460 (37.22%) |
| 72 | Light | 72 | 3 | 1,909 | 20.00500 | 95.43 | 13.174 | 0 |
| 150 | Original | 128 | 15 | 2,064 | 40.02055 | 51.57 | 21.9972 | 2,031 (98.40%) |
| 150 | Light | 128 | 5 | 3,405 | 40.02318 | 85.08 | 14.4475 | 2 (0.06%) |

At 150 this is a 65% increase in average fps. Light met the study's p95 goal. Its slowest frame took 20.95 ms. Frustum counts use guest bounds before occlusion. Roughly 65–66 guests were in frame on average, including people obscured by others. This is a short camera route through a room, with movement and controls exercised separately. See timingB.log, quickB.log, timing/ms-*.txt, quick/ms-*.txt and summary.json.

**Checks and independent review** · buildB.log succeeded. verify05 verified codeB.txt against all 13 paths, matched active and frustum counts across all 15 capture pairs, repeated the timing calculation, inspected revised close and wide frames against A and confirmed executable and game assembly hashes on extraction. Lead ran 33/33 Play Mode and 85/85 Edit Mode cases with no skips (playB.xml, editB.xml). ReceptionScaleTests covers switching mid-blink with independent listener, expression vertex data, clothing, walker and view retained, turning back, toggling at zero, focus loss and contact with an added guest absent at 72. Standalone scale-check tested both modes including pause, mute, reset and a moving pinch point at 0.660 m. See checkB.log and extracted/Artifacts/passage05/packageB.log. URP still reduces the shadow resolutions of the six spotlights to fit the atlas on both settings. Repository and whitespace checks passed.

**Delivery** · verified

- Run Builds/Passage-05/Passage.exe or extract Builds/Neverwas-Passage-05.zip. All 170 shipped files passed ZIP CRC and byte comparison. SHA-256 89cc06db14107922e2f2d622a2c6131b743d12fa1860d6e7b75bb4794f15dd65. The extracted player repeated both modes successfully. Rebuild with MakePassage.BuildScale.
- Default 150 Light. WASD walks, mouse looks, Q switches in place, 1 through 5 set 0, 12, 36, 72 or 150 and restart. R resets at current density and detail, M mutes, P pauses, Esc quits.
- Watch Builds/Passage-05-comparison.mp4 for paired views with native pixel crops, Builds/Passage-05.mp4 for Light alone or open Builds/Passage-05-comparison.jpg. Both videos fully decoded at 1920 × 1080, 480 frames at 24 fps, 20 seconds with stereo AAC from the existing ReceptionRoom loop and fades. Checked sample playback, approach, eye line, passing walker and return. The label reports aggregate player results measured separately from the offline exports.

**Limits and next action** · Physical keyboard, mouse and speaker checks, sustained play and other computers remain untested. Changes of detail can be seen around a passing guest, especially on hands and faces. The shared rig makes repetition apparent. Use Light as a candidate for the next comparison with distinct silhouettes and two moving groups sharing a doorway. No successor launched.

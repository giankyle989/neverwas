# Task letter-realism

## Current state

**Status** · The prototype branch now uses the approved 35B, 15E and 10B meshes. The earlier private trial reports describe the state before the branch handoff.
**Owner** · Lead 01a2c595-83c0-7563-811b-54aa411cce37 in C:\GameDev\neverwas-letter-realism on task/letter-realism.
**Revision** · Prepared from main 223ae24 and based the clean new branch on the pushed cdeade6 before editing. VF06e and VF07d remain protected.
**Next** · Continue from task/letter-realism. Keep the K source for future refits and use the refined clerk for in-room comparisons.
**Limits** · Parcel silhouettes repeat. Broken trim highlights, outlined flyaways and soft knuckles remain visible up close. Unity 6000.7.1f1 tested in Local/Realism. Pinned 6000.3.30f1, physical input and foreground frame pacing unverified. Local captures and Windows builds are excluded from Git.

## Specification

**Goal** · Try a believable young adult postal clerk, tactile textiles and wood, natural window light and expression in The Last Letter at the same first-person distance.
**Starting point and scope** · [Clerk](../../art/letter-clerk.md), [room](../../art/letter-office.md). Read-only controls under C:\GameDev\neverwas-visual-foundation\Artifacts\vf07-measured, original scripts under Local/VF06 and bundle under Local/VF01Mesh there. Reference is the generated concept C:\Users\kylel\.codex\generated_images\01a2c595-83c0-7563-811b-54aa411cce37\exec-f68a69cb-f984-4016-9b8d-960bbfe84e74.png. No flat substitute.
**Expected behavior** · Revise the existing layered full figure, preserve desk placement and rig, compare the matched counter, room, and blink. Keep the camera, room geometry, choices and reset. Restore previous import on failed check.
**Acceptance** · Anatomical eyes, nose and mouth, fitted collar, no exposed sockets, floating hair or visible hand or desk penetration at 1620x1080. Match 06e eyes within 20 mm, counter and desk hands within 5 mm. Evaluate both reactions and retry against existing probe and LetterRoomTests. Show the actual Unity image even if the artistic target remains open.

## Further refinement requested after E

**Scope** · Bring hair, skin, clothing and hands closer to the original concept. Reuse ownership, branch and twenty skills below. Add model-uv and imagegen for 22 skills, and the built-in image generator for a fifth tool. Use a four-quadrant material texture and shader coordinates tied to skinning. Reopen 09 and C07. No baked illumination. Source D 4abb661a, FBX 806ed502, Artifacts/E and the original player remain controls. D has molded locks, unbroken wool, broad smooth skin and blunt fingertips. Address silhouette and fit first, then surfaces and expressions. Retain dressed A-pose, original camera, desk and choices. Preserve the bundle body. No change to room layout, story, HUD or pinned version.
**Acceptance** · Require visible grooming detail with irregular hair edges, differentiated skin, defined eyelids and lips, shaped fingers with nails, natural shoulders, shirt placket, tailoring and material separation at matched player distance. Preserve thresholds above and no visible detached details through the return, dispatch, blink and retry. Benchmark with the existing 600-frame probe at both sizes. Compare actual 1620×1080 counter, entry and hand angles. Keep rejected revisions and correct any break in fit or import before delivery.

Wave 4 | Input D plus E
blender_specialist | refine-model, neverwas-blender, model-scene, model-diagnose, model-forms, model-fit, model-silhouette | Sole Blender writer under art/blender/letter-realism, Local/Clerk and Artifacts/Clerk. New revisions from F onward. Build refit and obtain review before detail.
asset_reviewer | neverwas-asset-review, model-review-visual | Independent matched comparison with E and concept. Review forms before detail.
technical_artist | model-review-technical, model-materials | Read-only advice on surface anchoring, finger constraints and material separation.
Lead | neverwas-unity | Character shader, lighting and captures, prepare isolated player. Protect the desk.
Wave 5 | Input reviewed fit
blender_specialist | model-detail, model-topology, model-uv, model-materials, model-rig, model-optimize, model-compare, model-export | Refine and verify hands, groom, tailoring, rig and reopened source. Stage private FBX after review.
asset_reviewer | model-review-technical, model-review-visual | Inspect reopened mesh, hand placement and surfaces before game import.
Wave 6 | Input reviewed export
Lead | neverwas-unity, neverwas-plan | Import, verify D3D player, compare E and latest images, check tests, controls and handoff.
asset_reviewer | neverwas-evidence | Review integrated result and retests. Hold final acceptance on lost contact or failed gesture.

## Semi-realistic office extension

**Goal** · Match the refined clerk throughout the visible post office using light and material work. Keep the previous L player and all geometry, camera, choices, HUD and timing intact. Compare exported triangles in each clerk generation and the static room. The current bright fittings and plain stacked parcels look flat beside the uniform. Improve walnut, wall finish, brass, paper and wax, mat, glazing and leather. Preserve first-look contrast on the seal, face and outgoing tray and legibility behind the HUD. Retain L if the integration fails. No export or editor changes to Blender sources.

**Plan** · Same branch, base, path and owner above. One lead and two specialists for one small Unity feature. Four skills for this extension are neverwas-plan, neverwas-unity, neverwas-evidence and imagegen. Five tools are Git, nw.py, image generation for a material atlas, Unity and Windows player. Lead alone operates Unity. Same tested editor and private copy as L. New evidence starts at M. Repeat smoke, Edit and Play Mode tests, 600 samples at each resolution below 16.67 ms synchronized p95, unchanged FBX hashes, check, diff and review. Retain L and separate build folder. No shared scene edits.

Wave 7 | Input K source and L player, C:\GameDev\neverwas-letter-realism
unity_integrator | neverwas-unity | Sole writer LetterArt.cs and LetterRoomTests.cs. Assign material atlas to room and letter, identify movable envelope finishes, test assets. No editor. Stop for missing sources or ownership conflict.
verification_engineer | neverwas-evidence | Read-only review of FBX counts, L reference failures, integrated M captures and unchanged controls. Stop on lost interactions or contrast.
Lead | neverwas-plan, neverwas-unity, imagegen | OfficeSurfaces image and shader with metadata, LetterLight.shader, checks, player, review evidence and records. No unrelated assets.

**Geometry control** · Independent FBX index counts show 39,684 triangles on the original stylized VF06e clerk (98101a8b), 63,566 on D/E (806ed502) and 113,844 on K/L (d5f3febb). The 123 static office batches total 130,108 triangles (6ddc9b22). The K clerk and office together total 243,952 before runtime primitives and UI. These counts describe exported assets only. The material extension keeps both FBX files byte identical.

**Implementation** · The generated four-swatch OfficeSurfaces.png contains walnut, plaster, brass and paper. The shader treats the samples as linear variation data. Finish 0 includes wrapped bundles and book covers. The closer desk props also use reflected light from the window and amber lamp. The paper box and red wax cylinders use local coordinates on finishes 17 and 16 so detail follows the moving letter. No change to the choices, original HUD, camera or input.

## Full clerk budget feasibility

**Goal** · Adopt the O semi-realistic character and room treatment in the art bible. Check 10,000 to 15,000 exported triangles per complete dressed clerk. The room by itself is 130,108. Do not change the protected K source, game FBX, original builds, tests, shader, HUD or post office. Variants and captures are local studies. Keep the current production target open if fidelity drops.

**Control and failure** · Same branch and ownership above, K f77d0d6f and runtime d5f3febb, Windows player O. At 113,844 triangles the dressed clerk exceeds either limit. Require front and side silhouette, cloth and hair, gaze, full blink, reaction, hand contacts, legible choices and retry to hold against matched O views. Reject a visible regression even when tests pass. Check weights, UVs, counts and touch points. Review map and deformation evidence before export. No new design, blockout, detailing, baked textures, material changes, transitions or collisions. Check 08, 09, 12, 13, 14 and 15, C06, C07, C09 and C10. Treat C01–05 and C08 as inherited, recheck material appearance. Failed samples may be staged only as labeled diagnostic comparisons. Preserve O and restore private Unity copy after verification.

**Staffing** · One lead and three specialists in the same assignment. Seventeen skills are model-technical, neverwas-plan, neverwas-unity, neverwas-evidence, refine-model, neverwas-blender, model-scene, model-diagnose, model-topology, model-uv, model-rig, model-optimize, model-compare, model-export, neverwas-asset-review, model-review-visual and model-review-technical. Five tools are Git, nw.py, isolated Blender 5.3, Unity and Windows player. No live bridge. Run matched player smoke checks, automated tests for viable imports, diff and repository checks. Keep the production clerk until evaluated and approved.

Wave 8 | K/O in C:\GameDev\neverwas-letter-realism
blender_specialist | refine-model, neverwas-blender, model-scene, model-diagnose, model-topology, model-uv, model-rig, model-optimize, model-compare, model-export | Exclusive Blender operator. Local/Budget and Artifacts/Budget only. Save separate lightweight fitted trials, measurements and reopen checks. Get independent review before staged FBX.
asset_reviewer | neverwas-asset-review, model-review-visual, model-review-technical | Read-only reference and source review, report integration gate for comparisons and visual failures.
technical_artist | model-review-technical | Read-only independent per-part audit and feasibility constraints, advise operator and lead.
Lead | neverwas-plan, neverwas-unity | Update docs/design/art-bible.md, cross-references and task record. Own private test imports and evidence.
Wave 9 | Reviewed diagnostic exports
Lead | neverwas-unity | Sequential player comparisons, tests, restore verified O inputs, inventory and limitations.
asset_reviewer | neverwas-evidence | Independently compare all experimental results to O and review standard and decision.

## Close conversation budget study

**Brief** · Test the proposed 25,000–35,000 triangle range for the same fully dressed clerk at the counter. Try 25k, 30k and 35k. Use K f77d0d6f and player O as reference and 15C as the prior visible failure. Preserve mouth closure, eyes, hair volume, lapels, sleeve join, finger contact and fingernail shape. Keep the same 30 skinned parts, skeleton, UV data semantics, office, textures, HUD and behavior. Compare the same Windows cameras at native resolution. A passing room test alone cannot establish equal appearance. Do not replace the game asset.

**Assignment** · Continue on the same verified branch, base, path and owner. Same one lead, three specialist roles, 17 skills and five tools as waves 8–9. Consolidate surface checks with technical review, lead covers Unity. No additional material creation. Same stages and review gates. Check source and deformation before diagnostic export. Retain rejected variants. Compare Unity import CSV, player smoke, LetterRoomTests, 600 samples per resolution, unchanged room, reset and contact. Run diff and model checks. Restore the private control. No LOD switching, release, live-input or population claim.

Wave 10 | K source, O and 15C, C:\GameDev\neverwas-letter-realism
blender_specialist | refine-model, neverwas-blender, model-scene, model-diagnose, model-topology, model-uv, model-rig, model-optimize, model-compare, model-export | Exclusive operator on new trials under Local/Budget and Artifacts/Budget. Reopen and check. Stage new private FBXs after independent review.
technical_artist | model-technical, model-review-technical | Read-only review of cost distribution and weaknesses of 15C. Verify new samples.
asset_reviewer | neverwas-asset-review, model-review-visual, model-review-technical | Assess source against K and 15C, mark any visual failure, gate diagnostic exports.
Lead | neverwas-plan, neverwas-unity | Own private Unity copy and probes in Local/BudgetUnity, comparison viewer and task and project records.
Wave 11 | Reviewed diagnostic exports only
Lead | neverwas-unity | Test sequentially against same reference. Keep verified game inputs intact.
asset_reviewer | neverwas-evidence | Independently assess integrated Unity quality, limits and recommendation at each distance.

## Plan

One lead integrates Unity, shader, scripts, metadata, verification and docs. Three specialists across waves, technical artist also advises on materials. 20 distinct skills across planning, evidence, refinement, Blender, scene, diagnose, forms, silhouette, fit, detail, topology, optimization, materials, rig, compare, export, asset review, technical and visual reviews and Unity. Four tools are Git, nw.py, Blender 5.3 in isolated background mode as in VF06 because live MCP is unavailable, and Unity 6000.7.1f1 on a disposable project copy. Preserve pinned version. No use of 9876.

Wave 1 | Input cdeade6 and concept
blender_specialist | refine-model, neverwas-blender, model-scene, model-diagnose, model-forms, model-silhouette, model-fit | Sole Blender writer in art/blender/letter-realism and Local/Clerk, Artifacts/Clerk. Verify scene, diagnose stylized proportions, present first clothed assembly for independent review before detail.
asset_reviewer | neverwas-asset-review, model-review-visual | Read-only baseline and independent blockout gate. Check features, head silhouette and contact.
technical_artist | model-review-technical, model-materials | Read-only technical checks on imports, landmarks, weights and performance shader. Identify material controls.

Wave 2 | Input reviewed assembly
blender_specialist | model-detail, model-topology, model-optimize, model-materials, model-rig, model-compare, model-export | Finish detailed clothed source, verify and reopen, stage FBX under Local/Clerk after review. Retain separate layered fitting source.
asset_reviewer | neverwas-asset-review, model-review-technical | Review saved details, surfaces and deformation before import.
Lead | neverwas-unity | Stage shading and test harness independently in wave 1. Import only reviewed export, verify matched images, build and controls.
Wave 3 | Input integrated result
asset_reviewer | neverwas-evidence | Review integrated comparison and control. Repeat after corrections.
Lead | neverwas-plan | Check diff, nw.py check --model letter-realism, evidence, record limitations. Stop on ambiguous inputs or unsafe ownership.
## Detail evidence

The four-swatch texture is a generated material study of cheek skin, navy wool, ivory cotton and dark hair in Art/Resources/ClerkSurfaces.png. It contains no face or clothing image. Use linear sampling for relative color and roughness. The brush of light across the hair follows the sculpted locks. The articulated face uses the measured eye frame. Finger joint coloration and nail tips use per-vertex coordinates. The room keeps its original camera positions, with additional inspection views in the development player. The main camera uses SMAA.

The previous E player has no nails or packed surface coordinates. Two of four LetterRoomTests failed as expected in Artifacts/F-red-PlayMode.xml before import. J passed both checks after integration. At each step of the letter crossing, bake the current hand and nail vertices. Evaluate the low contact plane within half a millimetre, retaining the 5 mm physical landmark requirement even if two fingertips sort differently. A free vertex elsewhere in the hand cannot satisfy that check.

**Source review** · F 55881a13 passed independent assembly inspection. New sleeves slope from the waistcoat and eye centers hold. H was rejected for the jagged armholes, a small overlap at the bow tip and chipped thumbnails. The refit lifted the bow from the chest, adjusted sleeve ease and rounded nail beds. Images and measurements are grouped by source revision under Artifacts/Clerk. D/E evidence below pertains to the prior trial.

**J source handoff** · Artifacts/Clerk/J holds the reopened 37f825f7 source measurements, breakdown, checker, wire, angles and occupancy tests. All four contacts are within 0.74 mm before and after FBX reimport. Visible sleeve self-contact and skin crossings are zero at all 46 integer samples. Cuff and waistcoat layer joins remain deliberate. The 30 meshes share a 34-bone rig with one or two influences per vertex. UV0 stores undeformed X and Z in metres, UV1 stores Y, UV2 encodes either the desk-space hand plane, each curved lock’s sweep or the nail plate coordinates. Mirrored texture repeats are intentional. UV overlap is unsuitable for baked lighting. The complete body remains in the source with 17,581 vertices. Export hides covered skin, retaining 10,428 body vertices. The staged FBX 64f84351 retains all three channels through the Blender round trip with zero measured difference. The reusable exporter generates those channels on a private copy.

**K source handoff** · The J portrait exposed a thin navy opening under the throat. In K the inside of the collar extends beneath the neck. The refit removed 44 self-intersections at the thumb webs. Artifacts/Clerk/K/web.json retains 54 pairs at the closed mouth and 16 where the pointed collar joins its band. These surfaces deliberately meet. The review found no exposed opening at the join. See portrait-detail.png, tailoring-detail.png, contacts-fbx.json and intersections.json there. The same 46 samples and the four fingertip controls pass, with a measured paper clearance of 3.89 mm. UV round trip error is zero across 30 meshes, weight error at most 5.97 × 10⁻⁸. SHA-256 prefixes are f77d0d6f for the source and d5f3febb for the runtime FBX. Use the command in [export_clerk.py](../../art/blender/letter-realism/export_clerk.py) on the original saved revision to recreate the channels and animation without altering the fitting file. Revalidate the topology and layout before adapting that script to any further revisions.

**Surface changes after J** · Wrap the beard pattern around the jaw and fade it at distance, soften brow, eyes and nail tips, increase contrast between skin, cotton, wool and silk and give the hair a warm directional sheen. Reduce the width of the contact shadow on the desk. The comparison control remains E.

## Automatic clerk LOD trial

**Goal and scope** · In C:\GameDev\neverwas-letter-realism, same task, owner and revision above, demonstrate automatic two-way switching in a playable private build. Reuse verified 35B 6c04ecf8, 15C 6e33f814 and 10B 6d06fc75 on a single animated rig. No Blender or production edits. Keep O d5f3febb, game settings, HUD, desk and gameplay unchanged. Save scripts under Local/LodTrial and build from the private Local/Realism copy, restore after testing. No shipping or budget decision.

**Acceptance** · Compare the fixed 35B control, which never reduces at distance, with all three triangle counts and exactly one active clerk. Walk both ways, test reversals, stationary camera, teleport, corner, retry and both letter outcomes. Start with ground distance from the clerk, near at 2.62 m or closer, far at 3.73 m or further. Use a 0.20 m return band. Record actual switches and matched Unity views, moving footage, geometry and timing. Reject holes, missing rig, repeated toggles in a band or disruption to play. Report any visible discontinuity. Verify private import, player smoke, room and LOD tests, control hashes, independent review, git diff --check and model checks. Original production input and controls remain available if the trial fails.

**Assignment** · One lead, two specialists for this small feature, four skills and five tools. Git and nw.py for ownership and checks, Unity Editor and Windows player run sequentially by lead, video encoder for presentation. Existing reviewed exports only. Recheck integration after any fix.

Wave 12 | Local/LodTrial sources only, cdeade6 and current letter-realism inputs
unity_integrator | neverwas-unity | Write only ClerkLod.cs and its meta. Bind compatible levels to one skeleton and verify selection.
verification_engineer | neverwas-evidence, neverwas-unity | Write only ClerkLodTests.cs and its meta, challenge state changes and controls.
Lead | neverwas-plan, neverwas-unity, model-compare | Own staging, room hookup, capture tools, verification and records.
Wave 13 | Private Unity player and matched captures
verification_engineer | neverwas-evidence | Independently inspect integrated code, tests, switch captures and handoff.
Lead | neverwas-unity | Restore and verify controls, retain separate trial and evidence.

## Near switch refinement

**Brief** · Same owner, checkout and base as above. Reduce the visible change of forelock and shoulder outlines between 15C and 35B on approach and retreat. Artifacts/Lod03-Tour at 2.72 m, frames 63–65 and 211–213 are the failures. Preserve 35B, 10B, K, 15C, all old outputs, budget (14,997 triangles), facial features, hands, rig, lighting, gameplay, distances and production. First correct the 15C hair coverage and shoulder contours in a private revision. Recheck the far switch. If necessary test additional local corrections. Only certify the change.

**Checks** · Require smaller visual and measured mismatch at both hair and shoulders in the matched Unity view, no new holes or deformation, no loss of hand contact or flicker, unchanged near and far controls. Review both sides of the far band. Use the same camera, motion and tests, seven PlayMode cases, actual rendered player, 600 samples per size, model evidence and git checks. Restore private staging and retain comparisons and separate build. Record exceptions and any visible tradeoffs.

**Staffing** · One lead (records and Unity integration), three specialists. Same 18 skills as refinement preview, six tools (Git, nw.py, Blender with the established private background workflow where MCP is unavailable, Unity Editor, Windows player, FFmpeg). Retain one operator and independent gates. Reuse prior room and materials. C01–05 and C08 inherited with no new blockout or bake. Check 05 and 08/C06 form and topology, 09/C07 mappings, 12/C09 deformation, 13 cost, 14 saved comparison and 15/C10 reimport and player. No production update.

Wave 14 | Local/Budget/15C.blend against 35B, original Lod03, then saved corrected source
blender_specialist | refine-model, neverwas-blender, model-scene, model-diagnose, model-forms, model-silhouette, model-topology, model-uv, model-rig, model-optimize, model-compare | Exclusive correction in new Local/Budget and Artifacts/Budget files. Reproduce, preserve, repair and reopen.
technical_artist | model-review-technical | Read-only dependencies, counts and verification of maps, weights, fit and export.
asset_reviewer | neverwas-asset-review, model-review-visual, model-review-technical | Read-only baseline, then source review before diagnostic export.
Lead | neverwas-plan, neverwas-unity, model-compare | Own Local/LodRefine, private integration and matched probes.
Wave 15 | Independently reviewed source
blender_specialist | model-export | Stage diagnostic export and reimport evidence after clearance.
Lead | neverwas-unity | Private Unity import, comparisons, tests, separate build and rollback.
asset_reviewer | neverwas-evidence, model-review-visual | Independently assess integrated comparison, near and far transitions, regressions and verdict.

## Branch handoff

**Request and control** · Push the accepted semi-realistic prototype and refined LOD trial to origin/task/letter-realism from the verified assignment above. Preserve the current full-detail K/O state in the first commit. In the second, use the exact 11 files from the verified Lod15E manifest, together with the three editable Blender sources. The working tree previously omitted the automatic switch and its models. Check for missing pairs, stale trial inputs and accidental inclusion of local material. No merge to main, force push, generated output, other worktrees or unrelated changes.

**Verification** · One lead and one independent reviewer, three skills (neverwas-plan, neverwas-unity, neverwas-evidence) and four tools (Git, nw.py, Unity and PowerShell). The existing visual and technical approvals apply only to identical inputs. Check source and staged hashes allowing Git text normalization, inspect the diff, run repository checks and confirm remote HEAD. Reopen actual discrepancies before pushing.

Wave 16 | Verified Lod15E and the current letter-realism assignment
Lead | neverwas-plan, neverwas-unity | Own both commits, packaging and push from this checkout.
scope_reviewer | neverwas-evidence | Read-only comparison of the integrated branch with the approved trial, retained controls and request.

## Evidence and handoff

### Branch contents

Commit `addf264` preserves the full-detail Unity reference. The following commit packages the [three Blender sources and matching runtime resources](../../art/letter-clerk.md#current-semi-realistic-clerk), controller and tests. The eleven Unity files match the tested Lod15E manifest after Git line-ending normalization. The three Blender source hashes match their export records. The development player includes the `-lodWalk` camera probe. Run it in a fresh output directory for each comparison. Local scripts, captures and player binaries stay outside Git. Independent review confirmed the staged assets and metadata. The branch handoff rerun passed all seven Play Mode tests without skips in Artifacts/LetterBranchHandoff.xml. Repository and model checks passed.

### Near switch results

**Private trial** · Play Builds/The-Last-Letter-Refined-LOD/Neverwas.exe. Approach with W and retreat with S. Artifacts/Lod15E-Tour/Before-After.mp4 compares the Lod03 and Lod15E camera recordings at one-third speed. Clerk-LOD.mp4 is the full nine-second walk at normal speed. Detail.png shows the old medium, revised medium and fixed near model at 2.72 m with 2× magnification. Near.png and Far.png show the two threshold bands at native size. None of the titles appear in gameplay.

**Correction and source review** · 15C lowered the sleeves, widened the vest and had a smoother highlight and a lower centre at the crown. 15D 1eb5f58f restored the source shapes, adjusted the strand normals and traded lengthwise segments for 80 strips in the existing 832 hair wisp triangles. The front shoulder still had an angular join. 15E 6aef81fd reallocated one upper arm row to the cap and concentrated 63 short strips above the forehead. It leaves fewer wisps at the temples and less upper arm roundness. The completed shape uses a 1.6 mm forward offset like 35B. See Local/Budget/Seam-study.md. Blender MCP was unavailable. The sole operator used isolated Blender 5.3.1 background sessions as in the prior study.

Independent checks passed 05, 08/C06, 09/C07, 12/C09, 13 and 14 on the saved revisions. Only Sleeves, Waistcoat, FaceHair, FaceFringe and HairWisps changed. Hands, facial features and the other meshes stayed intact. Both candidates passed all 46 sleeve poses and three breathing samples. Only 15E was exported. Artifacts/Budget/15E/roundtrip-corners.json verifies FBX 35e02e9e at 14,997 triangles, 30 parts, 34 bones, 1–3 influences with zero UV drift and maximum desk reference deviation 0.739 mm.

**Unity 15/C10** · The sole staged difference from Lod03 was Clerk15.fbx. The walk CSV and all 222 frames outside the middle level matched byte for byte. The 48 middle frames changed. Both directions switched at the original frames 41, 64, 212 and 237. The same 35B and 10B matched controls were used for the comparisons below. Values are average absolute RGB channel differences on a 0–255 scale within predefined regions in regions.json. Lower values mean closer pixel matches at the same camera position.

| Distance | Region | 15C | 15E |
| --- | --- | ---: | ---: |
| 2.72 m vs 35B | Hair | 4.57 | 3.71 |
| 2.72 m vs 35B | Screen left shoulder | 4.89 | 1.42 |
| 2.72 m vs 35B | Screen right shoulder | 5.24 | 1.83 |
| 3.63 m vs 10B | Hair | 2.94 | 3.66 |
| 3.63 m vs 10B | Screen left shoulder | 4.06 | 2.81 |
| 3.63 m vs 10B | Screen right shoulder | 4.49 | 2.46 |

The near switch improves most at the sleeve caps. The foreground strand pattern matches more closely in stills. Adjacent moving frames include camera motion, pose and shading changes. Their raw hair differences in steps.json were almost unchanged at the near switch and slightly higher at the far switch. Independent review passed the scoped near refinement at 15/C10. Both sleeve tops now start at y=319 in Near.png. The hair retains some speckle and a visible highlight change to the smoother 10B model. No missing geometry, extra switches or broken hand contact in the checked motion.

**Verification** · Both player probes and all seven Play Mode tests passed (Artifacts/Lod15ETests.xml). Close HUD, blink, both reactions, full figure and hand closeups matched previous captures. GTX 1660 on Unity 6000.7.1f1, synchronized render and readback p95 of 5.42 and 8.11 ms at 720p and 1080p over 600 samples each. Same limitations as Lod03. No performance claim. Verified 315 player files. The private copy was restored and all 11 staged paths checked after reimport. See Artifacts/Lod15ERestore.log. Local/LodRefine retains scripts and the manifest. No production swap. Repository and model evidence checks passed.

### Automatic LOD results

**Trial** · Builds/The-Last-Letter-Auto-LOD/Neverwas.exe is a separate Windows development player. Walk forward from spawn to get 35B, then back almost to the rear wall for 10B. At spawn the player sees 15C. R resets the pose, letter and selected mesh immediately. Local/LodTrial holds the adapter, tests, recorder, staging and evidence scripts. Production assets and the standalone O player remain unchanged.

**Implementation** · The single clerk rig starts with 35B. ClerkLod validates the 30 parts of all three imports by name, topology, indices, UV channels, 34 bone names in order and bind matrices before applying 15C at spawn. The adapter reuses the animated skeleton, materials and 30 active renderers. LateUpdate evaluates horizontal camera distance after movement. Each change swaps shared meshes once. All three sets stay resident. Direct switches with a 20 cm buffer prevent repeated toggles from small reversals. There is no crossfade or change to gameplay rules.

| Direction | Switch | Threshold | First observed frame at 30 fps | Measured distance |
| --- | --- | ---: | ---: | ---: |
| Approach | 9,997 to 14,997 | ≤ 3.53 m | 41 | 3.502 m |
| Approach | 14,997 to 34,995 | ≤ 2.62 m | 64 | 2.603 m |
| Retreat | 34,995 to 14,997 | ≥ 2.82 m | 212 | 2.855 m |
| Retreat | 14,997 to 9,997 | ≥ 3.73 m | 237 | 3.733 m |

**Evidence** · Artifacts/Lod03-Tour/Clerk-LOD.mp4 is a nine-second scripted walkthrough at the gameplay field of view. Each frame uses the Unity player camera after a normal update and skinning cycle. A title band added during encoding shows the actual active triangle count from walk.csv. The HUD stays hidden during this recording. Approach.png shows the three distances. Far.png and Near.png show matched crops at 3.63 and 2.72 m reached from both directions. The near change is most apparent in the hair highlight and cuff edges. The far change is subtler in the buttons and shoulder outlines. The independent review checked the frames before, at and after all four changes and found no missing figure or broken hand contact. All 270 JPEGs match the Lod01 walking probe. Both still pairs have slight background pixel variation even at fixed camera and pose, so use them for visual comparison.

**Corrections** · In Lod01 an instant camera jump and immediate manual render in the same Update skipped skinned geometry and failed the isolated clerk-0 smoke frame. The normal walking probe already yielded each frame. Give the inspection camera a frame after each jump and let LateUpdate make the selection before capturing. Lod02 passed the smoke check, but its separate automatic render target returned black JPGs in both hidden runs (Lod02-Tour and LodLive-Tour). Exclude both sequences. Lod03 retains the corrected inspection timing and explicitly renders the camera after each yielded step. Artifacts/Lod03Tests.xml reports seven passes with no skips. Three new PlayMode tests check mesh identity, single rig, exact thresholds, reversals, stillness, side movement, direct jumps and reaction continuity. The four room tests use the 15C mesh at spawn for the private visible-layer assertion. The neutral-pose test retains 35B. Both letter choices, pause, repeat rejection and retry passed the player smoke test. The entry and retry HUD frames match Budget15C and the counter HUD matches Close35B byte for byte. All 41 smoke images match Lod02. All 315 copied player files matched the development build after excluding its Unity backup folder.

**Limits** · The GTX 1660 offscreen D3D11 render and readback p95 values were 5.55 ms at 720p and 8.05 ms at 1080p. Timings cover the original spawn-to-counter benchmark path at 720p and 1080p with 120 warmup and 600 measured frames per resolution. Draw reads the completed pose from the previous tick. The rear 10K state appears in the walkthrough only. These samples do not establish a performance gain, crowd scalability, manual input or foreground frame pacing. Unity 6000.7.1f1 was available. Pinned 6000.3.30f1 remains untested. Artifacts/Lod03Restore.log records successful reimport after restoring all 11 staged paths. The private copy and game FBX both match d5f3febb. Repository and model evidence checks passed.

### Close conversation results

**Recommendation** · Use 35B as the starting point for the next close conversation test. Saving 78,849 triangles (69.3%) leaves the clerk recognizable at the counter, with the cuff trim and desk contacts intact. The hair catches a broader highlight, individual strands are less varied and the brows are smoother. Keep K and player O as the visual reference. The test sets no universal limit and installs no new distance levels.

**Matched trials** · Each row uses the complete dressed clerk. The room, textures, lighting, rig, HUD and behavior were held constant. See Artifacts/conversation.html for the interactive comparison with 15C and the original, including a cost breakdown. Local/Budget/Close-study.md records the source revisions. Local/BudgetUnity contains the private import probe, scripts and gallery checks.

| Player folder | Blender | FBX | Triangles | Unity vertices | 720p p95 | 1080p p95 |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| CloseRef | f77d0d6f | d5f3febb | 113,844 | 73,679 | 5.94 ms | 8.26 ms |
| Close25 | 37cacc0c | a5c693b9 | 24,995 | 17,348 | 5.99 ms | 8.83 ms |
| Close30 | abd4b7ab | 9bde0410 | 29,995 | 20,373 | 6.82 ms | 9.19 ms |
| Close35 | f1988450 | 97721a49 | 34,995 | 23,442 | 6.04 ms | 9.43 ms |
| Close35B | fd6efd9f | 6c04ecf8 | 34,995 | 23,738 | 5.48 ms | 8.56 ms |

**Corrections and independent review** · The first 35k trial had an exaggerated arch above the crown, dashed cuff edges and slight thumbnail penetration. The 30B correction reduced the arch but retained the broken trim and a thumbnail edge contact under 0.028 mm. The 25B version lost the piping and showed angular fingers. At the same total as 35A, 35B shifted geometry from the hands to the cuffs, nail plates and hair, with 128 strands. The technical reviewer found no remaining thumbnail crossing at rest in 35B. Costs include 7,274 hair triangles compared with 38,566 on K. Inspect the wave above the forehead, cuff piping and nails in clerk-counter.png. Independent Unity review passed the interaction and technical checks at 15/C10 for all four trials. The closed lip line, gaze, half and full blink, bowed smile on return, turned-away dispatch and reset held. Visual parity at 08/C06, 14 and 15/C10 remains Rework for the hair, brows and simpler nail edges.

**Technical checks** · The four diagnostic exports passed 08/C06 technical, 09/C07, 12/C09 and 13. Reopened Blender sources preserve all 4,590 head and neck vertices to within 0.00012 mm and all 9,122 triangles in that region. Eyes, brows and other facial meshes have separate budgets. No sleeve self-crossings or exposed skin crossings in 46 source samples or the breathing check. Stress frames stay in Blender. FBX reimport preserves UV values per face corner, one to three influences and four contact landmarks within 0.739 mm. See Artifacts/Budget/{25B,30B,35A,35B} for head, reopened, sweep, breath and roundtrip-corners JSON. Unity confirmed 30 skinned parts with 34 bones, three UV channels and one material slot per part.

**Windows verification** · The five players each passed the smoke probe. The 41 new reference captures matched O byte for byte. Each trial passed all four LetterRoomTests in Play Mode. In Artifacts/Close35B/compare.csv the mean absolute RGB channel differences against O for the portrait mouth, uniform and counter hair were 0.57, 2.00 and 8.07 on a 0–255 scale, compared with 3.63, 4.69 and 9.42 for 15C. The clock control was identical. These regional measurements help locate changes. The independent visual review determines whether they matter.

**Performance** · One D3D11 batch run per player and resolution on a GTX 1660 and Ryzen 5 2400G at scale 1, 600 samples per run. The table reports syncMs from Artifacts/Close*-{720,1080}/frames.csv. The smaller meshes show no consistent speed gain in this one-clerk room. All 30 skinned renderers remain. No crowd, level switching, manual input, foreground frame pacing or pinned-editor test.

**Handoff** · Local comparison build Builds/The-Last-Letter-Clerk-35k-Trial/Neverwas.exe. Verified all 315 files against the private build excluding the Unity backup directory. The gallery script checked 576 paired image paths and dimensions across 16 views and tested the slider endpoints. Restored the private copy to d5f3febb and removed the temporary editor probe. Artifacts/CloseRestore.log records successful reimport. No changes to production assets during this study. Both git diff --check and python tools/nw.py check --model letter-realism passed.

### Full clerk budget evidence

The [art bible](../design/art-bible.md#picture-and-space), [game concept](../design/game-concept.md#7-art-and-audio-direction), [roadmap](../planning/roadmap.md#visual-review) and [clerk source notes](../../art/letter-clerk.md) now identify semi-realism as the project standard. Keep budgets separate from the art decision.

**Reference** · Artifacts/BudgetRef/import.csv confirms 113,844 triangles from Unity indices. An independent binary FBX audit found 38,566 triangles in hair alone, including 23,846 in 136 wisps. The body after masking contains 20,678 triangles. Reducing the groom alone cannot meet the proposed range. All 41 Windows player captures from the fresh reference build matched their Artifacts/O counterpart byte for byte.

**Source trials** · Preserve the bodies and outfits in art/blender/letter-realism. Local/Budget contains the private reduced copies and scripts. Prepare the covered skin mask and rest coordinates before reducing. Use per-part budgets and preserve extra geometry near lids, lips and contact points. Use curved strips for wisps and reconstruct surface normals from the source. The first 14,997-triangle trial 15A had loose cuff edges and sleeve self-intersections at frames 40–46. Rebuild sleeve and cuff loops and simplify brows and lashes separately. The 15B and 10B source checks in Artifacts/Budget show 14,997 and 9,997 triangles respectively. At all 46 sampled frames there were zero sleeve self-intersections or sleeve to skin crossings. Contacts remained within 0.74 mm of the four controls. The stress pose remains source-only. Neither trial defines a shipping budget.

**Corrective trial** · On independent review 15B lost mouth, shoulder and nail detail. The 10B reduction also broke the lip line. 15C reduced 136 wisps to 40 thinner strips, improved the fit of the shoulder seams and spent the savings on buttons, sleeves and nail plates. The total remained 14,997. Fingertip, breathing and sleeve checks still passed. The primary value of this variant is seeing what a different allocation can do within the same count. Each budget uses a single level of detail. No switching test or crowd performance claim.

**Import and comparison** · See Local/Budget/README.md and the versioned Blender sources. Artifacts/Budget/{15B,10B,15C}/roundtrip-corners.json rechecks all UVs after export. An earlier per-vertex readout combined face corners and misreported values in four unused detail channels. Per-corner mapping is exact on reimport. Each asset retains the 34 bones, one to three normalized influences within the four-bone setting and one 30 fps clip. The private editor probe in Local/BudgetUnity records actual index counts in import.csv for each build. All 30 skinned parts, material slots and three UV channels survived. Only the private project copy received trial FBXs. The office, rig, lights, shader, camera, texture resolution, choices and retry were held constant.

| Windows capture folder | FBX | Triangles | Unity vertices | 720p p95 | 1080p p95 |
| --- | --- | ---: | ---: | ---: | ---: |
| BudgetRef | d5f3febb | 113,844 | 73,679 | 6.57 ms | 8.22 ms |
| Budget15 | 50186306 | 14,997 | 13,409 | 5.29 ms | 8.29 ms |
| Budget10 | 6d06fc75 | 9,997 | 9,393 | 5.65 ms | 9.66 ms |
| Budget15C | 6e33f814 | 14,997 | 11,210 | 5.87 ms | 8.27 ms |

Each row represents one offscreen Direct3D 11 trial per resolution on GTX 1660, PC preset, scale 1, 120 warmups and 600 synchronized render and readback samples. No sample exceeded 16.67 ms. The 1080p medians for BudgetRef and Budget15C were 7.37 and 7.38 ms. Single runs do not show a consistent frame-time benefit. GPU-only cost, live input, the pinned editor and larger scenes remain unverified.

**Local inspection** · Open Artifacts/clerk-budget.html. The viewer pairs 14 native camera views of each trial with O. See the doorway, counter and both hand and face close-ups first. The 42 pairs, comparison links, dimensions and slider endpoints have been checked. The clock control region in every clerk-counter image matches O. Capture differences under compare.csv are descriptive only. A small average difference can still hide a visibly broken lip corner.

**Verdict** · All three private builds passed -vfSmoke and all four LetterRoomTests without skips. See Artifacts/Budget15-PlayMode.xml, Budget10-PlayMode.xml and Budget15C-PlayMode.xml. No other suites reran for these disposable assets. The independent review passed source 09/C07 and 12/C09 and confirmed the stage 13 counts. Stages 08/C06, 14 and 15/C10 require rework for close-view fidelity, separate from the earlier K/O checklist. Both eye closure and gaze reactions read, the hands clear the moving letter and retry restores the scene. The 10B portrait shows a lip gap and angular jaw. The strongest reduced trial, 15C, improves nails and buttons but loses hair volume, flattens sleeves and pinches the lip corner. These trials support testing lighter characters at distance. Keep the K reference for close interactions. No change to gameplay assets or shipped budgets. Restored the private project to d5f3febb and reimported with the temporary probe removed. See Artifacts/BudgetRestore.log. Repository and diff checks passed.

### Office materials

**Diagnosis and review** · Artifacts/L/hud-room.png and hud-close.png showed the flat lamp and drawer hardware, uniform wrapping and stretched wood next to the refined character. The independent M review passed the letter contrast against both destinations and the reset view. M retained a distracting band on the shade and noisy bindings. N softened the reflection and filtered the leather variation. N added the green tray lining, storage variation and a little more reflected light to the rear notices. M and N each passed the Windows smoke route. The Direct3D compiler flagged the early return in Envelope on both targets. Split the paper and wax calculations for the O check.

**Delivery** · Builds/The-Last-Letter-Semi-Realism/Neverwas.exe. All 315 packaged files match the O build by SHA-256, with editor backup files excluded. The K clerk and 07d office hashes are unchanged. OfficeSurfaces.png starts 2a970af2, OfficeSurfaces.hlsl starts 3c597691 and LetterLight.shader starts a4ae5767. O built without shader warnings. The player smoke passed. The independent reviewer checked all sides, both choices, HUD, pause and reset. Tray contrast improved with the liner and brighter plaque. The seal is clear on paper in all checked locations. Sill edges still show broken highlights and package shapes repeat. The viewer in Artifacts/office.html switches between ten cameras with either VF07 or L on the left. Checked all 20 pairs, target files, dimensions and slider endpoints. Matched the control files to VF07 by hash.

**Timing** · O-720 and O-1080 frames.csv. Same PC preset on GTX 1660. After 120 warmups, 600 samples per resolution gave synchronized render and readback p95 of 5.29 and 8.75 ms, with zero samples above 16.67 ms. Host loop p95 was 5.81 and 9.45 ms. For context, vf07-measured-1080 on the stylized branch measured 8.09 ms synchronized, E measured 7.64 and L measured 8.26. Different builds change several variables. Timing differences cannot be attributed to triangle count alone.

**Verification** · N and O each passed 44 Play Mode and two Edit Mode tests with zero skips. See Artifacts/O-PlayMode.xml and O-EditMode.xml. FullBodyFitsCounterAtMetreScale now also checks the linear mipmapped office atlas, finish assignments on the room and envelope, and which skinned parts use these surfaces. The final diff check and repository model check passed. Only the installed Unity version was tested. Input and timing remain automated and offscreen.

### Clerk materials

Artifacts/Clerk/K/rebuild verifies a separate FBX created with the saved script. Reimported geometry, contact and texture data match the staged export. The regenerated FBX has a different byte hash.

**K player** · Both automated suites passed in K, 44 Play Mode and two Edit Mode. The independent review passed the same counter, room, both hand views, A-pose through bend, both reactions and neutral retry. K resolves the dark collar band and diagonal stubble lines in J. Timing p95 for 600 offscreen samples per resolution on a GTX 1660 was 5.82 ms synchronized at 720p and 8.69 ms at 1080p. See Artifacts/K, K-720 and K-1080. The bright band across the hair still had sharp boundaries where the head turns. Recheck with a smoother strand tangent and softer edge on the brows.

**L player** · Use Builds/The-Last-Letter-Refined/Neverwas.exe locally. All 315 files matched the tested player by SHA-256 after excluding the editor backup folder. The earlier Builds/The-Last-Letter-Realism player remains unchanged. The redesigned strand highlight projects the direction along the smooth surface, reducing the banding evident in K. Brow shading now follows the acting controls. See Artifacts/L for the new player captures and smoke log. Artifacts/refined.html has eight comparison modes. All paired dimensions, selection targets, detail links and slider endpoints checked. The concept art is a separate reference and never enters the game.

**Verification** · L/player.log passed the Windows smoke check, including return, dispatch and retry. Artifacts/L-PlayMode.xml passed 44 tests including all four LetterRoomTests. Artifacts/L-EditMode.xml passed two tests. No skips. The K and L comparisons passed independent visual and timing review. Repository checks passed with git diff --check and python tools/nw.py check --model letter-realism.

**L timing** · Artifacts/L-720 and L-1080 frames.csv. Same GTX 1660, Direct3D 11 PC preset, 120 warmups and 600 measured samples each. P95 synchronized render and readback was 5.55 ms at 1280×720 and 8.26 ms at 1920×1080. Zero synchronized samples exceeded 16.67 ms. Host loop p95 was 6.14 and 8.87 ms. These are offscreen measurements. GPU timestamps were unavailable.

### Earlier D and E evidence

**Results** · C01 passed independent review of the baseline and target. A introduced cutouts at the temples and two visible neck spikes at the collar. The first review held detail until refit. Added a half-blink and reaction onset to the development camera capture and tighter eye and finger assertions to LetterRoomTests.

**Unity checks** · The private copy uses the verified VF01 package and project settings for the installed editor, with Assets synced from this checkout. MakePlayer.Build produced the development player. The FBX SHA-256 begins 806ed502, its GUID and legacy clip settings remain unchanged. See Artifacts/Clerk/D/export.json and roundtrip.json. All 315 packaged files matched the build by hash, excluding the build backup directory.

Artifacts/D and E contain the development player -vfSmoke captures. E/player.log checks both results, paused and repeated inputs, return to the counter and reset. C10 uses E/clerk-counter.png, acting-half, acting-blink, both acting notice and result pairs, clerk-portrait, both hand views, vf01-room and vf01-retry. Initial and retry pixels differ slightly under dynamic shading. Mean absolute channel change is 0.59 of 255 clean and 0.57 with HUD. The room state, mat and letter reset. The full E Play Mode run passed 44 tests including the four LetterRoomTests. The revised test constrains desk eye positions to 20 mm of the original and both contact points to 5 mm. Eye changes measured under 11.5 mm. Hands match the baseline at reported precision. Both soles Y=0, fingertips Y=0.9958 m, mat Y=0.9945 m.

**Timing** · E-720 and E-1080 frames.csv. Offscreen Direct3D 11 on GTX 1660, PC preset, 120 warmups then 600 measured samples each. P95 synchronized render and one-pixel readback 5.18 and 7.64 ms, zero samples over 16.67 ms. Host loop p95 5.81 and 8.23 ms. No GPU-only timing or claim about the foreground player.

**Earlier decisions** · Keep the compatible hand fit from the original bundle figure. Fit the full realistic male from the same CC0 human bundle in A-pose and join under the cuffs. Additional stage 08 applies to changed topology, 13 to runtime cost. Independent C02 accepted B. E passed the original C10 comparison.

### Model quality

Delivery: refinement

Additional stages: 04 05 06 07 08 09 11 12 13 15

**Asset and revision** · Realistic clerk K from D, preserving [06e](../../art/blender/letter-clerk/Clerk-06e.blend), [D](../../art/blender/letter-realism/Clerk-D.blend) and the E player.
**Visual target** · Compare the concept and VF07 counter at 1620×1080, 39 degrees, plus entry at 1280×720. Reject visible socket gaps, disconnected hair, collar breakthrough or changed letter route. Creator chooses whether to expand.
**Resume point** · [K](../../art/blender/letter-realism/Clerk-K.blend) reopened in Blender 5.3.1. Frame 1 is the fitted A-pose, 31 is the desk, 46 is the stress pose. Only 1–31 ship in the one-second clip.
**Final comparison** · Artifacts/refined.html pairs the E and L counter, room, hands, reactions, HUD and full figure. Concept compares the original reference with L. Artifacts/compare.html retains the stylized and E comparison. L adds texture to the skin, collar, bow, lapels, shirt, nails and individual waves. Fine hair edges, lip contact and finger joints remain simpler than in the concept. No creator approval assumed.

| ID | Production stage | Result | Target, observation and evidence |
| --- | --- | --- | --- |
| 01 | Reference gathering | Pass | Clerk provenance and VF07 matched controls above. Both figures are from the same CC0 bundle. |
| 02 | Concept development | Pass | Approved direction to try the realistic counter concept, preserving wardrobe and lighting direction. |
| 03 | Technical planning | Pass | Keep legacy one-second clip, head pivot, one skeleton and GUID. Recalibrate eye and mouth offsets and check hands. |
| 04 | Blockout | Pass | F 55881a13 pre-detail shoulder and hand refit after D. Artifacts/Clerk/F/desk.png and stress-bend.png. |
| 05 | Primary form refinement | Pass | J enlarged the open lids and lips, raised the crown and tapered the fingers. See Artifacts/Clerk/J/face.png, fingers.png and matched.png. |
| 06 | Secondary forms | Pass | J corrected the H bow intrusion and jagged armholes, added lapels and placket. K closed the throat. See tailoring.png and mid-bend.png. |
| 07 | Tertiary forms and high-poly detailing | Pass | J groom.png and fingers-other.png resolve irregular strands, tapered brows, lashes and individual nail plates. |
| 08 | Retopology and game mesh | Pass | K edges.png, edges-cloth.png and reopened.json. 30 skinned meshes, 34 bones and no flagged degenerate faces. |
| 09 | UV unwrapping | Pass | K rest-uv0.png, desk-uv0.png, flow-uv2.png and nails-uv2.png. Meter-based projection and intentional repeats, no lightmaps. |
| 10 | Texture baking | N/A | No baking. Use surface textures and real-time lighting. |
| 11 | Texturing and material development | Pass | L desk, portrait-detail and tailoring-detail against J and K. Rest-space cloth and skin, tapered brow edges, directional hair sheen and separate nail plates. |
| 12 | Rigging, skinning and deformation | Pass | K intersections.json has all 46 samples clear of sleeve self-overlap and exposed body intersections. Maximum breathing drift 0.00024 mm. |
| 13 | Optimization | Pass | 113,844 triangles at K versus 63,566 at D. Covered skin omitted at export. Both L timing samples meet the 16.67 ms comparison budget at p95. |
| 14 | Rendering, comparison and refinement | Pass | K Blender Workbench 5.3.1 reopen and breakdown, same hash f77d0d6f. Compare matched.png with D and E. |
| 15 | Unity integration and validation | Pass | L-PlayMode.xml and L/player.log. The same one-metre reference, room, desk contact and animation pass. Both choices and retry checked. No LOD transitions exist. |

| ID | Quality checkpoint | Result | Reviewer, finding and evidence or reason |
| --- | --- | --- | --- |
| C01 | Design | Pass | Independent baseline review identified eyelid coverage as critical at both distances. |
| C02 | Blockout | Pass | Independent review cleared clothed F after checking collar, both arms and 46 sleeve samples. |
| C03 | Primary forms | Pass | Independent J front, quarter and profile check accepted the revised wave, face and finger shapes. |
| C04 | Secondary forms | Pass | Independent J review cleared H armhole and bow defects. The K collar refit passed. |
| C05 | High detail | Pass | Independent H near thumb rejection followed by J acceptance of both nail plates and the groom. K thumb webs passed. |
| C06 | Game mesh | Pass | K reopened.json, edges and edges-cloth checked independently. FBX roundtrip.json preserves 113,844 triangles, 34 bones and 30 meshes. |
| C07 | UV and bake | Pass | Independent checker review accepted metric channels across rest and desk. uv-fbx.json reports unchanged coordinates. |
| C08 | Material | Pass | Independent L color and grayscale review cleared separation, brow detail, collar closure and highlight continuity through the dip. |
| C09 | Deformation | Pass | Independent reviewer accepted K after 46 samples and three breathing samples. contacts-fbx.json confirms four points within 0.74 mm. |
| C10 | Final | Pass | Independent L review passed the desk, portrait, tailoring, both reactions, full blink and neutral retry. Lead verified L-EditMode.xml 2 passed and L-PlayMode.xml 44 passed with zero skips. |

**Correction and decision** · A failed collar and scalp fit, B passed refit. C failed at frames 43–45 of exaggerated flexion, D passed the full sweep. D's first Unity review found an excessive grin and a stale portrait after the return. E reduces the mouth lift, softens the brows and waits one frame to refresh skinning before the inspection portrait. The subsequent K refit resolved the thumb and collar defects. L corrected the abrupt break in the forelock highlight that remained in K. Keep K source, L player and E control separate.

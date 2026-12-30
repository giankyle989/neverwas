# Task visual-foundation

## Current state

**Status** · VF07 post office, lighting, animated reactions, letter and contextual HUD built and verified. VF06 clerk and workflow approved in Unity.
**Owner** · Lead 01a2c595-83c0-7563-811b-54aa411cce37 in C:\GameDev\neverwas-visual-foundation on task/visual-foundation.
**Revision** · Base 223ae245a665f40c3edb7574c6723fd1ddd35404. VF07 uses PostOffice-07d and the approved VF06 clerk. The project stays pinned to Unity 6000.3.30f1. Private verification uses 6000.7.1f1 on Local/VF01.
**Next** · Use Builds/The-Last-Letter-VF07/Neverwas.exe for visual review. Preserve 07d and the matched HUD and clean views for comparison.
**Limits** · The camera now captures the actual HUD. Virtual controls passed. Physical input was not verified. The installed editor differs from the pinned version. Main and both tutorial folders were untouched.

## Specification

**Goal** · Make one new visual prototype the active playable and planning target. Fold the visual slice into this prototype. Retire London and Titanic from defaults and preserve prior work in Git history at 223ae24.

**Starting point and scope** · [Roadmap](../planning/roadmap.md), [art bible](../design/art-bible.md), [architecture](../engineering/architecture.md). London is the default build. Titanic has its own builder. The project targets 6000.3.30f1 and this PC has 6000.7.1f1. Keep the historical checks accessible. Do not alter existing outcomes.

**Expected behavior** · The Last Letter, a fictional period postal room. One clerk, a brass lamp, a letter and tall sash windows. A player can look and move, see the clerk waiting and choose whether to dispatch a letter or give it back. Make each choice visible and retryable. Use a clothed character based on Blender's Human Base Meshes if verified. This is an early fit study.

**Acceptance** · A clean entry reaches only this room. Verify first choice, alternative, ignored repeated action, reset (T01/T02 where applicable) and restored controls. Compare whole room and face, warm lamp against cool window, readable action and separate outcomes. No menu or default status directs a new player to retired content. Explicit archive inspection remains possible. Verify asset source and paired metadata. Visual approval stays with creator.

## Plan

**VF07 completion scope** · Creator authorized completion through materials, lighting, animated expressions and interactions, HUD and performance checks without waiting between steps. Integrate within this room. Test readable reactions, timing, pause and immediate reset. Check the actual Windows player at 720p and 1080p and disclose hardware limits. Leave target hardware and final creator assessment open. Use the existing Unity specialist for performance of the character, one additional specialist for seven total on this pass. The lead remains sole editor and import owner.

**VF07 plan** · Continue in the verified visual-foundation checkout and base above. One lead handles Unity integration, lighting, HUD, player runs, documentation and checks. Six initial specialists in two waves plus the Unity specialist above. Thirteen skills cover planning, references, concept, technical constraints, 3D modeling, Blender operation, scene safety, blockout, export, model review, Unity, evidence and visual comparison. Seven tools are Git, PowerShell, nw.py, Blender, Unity, Windows player and FFmpeg. The bridge is unavailable. Use private factory background Blender processes only. Leave the creator’s open dirty clerk session untouched.

Wave 5 | Input VF06 approved clerk and current LetterRoom

reference_researcher | model-references | Check local provenance, fictional setting and working postal details. Read only.
art_director | model-concept | Check the first-person sight lines, silhouette and style against VF06. Read only.
technical_artist | model-technical | Check scale, contact tolerances, player clearance and export risks. Read only.

Wave 6 | Input reconciled VF07 design and technical targets

blender_specialist | 3d-model, neverwas-blender, model-scene, model-blockout, model-export | Sole operator for the room sources in art/blender/letter-office, Local/VF07 and the PostOffice model under NeverwasPrototype/Assets/Neverwas/Art/Resources. Stop for ownership conflict or mismatched session. Save and review blockout before detail.
asset_reviewer | neverwas-asset-review, model-compare | Independently check saved models, scale, silhouette, material separation and final game views. Read only.
unity_integrator | neverwas-unity | Own only LetterPerformance.cs and its metadata for procedural gesture and facial motion of the approved clerk. No editor or source mesh changes. Preserve neutral pose and contacts on reset.
verification_engineer | neverwas-evidence | Check HUD, outcomes, retry and test coverage independently. Read only.


**VF06 creator review** · The lead records the creator’s Unity review here and in the project record. Documentation only, with one lead, no specialists, the existing planning skill and three tools (Git, PowerShell and nw.py). Self-check both records against the creator’s decision and preserve the existing model and test evidence.

One lead and three specialists share the above checkout. Seven skills cover planning, Unity, Blender operation, model-scene, model-export, evidence and computer-use. Eight tools cover Git, nw.py, PowerShell, Blender, Unity, Windows player, web source lookup and Computer Use. Lead owns planning, docs, harness defaults, room art and integration checks. The Unity integrator owns Unity wiring and build. Only lead launches Unity and player, sequentially after integration. No child dispatch. Stop for ambiguous ownership or unexpected project writes.

Wave 1 | Input 223ae24 plus this record

unity_integrator | neverwas-unity | Own new LetterRoom.cs, scene, paired metadata, EditorBuildSettings and builder entry points. Check current setup first. Wire movement, choice, visible response and retry. Initial build excluded both scenes. Lead owns subsequent deletion and integration after specialist release. Stop before editor launch.
blender_specialist | neverwas-blender, model-scene, model-export | Inspect the official asset in a private session and export a named pre-existing head for early fit only. Verify provenance, dimensions and facing. No new Blender model or edits to a master. Stop on unknown license or active editor conflicts.
verification_engineer | neverwas-evidence | Read-only counterexamples on first action, repeat and reset, leakage of archived targets, build and project evidence. Review integrated diff again before completion.

Lead creates the procedural Unity room and character presentation in LetterArt.cs and its metadata. All work is local. Recheck after changes with nw.py check, scoped tests, diff including untracked files, integrated Unity and Windows probes where available. Keep the pinned project and existing tests as controls. Independent review follows integration.

Wave 2 | Input VF04 player and Human Base Meshes 1.0.0, same task and checkout

blender_specialist | neverwas-blender, model-scene, model-export | Sole operator for existing full human mesh inspection and clothed pose export in art/blender/letter-clerk and Local/VF05. Preserve reference and prior evidence. Stop for missing rights or incompatible body.
asset_reviewer | neverwas-asset-review, model-review-visual, model-review-technical | Challenge full-body fit and review the clothed Blender and Unity evidence independently against the reference. No edits.
unity_integrator | neverwas-unity | Prepare an isolated virtual keyboard and mouse Play Mode regression in LetterRoomTests.cs. No editor launch. Lead owns Unity integration, art, camera capture, asset metadata, builds and task record after release.

The added full-body request reuses the same assignment and worktree. Four distinct specialists across both waves, three at once. Added 3d-model, neverwas-asset-review, model-review-visual and model-review-technical to the original skill list. No shared MCP session. Use Blender background mode for the isolated bundle. No production rig, nudity or new high-detail model. Compare a clothed blockout from the doorway, counter and full-length at review. Hold the room, lights, clerk location and outcomes fixed.

Wave 3 | Input VF05 approved scope, same checkout and creator's A-pose direction

reference_researcher | model-references | Check same CC0 body provenance, editable layer boundaries and original constraints on the fictional clerk. Read-only.
art_director | model-concept | Check VF05 silhouettes and feasible neutral A-pose appearance. Specify a garment and contact failure. Read-only.
technical_artist | model-technical | Set the A-pose, armature, weight, coverage and extreme bend probes. Read-only.

Wave 4 | Input confirmed VF06 neutral design and technical checks

blender_specialist | neverwas-blender, model-scene, model-blockout, model-rig, model-export | Sole Blender operator. Own the 06 Blender sources in art/blender/letter-clerk, Local/VF06 and export of the new named model to Unity. Preserve full source anatomy. Save clothed neutral before posing. Stop for unverified sources, broken weights or operator conflict.
asset_reviewer | neverwas-asset-review, model-review-visual, model-review-technical | Review clothed neutral, then deformation evidence and Unity results independently and read-only. Check contact at elbows, collar, hands and floor.
unity_integrator | neverwas-unity | Own the additional Play Mode tests in LetterRoomTests.cs once the model contract is agreed. Lead alone launches Unity and player.

**VF06 ownership** · The same lead handles the standard in the modeling guide, asset notes, Unity import metadata, code and integration. Three additional advisers join the existing four specialists. Four additional skills cover model references, concept, technical and rigging. Same tools, with private Blender batch processes in lieu of unavailable live bridge. One operator at a time. Never render unclothed anatomy. No changes to main, tutorial folders or the historical record of the 05c fit.

## Creator clarification and second integration

Delete London and Titanic source on this branch. Keep both tutorial folders in primary untouched. Maintain one original postal room with one clerk, lighting and a retryable choice. The lead owns all edits after specialist release, including the builder, the retired source, dependent tests, handoff and validation. Remove both scenes, their code, prototype assets, paired metadata, chapter Blender files and the Titanic evacuation mode. Keep independent Passage rendering benchmarks and project tooling. References to deleted files in historical records point to base Git objects. Preserve recorded test failures. Verify the exact source list before deletion. Check a clean asset set, build VF04, exercise both orders, compare reset and rerun independent review. Stop for unknown files, a mismatched branch or stale sources.

## Evidence and handoff

**Result** · The Last Letter is the only default scene in the builder and EditorBuildSettings. Use [controls](../../README.md#play-the-prototype). The initial plan to retain both chapters in the branch was superseded by creator confirmation. The initial deletion manifest has 151 paths in `Artifacts/retired-paths.txt`. VF05 reuses the two Art folder metadata files with their original GUIDs, leaving 149 deletions. No tutorial project was copied or deleted. Historical documentation remains. The existing Passage performance study is independent of the removed Titanic evacuation mode.

**VF05 handoff** · [Clerk-05c](../../art/letter-clerk.md) replaces the head-only study. The full-body asset has its own eyes, hands and legs. The body stays in a posed stance while the head turns with the selected action. A new Windows build is stored separately from the open VF04 player. VF05 passed the Windows smoke test, 2/2 Edit Mode and 10/10 selected Play Mode tests, including the character bounds against a one-metre cube and virtual keyboard and mouse input. Reports are `Artifacts/vf05-EditMode.xml`, `Artifacts/vf05-PlayMode.xml` and `Artifacts/vf05/player.log`. The unfocused test editor used the same ReadControls handler as Update. Physical keyboard, mouse and overlay review remain open because the desktop tool denied access to the game window. The first and retry frames differ by zero pixels.

**Superseded VF04 head study** · [Replacement and license](../../art/letter-clerk.md). The specialist used a private background Blender 5.3.1 session without MCP for a geometry-only export of the existing CC0 head. The data file is in Resources for direct runtime loading, with 4,118 vertices and 8,232 triangles. No full character rig, production animation or custom Blender model was commissioned. The clerk's clothing, hair, eye details, desk and environment are authored in Unity. This is an early visual fit, with production review still open.

**Checks** · Unity 6000.7.1f1 on an isolated test copy under `Local/VF01`. The project remains pinned at 6000.3.30f1. Matched all Assets paths and SHA-256 hashes before the final import. The newer editor upgraded packages and reserialized nine Passage materials only in the disposable copy. The initial repeated-choice case failed before the one-shot rule. VF04 passed 2/2 Edit Mode cases and 8/8 selected Play Mode cases, including focus loss, retry, both destinations and the Passage interaction and crowd controls. Reports are `Artifacts/vf04-EditMode.xml` and `Artifacts/vf04-PlayMode.xml`. The complete harness passed 244 tests in `Artifacts/harness-vf04.log`. The earlier inactive-record failure was fixed and a transient Windows temporary-file error did not recur. The project checks, metadata and whitespace passed.

**Visual evidence** · The first hidden window yielded black frames and a Direct3D 12 capture timed out. VF02 added direct room-camera readback and blank-frame rejection. VF03 moved the shelves away from the face, refined the collar, added surface shadows and corrected a URP include in the shared Passage shader. VF04 rebuilt after the deletions without shader errors. Run `-vfSmoke -force-d3d11` from a new writable working directory. The original probe name VF01 remains in the logs and filenames. Windows exited 0. The five 1280 × 720 captures in `Artifacts/vf04/` match VF03 pixel for pixel. Retry exactly matches entry, while the dispatch and return show different positions and head turns. The interactive player started and initialized input. Computer Use could not control this application, so physical controls and the overlaid interface remain unverified. The interactive log reported a D3D12 debug queue query warning.

**Independent review** · The reviewer caught old routing, the original London test dependency and outdated instructions. The London retry passed before deletion. Rechecks on VF04 found no blocking findings, no references to 75 removed Unity GUIDs and no chapter symbols remaining in Assets. The Unity and Blender writers are released. No merge, push or distribution. The next decision is whether the clerk and room establish the desired visual direction.

### Model quality

Delivery: blockout

Additional stages: 15

**Asset and revision** · VF05 clothed postal clerk from Blender Human Base Meshes, compared with VF04. Facing −Z, standing on the floor at (0.32, 0, 0.855) m. Keep eyes around 1.61 m high, within 5 cm, and the wrists at the desk. Aim for fingers touching or clearing the mat at 0.995 m, no visible gap at the collar or shoulder, and floor contact within 1 cm.

**Visual target** · Preserve adult proportions and the deep navy waistcoat, ivory shirt and red tie. Keep the seal and both hands clear at 1280 × 720 from the entry, 51° vertical field. Preserve the clerk's change of gaze on each outcome. Creator decides visual acceptance after review.

**Resume point** · [Clerk-05c](../../art/blender/letter-clerk/Clerk-05c.blend) and the VF05 export (retained privately at `Local/VF05/retired-project/ClerkBody.obj`). No production rig. The matched bundle body replaces VF04’s head and primitive limbs. A private factory Blender session reopened the source for inspection and export. This workflow used Blender background mode because the MCP bridge was unavailable.

**Comparison views** · Unity 6000.7.1f1, Direct3D 11, GTX 1660. `Artifacts/vf05/` holds seven 1280 × 720 camera frames with the original `vf01-` prefix including left and right hand views. `clerk-0/45/90/180.png` are the four isolated 51° studies at 2.35 m. `clerk-portrait.png` uses a 21° lens and `clerk-counter.png` uses 39°. Both are Unity camera captures with the room shader. The static body holds the desk pose. The head and eyes turn about a single collar pivot. Source comparison files are in `Artifacts/vf05-source/`. The package is `Builds/The-Last-Letter-VF05/Neverwas.exe`. The old VF04 executable in The-Last-Letter remains separate.

**Final comparison** · The 05b upper arms pinched at the elbow. The 05c sleeve correction preserved eleven other groups and the room lighting. Creator visual acceptance remains open.

| ID | Production stage | Result | Target, observation and evidence |
| --- | --- | --- | --- |
| 01 | Reference gathering | Pass | CC0 Body Male - Stylized by Julien Kaspar, identity and hashes in art/letter-clerk.md. |
| 02 | Concept development | Pass | Fictional clerk in navy and ivory, with a clear view of the seal and both hands. See dimensioned target above. |
| 03 | Technical planning | Pass | OBJ grouped by garment and anatomy, metres and shared floor origin. Head pivot at 1.463 m. Mat at 0.995 m. |
| 04 | Blockout | Pass | Clerk-05c.blend. Corrected fingertips in 05b and rebuilt sleeves at 05c. 16,043 vertices and 31,420 triangles across 12 OBJ groups. |
| 05 | Primary form refinement | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| 06 | Secondary forms | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| 07 | Tertiary forms and high-poly detailing | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| 08 | Retopology and game mesh | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| 09 | UV unwrapping | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| 10 | Texture baking | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| 11 | Texturing and material development | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| 12 | Rigging, skinning and deformation | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| 13 | Optimization | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| 14 | Rendering, comparison and refinement | Pass | Reopened 05c, compared front, reverse, shoulder, side, entry, counter and hand views with 05b. Only sleeve geometry changed. |
| 15 | Unity integration and validation | Pass | VF05 10/10 selected Play Mode tests. Soles at 0 m, hands at 0.9958 m, sleeves at 1.0019 m and eye centres at 1.607 and 1.610 m. The imported 05c OBJ hash matches the source export. |

| ID | Quality checkpoint | Result | Reviewer, finding and evidence or reason |
| --- | --- | --- | --- |
| C01 | Design | Pass | Independent asset reviewer verified attribution, composition and dimensioned plan. |
| C02 | Blockout | Pass | Independent asset reviewer rejected flat digits at 05a and pinched elbows at 05b. 05c restored sleeve volume and kept the hands and stance. |
| C03 | Primary forms | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| C04 | Secondary forms | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| C05 | High detail | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| C06 | Game mesh | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| C07 | UV and bake | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| C08 | Material | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| C09 | Deformation | N/A | Imported blockout with a fixed pose and simple Unity materials. No production modeling, baking, skinning or optimization delivery. |
| C10 | Final | Pass | Independent asset reviewer checked the reopened 05c figure and VF05 Unity views. Sleeve volume, collar continuity, clear seal, head turns, tray and pixel-identical reset pass for the static early fit. |

**Correction and decision** · 05a and 05b remain as earlier source revisions. Use 05c for the imported blockout. Creator approval, production rigging, motion quality and performance budgeting remain open.

## VF06 · Layered full-body desk rig

**Goal** · Make the agreed character workflow the default. Build the clerk on the complete Blender Human Base Meshes body in an A-pose. Keep body, face and skin, hair, undershirt, waistcoat, trousers, accessories, trim and footwear editable. Fit separate layers before binding and posing. Reserve an outer garment for a costume that calls for one. Share a skeleton and compatible weights across the clothed figure. Save reusable neutral source, test bends and import actual skinned geometry. Preserve the VF05 letter destinations, retry, head turns and room framing.

**Ownership and checks** · Use waves 3 and 4 above. Independent review at C02 and after integration. Compare dressed rest, intermediate, desk, stress pose, reset and both camera angles. Require no missing weights, no visible gaps or exposed covered skin, floor and hands within 10 mm of targets. Report clipping or contact failure in any tested pose. Use the 05c room as control. No claim of a full animation set, physical cloth simulation or motion capture.

### Model quality

Delivery: blockout

Additional stages: 08 11 12 13 15

**Asset and revision** · Clerk VF06. Base object GEO-body_male_stylized in the CC0 Human Base Meshes bundle. Rigged prototype delivery.

**Visual target** · Preserve the VF05 navy and ivory uniform and readable hand gesture. Check arms free of torso in neutral, then both hands around the letter on the counter. Unity vertical field 51°, camera at 1.56 m, mat 0.995 m, nominal standing height 1.78 m. The creator approves visual direction.

**C01 decision** · The reference reviewer verified the local bundle, credit, license and both hashes. The art director compared VF05 portrait, counter, front and room. Keep the side part, five buttons and red bow, lower the collar edge and taper the tabs to clear the chin. The technical artist found up to 33 mm of hidden VF05 waistcoat overlap with the slab. Shorten its rear edge and trim by 45 mm, retain the front and mat, then measure posed mesh contacts. Use four normalized influences at most. Compare the 31,420 triangle control. Lead owns Local/VF06/accessories.py for editable face, grooming and uniform accents. The sole operator incorporates those groups and owns all other Local/VF06 files.

**Resume point** · Use [06e](../../art/blender/letter-clerk/Clerk-06e.blend) for the corrected rig. The reusable neutral is [06c](../../art/blender/letter-clerk/Clerk-06c.blend). The [06d desk export](../../NeverwasPrototype/Assets/Neverwas/Art/Resources/ClerkRig.fbx) comes from frames 1–31 only. Follow the [source guide](../../art/letter-clerk.md).

**Unity comparison** · The first import faced away from the desk and failed the hand test in `Artifacts/vf06-import.xml`. Turned the parent 180° in LetterArt. `Artifacts/vf06-fit.xml` passed 5/5 with a temporary preview test only in the isolated copy. Baked world vertices show both soles at 0 m and fingers at 0.9958 m above floor, 1.3 mm above the 0.9945 m mat. The nominal Blender target rounds the mat to 0.995 m. The returned letter clears both hands. The shortened rear edge clears the vest by 12 mm at the slab and 22.1 mm at the trim. The player-facing counter and letter destinations are unchanged.

**Checks** · Unity reports `Artifacts/vf06-EditMode.xml` (2/2) and `Artifacts/vf06-PlayMode.xml` (11/11) include both choices, repeat, pause, virtual controls, retry, the shared rig, cuff overlap through intermediate poses, reset and the unchanged Passage control. The project harness passed 244/244 in `Artifacts/harness-vf06.log`. The first Windows smoke passed the interactions but missed the isolated views because Update advanced only the outer iterator. The corrected probe now advances each pose explicitly. The only change after the suite was inside the development capture path.

| ID | Production stage | Result | Target, observation and evidence |
| --- | --- | --- | --- |
| 01 | Reference gathering | Pass | Human Base Meshes v1.0.0, Julien Kaspar, CC0. Local archive and extracted file matched art/letter-clerk.md. |
| 02 | Concept development | Pass | Indoor postal uniform and side part, 1.77 m silhouette, raised sleeves and both hands framing the returned letter. Preserve 05c player view. |
| 03 | Technical planning | Pass | Use a reversible mask over the complete body, a common rig, normalized weights, metre scale and an isolated bend test. See the C01 decision. |
| 04 | Blockout | Pass | Clerk-06c.blend preserves 12,502 body vertices with separately editable layers. Reopened neutral views in Local/VF06/06c. |
| 05 | Primary form refinement | N/A | Existing stylized body and fitted prototype garments. No production sculpt or detailed tailoring pass. |
| 06 | Secondary forms | N/A | Existing stylized body and fitted prototype garments. No production sculpt or detailed tailoring pass. |
| 07 | Tertiary forms and high-poly detailing | N/A | Existing stylized body and fitted prototype garments. No production sculpt or detailed tailoring pass. |
| 08 | Retopology and game mesh | Pass | 24 deforming mesh objects fitted in rest. Export applies mask to a copy. Verified 06d neutral, wrist and elbow wire views, report.json and desk-roundtrip.json. |
| 09 | UV unwrapping | N/A | Solid-color shader with procedural lighting. No texture atlas or baked maps. |
| 10 | Texture baking | N/A | Solid-color shader with procedural lighting. No texture atlas or baked maps. |
| 11 | Texturing and material development | Pass | Ivory shirt against navy vest, brass, mahogany hair, oxblood bow. One slot per mesh, assigned by name. Neutral views and vf06-fit entry and counter color and grayscale. |
| 12 | Rigging, skinning and deformation | Pass | 06e sleeve sweep clear from frames 1 to 46. Local/VF06/06e/report.json confirms 34 bones, 24 meshes, normalized influences and zero reset drift. |
| 13 | Optimization | Pass | Masked export retains 5,645 Body vertices. 39,684 triangles across 24 skinned meshes vs 31,420 in the static OBJ excluding Unity grooming and accessories. Single local character only. No LOD or crowd-performance claim. |
| 14 | Rendering, comparison and refinement | Pass | Reopened Blender views, wire and contact reports in Local/VF06/06e. Artifacts/vf06-final contains 19 Unity renders including clerk-apose, three intermediate bends, clerk-portrait, clerk-counter and the playable choices. |
| 15 | Unity integration and validation | Pass | ClerkRig.fbx with ClerkSkeleton, 34 bones, 1–2 normalized influences. Unity 6000.7.1f1 isolated copy. Five of five Play Mode preview checks, then two Edit Mode and eleven selected Play Mode checks passed. See reports below. |

| ID | Quality checkpoint | Result | Reviewer, finding and evidence or reason |
| --- | --- | --- | --- |
| C01 | Design | Pass | Reference, art and technical specialists reconciled against VF05. The desk rear clearance was a measurable failure. See decision above. |
| C02 | Blockout | Pass | Independent asset reviewer compared 06a, 06b and 06c. Continuous mouth, closer shoulder fit, no visible gaps. Planar collar tabs resolve the triangular shadow in face and counter views. |
| C03 | Primary forms | N/A | Existing stylized body and fitted prototype garments. No production sculpt or detailed tailoring pass. |
| C04 | Secondary forms | N/A | Existing stylized body and fitted prototype garments. No production sculpt or detailed tailoring pass. |
| C05 | High detail | N/A | Existing stylized body and fitted prototype garments. No production sculpt or detailed tailoring pass. |
| C06 | Game mesh | Pass | Independent reviewer rejected the shaded wire.png as evidence. Replacement wire-neutral.png, wire-desk.png, wire-desk-elbow.png and wire-desk-wrist.png in Local/VF06/06d show continuous loops. |
| C07 | UV and bake | N/A | Solid-color shader with procedural lighting. No texture atlas or baked maps. |
| C08 | Material | Pass | Independent comparison of Blender views with Artifacts/vf06-fit room and counter color and grayscale. Cuffs, shirt, face, hands and seal stay legible in the two views. |
| C09 | Deformation | Pass | Independent asset reviewer confirmed the corrected 105 degree stress bend, 181 clean samples and unchanged desk range. See correction below. |
| C10 | Final | Pass | Independent reviewer verified 06e and Windows player. The four full-body angles match the Play Mode preview. The room differs by one level at a single pixel. No visible regression in seal, fingers, collar or gaze. Rigged blockout only. |

**Correction and decision** · The extreme 105.14° bend on frame 46 of 06d had 40 overlapping inner sleeve face pairs, outside the exported clip. 06e changed the helper positions to a circular arc at that frame. The first correction introduced floating-point differences in helper scales. Restoring the scales preserved all 238 control channels through frame 31. The two clip-comparison.json reports in `Local/VF06/06d` and `Local/VF06/06e` match at 121 quarter-frame samples through 31 for all bones and evaluated meshes. The corrected stress sweep through frame 46 has zero sleeve self-intersections in 181 samples. The matching FBX stays unchanged. Intentional cuff and shoulder joins overlap inside the garments.

**Windows** · The corrected development player exited 0 and saved 19 images under `Artifacts/vf06-final`. The entry and retry PNG files have identical hashes beginning d0ba2dd8bc98. The standalone capture uses Direct3D 11. The test copy runs Unity 6000.7.1f1 with locally upgraded packages, five pipeline settings assets and nine Passage materials reserialized. Keep the project pin unchanged. The probe omits the IMGUI overlay. Virtual mouse and keyboard checks passed, physical input remains unverified. The inspector samples the A-pose and bends in isolation because the wrists pass below desk height mid-transition. Gameplay always starts at the desk endpoint.

**Handoff** · Independent code review found no blocking issue in entry, reactions, retry or the capture correction. The delivered scope is a rigged visual blockout. This verifies the desk interaction and tested bends only. The creator reviewed the Unity prototype and chose to keep the clerk and workflow. Preserve the complete anatomy in Blender and omit hidden skin on the export copy for fixed outfits. Production shading, general-purpose animation and wider hardware checks remain open. No merge, publication or push.


## VF07 · Post office and choice HUD

**Goal** · Replace the procedural room with an original Blender postal interior. Retain the approved clerk, moving letter, input, viewpoint, warm lamp and cool daylight. Clarify the existing basic HUD with quiet typography, distinct numbered actions, outcomes and a pause guide. Show actual Unity views with and without the interface.

**Acceptance** · Confirm the room encloses the playable range, the clerk and seal stand out, the real counter fits and no mail obscures either destination. Reject exposed gaps, reversed models, clipping, illegible prompts or stale UI after a retry. Preserve VF06 clerk FBX, desk contacts, first choice, both results, keyboard controls and Passage test as controls. Review C02 before adding detail. Validate the full model, HUD, Windows captures and tests before handoff. No new game rules or campaign work.

### Model quality

Delivery: unity

Additional stages: 07

**Asset and revision** · PostOffice VF07, static environment fitted to The Last Letter.

**Visual target** · Matched camera 1.56 m high, 51° vertical at 1280 × 720. Walnut joinery, blue-green paint, warm brass against frosted daylight. Quiet backdrop behind the clerk and foreground separation for seal, tray and hands.

**C01 decision** · Local reference, concept and technical reviews agree on a fictional postal office. Leave a quiet gap around the clerk by moving the recessed bays right. Use tied bundles, a low front on the outgoing tray and one wax seal. Keep the original camera and fixed lamp position. The slab, trim and mat renderer bounds retain the existing 0.1 mm test tolerances. Preserve the walk rectangle at eye level and use direct static meshes, room-space materials and no camera colliders. Reject a prompt over the seal or a shelf running into the face.

**Resume point** · Use the [07d room](../../art/blender/letter-office/PostOffice-07d.blend) and [source guide](../../art/letter-office.md) with the original [06e clerk](../../art/letter-clerk.md). The Unity specialist supplied the facial shader include with the performance script. The clerk FBX is unchanged. The tutorial folders, open unsaved Blender clerk session and main remain untouched. Preview files and XML are in Artifacts/vf07-*.

**Visual decisions** · The HUD uses a short gold rule, ivory serif speech, numbered actions at lower left and an Esc hint. Controls move into the pause view. Both choices and movement stay available from the start. The outcome text now waits until the letter arrives. The clerk’s idle breath, blink and gaze use presentation time. The reaction follows the seal. The window projects soft light onto the wall and the brass lamp warms the desk. Room-space shading replaces the old screen-wide shelf shadow. A check on the opposite wall exposed stray lamp haze, corrected by rejecting light behind the camera.

**Capture corrections** · The first closed eyes lacked a visible lash line. A tapered line now follows the closing lid. The first return path passed close to a fingertip. Align the envelope laterally before advancing into the hands. The Play Mode check samples 28 increments around the crossing. The stacked-camera experiments in vf07-stack and vf07-request passed the controls but omitted the UI from camera readback. Keep a single gameplay camera with the canvas on it and verify that the HUD frame differs from the clean frame.

**Interaction correction** · Two targeted Play Mode tests failed against the VF06 instant letter placement in Artifacts/vf07-red.xml. Animate the envelope to its existing endpoints in presentation time and hold movement and expression while paused. The first animated preview exposed a path-based HUD assertion that found an inactive child. Check activeInHierarchy explicitly and confirm the actual rendered controls. No simulation state changes.

**Final comparison** · The approved clerk remains at the original counter. The camera sees a clear face and seal in the entry view and both hands in the side views. The 07d cabinet moves the brightest mail off the clerk’s silhouette. Final player views are in `Artifacts/vf07-final/`. The 15-second silent walkthrough in `Artifacts/vf07-final-tour/The-Last-Letter.mp4` contains 360 frames recorded from the Unity camera, encoded locally with FFmpeg and decoded for verification. It shows the dispatch, retry, return and reset. Capture advances in fixed 1/24 s increments. Use the separate performance probe for timing.

**Tests** · `Artifacts/vf07-final-EditMode.xml` passed 2/2 and `Artifacts/vf07-final-PlayMode.xml` passed 11/11. The independent Passage control passed alongside the letter logic, scripted virtual keyboard and mouse, focus loss, intermediate pause, return clearance, retry, shared rig and mesh checks. Both soles are on the floor. Fingertips clear the mat by 1.3 mm. The waistcoat clears slab and trim by 12 and 22.1 mm. `Artifacts/vf07-final/player.log` confirms visible HUD, pause, both decisions and reset. Earlier capture failures remain separate. The last rebuild changes only the development benchmark.


| ID | Production stage | Result | Target, observation and evidence |
| --- | --- | --- | --- |
| 01 | Reference gathering | Pass | Local VF06 clerk and postal room retained as scale and color references. Fictional fittings, no city, authority or year claimed. |
| 02 | Concept development | Pass | Arched window, shaded green lamp, clock and sorting case frame a quiet blue-green patch behind the clerk. One wax seal, two clear destinations. |
| 03 | Technical planning | Pass | Static meshes in metres, finish-coded batch names and uncompressed normals. Preserve exact slab, trim, mat and tray bounds and camera walk range. |
| 04 | Blockout | Pass | [07a](../../art/blender/letter-office/PostOffice-07a.blend) with 38 groups and 4,252 triangles. Blender closure check and Artifacts/vf07-block.xml 5/5 early fit with the clerk. |
| 05 | Primary form refinement | Pass | 07b joinery, counter panels, window tracery, case and door. Local/VF07/07b clay entry and both sides. Minimum eye clearance 177 mm. |
| 06 | Secondary forms | Pass | 07c raises the clock by 190 mm and seats glazing bars in the rails. Window, door and entry views repeated at 07d. |
| 07 | Tertiary forms and high-poly detailing | Pass | Direct detail on 07d. Clock hands at 9:05, chain mount, ledger spines, plaques and tied bundles. Close-ups in Local/VF07/07d. No separate sculpt required. |
| 08 | Retopology and game mesh | Pass | Direct static game geometry. 07d geometry.json verifies closed meshes without degenerate faces. Six wire views show the contact and curved details. |
| 09 | UV unwrapping | N/A | Room-space shader coordinates and mesh lettering use no UV atlas. |
| 10 | Texture baking | N/A | No high-to-low map transfer. The shader calculates grain, light, frosting, highlights and surface variation. |
| 11 | Texturing and material development | Pass | Procedural plaster, timber, leather, brass, green glass and frosted panes. Unity lighting projection aligns to the three window bays. Gray and color controls under Artifacts/vf07-final. |
| 12 | Rigging, skinning and deformation | N/A | Static furniture. The separately verified clerk rig is unchanged. The letter uses a presentation transform. |
| 13 | Optimization | Pass | 123 static groups share 38 finishes and contain 130,108 triangles. Static props grouped by fixture and finish. No generated colliders or LOD meshes. See 07d manifest and player checks. |
| 14 | Rendering, comparison and refinement | Pass | Reopened 07d clay, wire and color views. Compared HUD and clean entry, side reaches, expressions, both choices, pause and retry to VF06 via the actual Windows player. |
| 15 | Unity integration and validation | Pass | Reimported 07d with intact transforms, names, materials and metre bounds. Executable smoke, Edit Mode and Play Mode results below. |

| ID | Quality checkpoint | Result | Reviewer, finding and evidence or reason |
| --- | --- | --- | --- |
| C01 | Design | Pass | Three independent advisers reconciled the local room control, counter tolerances and sight lines. See decision above. |
| C02 | Blockout | Pass | Independent asset reviewer checked the saved assembly and early Unity fit. Minimum eye clearance 215 mm. No blocked seal, hands or tray. |
| C03 | Primary forms | Pass | Independent reviewer verified 07b clay, color and measurements. Unchanged contact bounds and 15,120 enclosure samples. |
| C04 | Secondary forms | Pass | Reviewer identified a clock/lamp tangent and short door glazing bars at 07b. Fixed at 07c and rechecked entry, glazing and side clay views on 07d. |
| C05 | High detail | Pass | 07c panel trim cut the PRIVATE plaque. 07d places it 17.5 mm clear. Independent door, plaque, clock, ledgers and tray checks passed. |
| C06 | Game mesh | Pass | Independent review of six 07d evaluated wire views and technical checks. 15,120 enclosure hits with 177 mm minimum eye clearance. FBX round trip worst bounds difference below one micrometre. |
| C07 | UV and bake | N/A | Procedural world-space materials require no UV or bake checkpoint. |
| C08 | Material | Pass | Independent reviewer verified readable face, seal, tray and cuffs in color and grayscale. Fine brass edges and small ledger lettering alias at 720p. |
| C09 | Deformation | N/A | Room is static. Check the moving clerk and envelope separately with the interaction tests. |
| C10 | Final | Pass | Independent asset review of 07d and vf07-final player passed. The code reviewer confirmed caption timing, the 28-sample return check and corrected lamp glow. The two retries separately reproduce the opening clean and HUD frames byte for byte. |

**Performance** · The first hidden window returned black benchmark targets and the 1080p request was clamped to 1440 × 900. Discard the timings under vf07-final-720 and vf07-final-1080. The revised probe draws each frame explicitly into a fixed-size target and checks for visible content before writing the CSV. The Windows smoke rerun under `Artifacts/vf07-measured/` matched all 36 previously reviewed PNGs byte for byte. The shipped local player uses this probe. Runtime assembly SHA-256 `f266f4bed4205f26d83f85d1356ce3482b86290c6dff6cb24b3201ac15df9c1a`.

The development player ran Direct3D 11 on a GTX 1660 and Ryzen 5 2400G, PC preset, render scale 1, no post-processing. Each run used 120 warmup and 600 timed samples with both choices and the HUD. The synchronized cost includes pose update, camera render and a one-pixel readback. The host loop includes background scheduling. It averaged 16.70 ms at both resolutions. This is an offscreen check. Foreground presentation rate, GPU-only timings, power state and other hardware remain unverified.

| Resolution | Synchronized median / p95 / worst in ms | Synchronized frames over 16.67 ms | Host loop p95 / worst in ms | Host frames over 1000/60 ms | Unity allocated |
| --- | --- | --- | --- | --- | --- |
| 1280 × 720 | 7.40 / 8.10 / 9.59 | 0/600 | 16.77 / 18.12 | 474/600 | 140.5 MB |
| 1920 × 1080 | 7.50 / 8.09 / 10.47 | 0/600 | 16.81 / 17.25 | 463/600 | 140.7 MB |

See `Artifacts/vf07-measured/performance.json` and the CSV, rendered frame and player log in `Artifacts/vf07-measured-720` and `Artifacts/vf07-measured-1080`. The corrected samples include actual images of the full room at both target sizes. A strict foreground 60 fps target remains open.

**Correction and decision** · The three Blender review iterations resolved the clock tangent, glazing bars and door plaque. The visual and verification reviewers found no blocking defects in the integrated room. Keep VF06 as the approved character control. Creator review of VF07 itself remains a separate judgment. This is a playable visual prototype, with scripted movement of the player’s envelope and no modeled player hand. No merge, cleanup, public release or participant activity.

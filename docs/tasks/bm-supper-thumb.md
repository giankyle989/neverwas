# Task bm-supper-thumb

## Specification

**Goal** · Shorten Marta's overextended thumbs in the R2 supper grip while preserving the rest of the shot

**Scope** · [R2-14](./bm-supper-r2.md) has an overlong apparent thumb reach on the right of Grip and the opposite side of Seat. Check both. Sculpt only the thumbs and blend at their roots if needed. Preserve the grasp, nail width, other fingers, paper, face, cuffs, saloon, optics and lighting. No rollout.

**Acceptance** · Aim for a modest 5–9 mm reduction in reach on the affected hand(s), subject to visual review. Require a natural bend, clean nail and pad in matched 1080p Grip, Seat and Listener, no paper intersection, front and rear gaps under 0.25 mm with front pad inside the edge (absolute paper X below 65 mm). Reject a pinched nail or floating grip even with a better length. Preserve the other assets and topology, hold R2 if any test fails.

## Plan

One lead owns this record, project record, review links, comparisons and integration. Same milestone, prior writers released. Four specialists, up to three in parallel. All check the root D:/GameDev/neverwas, work only on this task, no further delegation.

1. thumb_studio (blender_specialist) alone operates Blender MCP, verifies clean source and device, diagnoses and owns art/blender/bm-supper-thumb and Artifacts/bm-supper-thumb except review. In parallel thumb_visual (asset_reviewer) diagnoses the artistic failure and thumb_tech (technical_artist) checks dependencies, both read-only.
2. After diagnosis, studio adjusts 05 and verifies 06, 07 and 08 in order. Technical and visual specialists review controls and saved previews. Review each before advancing. No new blockout.
3. Studio tests 11 on that revision with thumb_material (material_artist, read-only shader and nail review) and visual. At 13 studio preserves the mesh and checks cost with technical and visual.
4. At 14 studio reopens and renders with technical and visual independently checking measurements and art. Lead checks actual files, nw.py check, check --model bm-supper-thumb and diff. Retest any correction before handing back to creator.

17 skills. Lead neverwas-plan for ownership. Studio refine-model, neverwas-blender, model-scene and model-diagnose for isolation, model-forms, model-silhouette, model-fit, model-detail and model-topology for shape and contact, model-materials, model-optimize and model-compare for downstream checks and capture. Reviewers neverwas-evidence, neverwas-asset-review, model-review-visual and model-review-technical for independent testing. Eight tools. Git, PowerShell and nw.py for lead checks, collaboration for staffing, view_image for all reviewers, Python for measurements, Blender MCP for studio and Node for the lead’s offline comparison control test.

## Evidence and handoff

**Creator approved Visual Milestone 1** · Corrected R2 source (`223ae24:art/blender/bm-supper-thumb/Marta-Saloon-Thumb-14.blend`), SHA-256 `c152325e70d8074c9be391c81ac8487a75421ebeca02ea4e14b56cade795f90d`. The [visual milestone plan](../planning/before-midnight-visual-milestones.md) carries this standard forward.

Baseline 8af2843a, SHA-256 verified. Grip and Seat show excessive projection across the wire. C03–C08 use the same unmodified 05 source for each downstream retest. No new geometry after the localized shortening.

**Diagnosis** · Studio verified Blender 5.3.1 PID 44452 on a clean R2-14, Cycles CPU at frame 1. Independent visual review reproduced excessive reach at screen right in Grip and screen left in Seat and Listener. Technical review confirmed 13,464 triangles per hand, front gap L/R 0.109/0.123 mm with X +55.11/−55.81 mm and support gaps 0.095/0.015 mm. Prior reach over the edge measured 23.291/22.905 mm. Try 7 mm outward on both pads parallel to the face of the paper with a smooth transition through the shaft. Keep contact well inside the edge, the nail intact and all 428 other objects fixed.

**Integration** · One lead and four specialists with three seats in parallel. thumb_studio saved the only edits in 05 (`223ae24:art/blender/bm-supper-thumb/Marta-Saloon-Thumb-05.blend`) and 14 (`223ae24:art/blender/bm-supper-thumb/Marta-Saloon-Thumb-14.blend`). Evidence is under `Artifacts/bm-supper-thumb/`. The checks used one corrected mesh for stages 05–13. No extra changes to detail, topology, shading or cost were needed. thumb_tech checked the reopened 14 source against 05 and R2-14. Grip, wrist, supporting fingertips, camera and lighting checks match. All 428 other geometry objects remain unchanged.

**Landmarks** · The target in the three CSV comparisons at 14 is the intended 7 mm change in the plane of the paper, derived from the measured pose. The chapter concept is a qualitative reference. In the Grip view the tips move about 27 and 21 pixels towards their respective envelope edges. Wrist and support coordinates are unchanged. The change is smaller in Listener and Seat.

### Model quality

Delivery: refinement

Additional stages: 05 06 07 08 11 13

**Asset and revision** · Marta, static R2-14 to thumb refinement. Same seated pose. Protect backing fingers and wire.

**Visual target** · [Supper](../design/interface/supper.png) for character tone. Compare against Artifacts/bm-supper-r2/14 Final-Grip, Final-Seat and Final-Listener at 1920 × 1080 for thumb reach, crease and nail. Creator approves expansion.

**Resume point** · art/blender/bm-supper-thumb/Marta-Saloon-Thumb-14.blend c152325e, reopened. Check Final-Grip, Final-Listener and Final-Seat under Artifacts/bm-supper-thumb/14 against R2-14.

**Final comparison** · Blender Cycles CPU, 16 samples, 1920 × 1080. Use `Artifacts/bm-supper-thumb/review/index.html` for the six original and revised frames in place. Select Compare and drag or press 1 and 2 to alternate. Lead checked PNG dimensions, provenance hashes, hand measurements and all six paths. Node tested selection, toggles and divider logic with a simulated DOM. No fresh browser layout test. Independent technical and visual verdicts at C10 below.

| ID | Production stage | Result | Target, observation and evidence |
| --- | --- | --- | --- |
| 01 | Reference gathering | N/A | Same character and chapter reference as R2. |
| 02 | Concept development | N/A | Existing concept retained. |
| 03 | Technical planning | N/A | No change to production brief or budget. |
| 04 | Blockout | N/A | R2 approved blockout retained without new parts. |
| 05 | Primary form refinement | Pass | 05 e3128bf8. Hands L/R reach 16.291/15.905 mm, both down 7.00 mm. See 05/hands.json and changes.json. |
| 06 | Secondary forms | Pass | 05/grip.json. No intersections across eight hand and paper pairs. Thumb contacts at X +62.111/−62.813 mm, gap 0.109/0.123 mm. Rear unchanged. |
| 07 | Tertiary forms and high-poly detailing | Pass | 05/Detail-Grip.png and Detail-Seat.png. Clean nail edge, creases follow bend. Maximum change across 66 pairwise nail distances per hand below 0.000008 mm. |
| 08 | Retopology and game mesh | Pass | 05/topology.json and wire-Grip.png. Both hands closed with 13,464 evaluated triangles each. No intersections or reversed faces. |
| 09 | UV unwrapping | N/A | No image maps or UV edits. |
| 10 | Texture baking | N/A | Procedural materials and vertex colors. No bake. |
| 11 | Texturing and material development | Pass | 05/Detail and neutral Grip and Seat crops plus gray variants. All shader and attribute signatures identical to R2. |
| 12 | Rigging, skinning and deformation | N/A | Single static pose without rig. |
| 13 | Optimization | Pass | 05/costs.json and 14/costs.json. No reduction. 430 objects, 170 geometry data blocks, 3,786,796 evaluated triangles and 1,103 slots match R2. |
| 14 | Rendering, comparison and refinement | Pass | 14 c152325e, clean reopen, 14/reopened.json and render-provenance.json. Matched Grip, Listener and Seat at full size. Both tips shorten and preserve contact. |
| 15 | Unity integration and validation | N/A | Source refinement only. |

| ID | Quality checkpoint | Result | Reviewer, finding and evidence or reason |
| --- | --- | --- | --- |
| C01 | Design | N/A | Design from R2 retained. |
| C02 | Blockout | N/A | Retain R2 independently reviewed assembly. |
| C03 | Primary forms | Pass | thumb_visual and thumb_tech passed 05 versus baseline. Natural taper across Grip, Seat, Side and Listener. Exactly 179 of 1,689 points moved per hand, all free of other finger influences. |
| C04 | Secondary forms | Pass | thumb_tech and thumb_visual passed 05. Same backing contacts, wrist centers and cuff openings. |
| C05 | High detail | Pass | thumb_visual passed the matched 05 close and seating crops in color and grayscale. No pinched tips or slipping contact. |
| C06 | Game mesh | Pass | thumb_tech and thumb_visual passed 05. Joint loops continuous, largest affected cage normal rotation 17.1 degrees and no inversion. |
| C07 | UV and bake | N/A | No baked textures or changed UVs. |
| C08 | Material | Pass | thumb_material and thumb_visual passed 05. Neutral Seat has softer contrast. The nail margins and pad contact remain legible. |
| C09 | Deformation | N/A | Static pose. |
| C10 | Final | Pass | thumb_visual passed 13 and all three 14 shots. thumb_tech passed unchanged cost and reopened measurements. Creator approved the corrected stills. |

**Correction and decision** · Original C03 overreach reduced by 7 mm per side with a smooth transition along the shaft. The nail and thumb pad travel together. Both hands required the correction in different camera angles. Keep R2-14 intact. Checked with nw.py check, check --model bm-supper-thumb and Git diff --check. Static refinement only. Use c152325e as the protected baseline for the next authorized study. No Unity, rig, gameplay changes or performance claim.

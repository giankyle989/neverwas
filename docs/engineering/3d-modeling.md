# 3D modeling procedure

For a [new model](../../.agents/skills/3d-model/SKILL.md) or [correction](../../.agents/skills/refine-model/SKILL.md), use the six milestones below. Keep one [checklist](../templates/model-checklist.md) per asset in the task record. Set the delivery scope, intended player action, revision and pass criteria before building.

| Scope | Minimum required stages |
| --- | --- |
| `blockout` | 01–04 and 14. Add function checks for a working prototype and 15 for an imported blockout. Keep the blockout label. |
| `source` | 01–06, 08, 11, 13 and 14 for finished Blender art. |
| `unity` | All required source stages plus 15 for the imported asset. |
| `refinement` | The affected stages, their dependencies and 14. Include 15 if the correction includes Unity delivery. Only certify the correction. |

Add applicable stages to these minimums. A sculpted, textured character with baked detail and a deforming rig needs 07, 09, 10 and 12. A modular wall with tiling textures needs 09 but can skip sculpting, baking and skinning. Mark every omission **N/A** with its reason.

In the checklist set `Delivery` to the scope above. List additional required IDs in `Additional stages`, separated by spaces, or use `none` if the minimum covers the assignment. For a refinement, list the affected work beyond 14, including any downstream tests that must be repeated. Record the reason for any later scope change. Follow the [completion check](./development-guide.md#model-evidence) for each task.

## Character creation

Start a human character with the complete Blender Human Base Meshes figure in a neutral A-pose. Record the bundle version, object, author, license and any proportion edits. Establish metre scale, a floor origin and a forward direction that match the Unity scene. Keep the character's own head, hands and feet connected to the anatomical design. Check eye height, reach and shoulder clearance against the intended props.

1. **Dress the neutral figure.** Preserve the underlying body. Keep skin materials, facial features, grooming, inner garments, main garments, outer garments, accessories and surface details editable separately wherever used. Fit garments from the inside out with actual clearance at collars, shoulders, elbows, wrists and hems. A garment can start as a duplicate of a body surface. Give it its own geometry and fit. Keep covered anatomy recoverable with reversible masks or remove hidden faces only on an export copy.
2. **Save the clothed A-pose.** Compare front, side, back and intended camera views before binding. Review silhouette, seams, body coverage and prop clearances. Keep a versioned, reusable neutral source through all later edits.
3. **Bind the layers.** Use a single skeleton with the A-pose as rest. Transfer compatible weights from the body to each garment and adjust them at bends. Normalize influences, check for unweighted vertices and respect the importer limit. Attach rigid accessories and grooming to their supporting bones. Verify that returning to rest recovers the original fit.
4. **Pose for the scene.** Keep the performance in the rig or action. Review intermediate bends and a stress pose as well as the intended gesture. Check both sides for pinching, skin breakthrough, floating trim, floor contact and hand placement. Correct the neutral fit or weights and repeat affected checks before export.
5. **Verify in Unity.** Inspect the actual skinned import in the rest pose and the performance pose. Measure deformed vertices for contact. Save an unobstructed full figure and the player's view with the real lighting, props and interaction. Recheck reaction and retry. Record the exact sources, exported revision, views, test results and remaining limits in the task record.

See [The Last Letter clerk](../../art/letter-clerk.md) for the first application of this workflow.

## Visual quality during long sessions

Allow hours for a character when needed. A time estimate helps schedule work. It never justifies lowering the agreed target, skipping a pass or approving a stand-in. At C01 pair the [art bible](../design/art-bible.md) and chapter reference with the closest intended camera, a wider view and a visible reason to reject the work. For a speaking character check facial structure, gaze and hand contact up close, then hair, tailoring, posture and recognition across the room.

At each applicable checkpoint compare the saved revision against that stage’s target before starting dependent work. Repeat sculpting, surface, pose or lighting passes while a visible defect remains. Save a numbered source before costly work and after each accepted pass. Record the path, completed stage, unresolved defect, next operation and comparison view. After an interruption verify the session and check whether the previous operation finished before retrying. Leave an unresolved checkpoint open with a resumable handoff.

On the GTX 1060 6 GB, use smaller previews or regional renders to iterate. Verify the actual render device in the session and record any fallback. If memory runs short, reduce preview cost or schedule a longer render. Preserve the master and capture the full frame at the agreed review resolution before final judgment. Keep Blender render time separate from measured Unity frame times.

Keep an approved visual master before making a cheaper runtime copy. Compare matched cameras, poses and lighting after optimization. Restore lost expression, material separation or contact before accepting the copy. At C10 show the reopened result alongside its target and record the independent artistic verdict separately from technical checks. Label Blender renders and Unity captures accurately. When the brief reserves approval for the creator, hold expansion until they explicitly approve that revision.

## Quality checkpoints

At each checkpoint record the revision, expected and observed result, evidence path and reviewer. **Pass** requires evidence for every applicable stage. Use **Rework** for a failed criterion and **Unverified** for missing or stale evidence. Reserve **N/A** for a checkpoint with no applicable stages. An open required check prevents the lead from claiming that delivery.

| Checkpoint | Review | Stages | Evidence to examine |
| --- | --- | --- | --- |
| C01 | Design | 01–03 | Reference provenance, consistent targets and measurable constraints |
| C02 | Blockout | 04 | Scale, silhouette, early fit and independent review before detailing |
| C03 | Primary forms | 05 | Multi-angle clay views and measured proportions |
| C04 | Secondary forms | 06 | Assembly, attachment points, rough poses and clearances |
| C05 | High detail | 07 | Close-up beside the same feature at gameplay size |
| C06 | Game mesh | 08 | Wireframe, evaluated shading, edge flow and geometry cost |
| C07 | UV and bake | 09–10 | Layout, checker, texture density and applicable map inspections |
| C08 | Material | 11 | Neutral and scene lighting, grayscale and color |
| C09 | Deformation | 12 | Rest, working and extreme poses plus transitions |
| C10 | Final | 13–15 | Scoped costs, reopened source, independent comparison and assigned Unity results |

## Parallel handoffs

The lead selects the delivery and any additional stages before assigning [specialists](./development-guide.md#specialists). Use `--delivery` for scope and repeat `--stage` for each additional stage. The [creation](../../.agents/skills/3d-model/SKILL.md) and [refinement](../../.agents/skills/refine-model/SKILL.md) skills link to the focused instructions. Give each specialist the assigned module, inputs, revision and comparison to return.

| When | Independent work | Handoff |
| --- | --- | --- |
| Before building | The `reference_researcher` checks provenance, the `art_director` defines contours and the `technical_artist` proposes tolerances. | Reconcile all three against the same brief at C01 before construction. |
| Blockout and forms | The `blender_specialist` builds while the `asset_reviewer` prepares visual and technical challenges. A `material_artist` can propose a palette independently. | Review the saved blockout at C02 before detailing. Keep C04 pose references for motion tests. |
| Stable game mesh | Material and technical advisers can inspect saved evidence and plan surface and rig checks concurrently. | The operator applies changes serially. Check each applicable C07–C09 result against the same mesh before optimization. |
| Delivery | The reviewer checks reopened evidence while the `unity_integrator` tests any assigned import from that revision. | The reviewer also checks the import evidence before C10 closes. Retest disagreements at their source. |

Only the assigned operator uses [Blender MCP](./development-guide.md#blender-mcp) and [verifies the session](../../.agents/skills/model-scene/SKILL.md). Advisory specialists work read-only. For a correction, begin with the baseline failure and an independent control, then repeat only affected work and 14. Preserve earlier results with their revision. The lead records the evidence paths, observed difference, remaining dependencies and next owner in the task.

## 1. Brief and visual targets

### 01. Reference gathering

From the chapter and brief, gather dated references for scale, construction, clothing and materials. Record sources and label inventions. Resolve contradictory period details or mark them provisional. Identify one plausible player confusion to test.

### 02. Concept development

For finished art, version the concept sheet, assembled views and exploded breakdown together. Match proportions, handedness, part IDs and attachments across views. Show continuous forms intact with labelled regions. Revise conflicting targets before construction. A dimensioned sketch or brief with a human reference suffices for a blockout.

### 03. Technical planning

Turn the targets into tolerances in metres, contact points, pivot, required motion and any cost limits. Choose direct modeling or a high-detail source, UV strategy and necessary maps. Define repeatable views with camera height, field of view, distance, resolution, lighting and pose. Label estimates. Replace vague goals with observable tests before C01.

## 2. Blockout

### 04. Blockout

Build neutral volumes with the working pivot, openings and ground contact. Save the first assembly. Compare bounds with a human reference and test the unlabelled silhouette from the route and at reach, at actual display size. Repeat modules around a corner to expose pivot, grid or opening errors.

When Unity is available for the assignment, [test an early import](https://docs.unity3d.com/6000.3/Documentation/Manual/UsingHumanoidChars.html) against a one-metre cube and the player camera. Correct scale, facing or visibility before detail. Have the reviewer challenge the saved blockout at C02. For a simple blockout, proceed to 14.

## 3. Form and function

### 05. Primary form refinement

Compare clay views against front, side and three-quarter targets. Measure major landmarks and negative space. Establish anatomy beneath clothing, the roofline against adjacent buildings or a tool’s main volumes. Adjust proportions until the outline reads from each required approach.

### 06. Secondary forms

Add structural layers, joints, panels and large folds. For a character, [test a rough work pose](https://studio.blender.org/blog/live-retopology-at-bcon22/) and a difficult bend before fixing joint loops. Sweep a prop through its range with a hand proxy or a player proxy through doorways. Capture contacts and clearances. Correct slipping grips, clipping or blocked openings and repeat the motion.

## 4. Finish and technical checks

### 07. Tertiary forms and high-poly detailing

Where close views justify it, add fine bevels, stitching or engraving on a separate detailed source. Compare close and gameplay views against C04. Keep silhouette changes in geometry. Move fine surface detail to maps or simplify it if it obscures a usable feature.

### 08. Retopology and game mesh

Build a lighter mesh from the detailed source or validate the directly modeled mesh. Place loops where C04 showed bending. Inspect wireframe and shaded views for lost contours, unintended openings, duplicates, inverted faces and shading breaks. Repair locally and remeasure evaluated triangles against the brief.

### 09. UV unwrapping

For mapped surfaces, lay out seams, check padding and compare texture density with a checker. Repack stretched or bleeding islands. Document intentional repeats on tiling surfaces. For baked lighting, verify a separate non-overlapping lightmap layout in the source or on import.

### 10. Texture baking

For required maps, use the game mesh alone or project from the detailed source. Match [bake and export triangulation](https://experienceleague.adobe.com/en/docs/substance-3d/bakers/guides/triangulating-before-baking). Inspect individual maps and the shaded mesh for skew, seams and projection from unrelated parts. Adjust the projection cage or isolate parts and rebake before painting.

### 11. Texturing and material development

Build material assignments from the reference palette and applicable maps. Compare color, roughness and highlights under neutral and gameplay lighting. Check grayscale separation at reach and route distance. Adjust competing contrast, implausible wear and visible joins across repeated modules.

### 12. Rigging, skinning and deformation

Once the game mesh is stable, rig planning can proceed alongside surface work. For deforming assets, bind the mesh, weight joints and replay the C04 tests through intermediate frames. For rigid mechanisms check pivots and motion limits. Record grips, joint volume, foot contact and clothing clearance. Correct weights, pivots or edge flow where motion fails.

### 13. Optimization

Record triangle counts, material slots and texture sizes against any limits. Prepare collision proxies and levels of detail where useful. Compare silhouettes and clearances across variants. Simplify expensive regions while preserving working edges and the landmark outline. Verify runtime cost in 15 when assigned.

## 5. Saved revision and independent review

### 14. Rendering, comparison and refinement

Reopen the saved source under `art/blender/` in isolation. Store evaluated views and measurements under `Artifacts/` by revision. Match pose, projection, scale, framing and light to the targets. Pair assembled and breakdown renders with their designs. Move copies only for exploded views, account for each part once and exclude presentation objects from exports. Compare blockouts with their dimensioned brief.

The [independent reviewer](../../.agents/skills/neverwas-asset-review/SKILL.md) checks revision identity, the likely confusion and an unaffected feature. Preserve the baseline for corrections. Return to the earliest failed stage and mark dependent evidence **Unverified**. A topology change can invalidate UVs, maps, weights, cost measurements and exports. Repeat affected checks, the original failure and the protected comparison on fresh evidence before closing C10.

## 6. Unity verification

### 15. Unity integration and validation

Check the scoped export and paired `.meta`. Compare imported bounds, facing, pivot, normals and materials against the source. Walk the actual route and test reach, collision, moving parts and applicable animation in the game camera. Inspect lighting seams, [LOD transitions](https://docs.unity3d.com/6000.3/Documentation/Manual/class-LODGroup.html) and measured performance against the brief. Save the build or scene revision and results using the [verification guide](./development-guide.md#verification-by-change).

Trace discrepancies to the source, export or import, fix at the owning stage and rerun affected tests. If Unity is unavailable for an assigned delivery, leave 15 and C10 **Unverified** and report the Blender results separately.

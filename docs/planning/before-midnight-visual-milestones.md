# Before Midnight · Visual quality milestones

> **Archive.** For current work use the [project roadmap](../planning/roadmap.md).

> Archived prototype. See the [current roadmap](./roadmap.md) for active work.

**Milestone 1 approved · [Milestone 2 in progress](../tasks/bm-vq02-spill.md).** The creator approved Marta and the dining saloon after the [thumb correction](../tasks/bm-supper-thumb.md). This sets the standard for posed Blender art. [Chapter completion](./phase-2-tasks.md#g--finish-the-chapter), movement, live lighting, performance and H09 still need their own evidence. H02 remains withdrawn.

## Approved reference

Use Marta-Saloon-Thumb-14.blend (`223ae24:art/blender/bm-supper-thumb/Marta-Saloon-Thumb-14.blend`), scene `Supper Thumb 14`, collection `Supper R2`, frame 1. Preserve the original. The two thumb tips reach 7 mm less across the folded wire than in [the earlier R2 study](../tasks/bm-supper-r2.md). The other fingers, expression, clothing, glass, room and lighting are the controls.

| Local frame in `Artifacts/bm-supper-thumb/14/` | What to carry forward |
| --- | --- |
| `Final-Seat.png` | At 75° horizontal field of view, read the glass against pale linen, Marta to the right and the open aisle beyond. Keep the evening sea calm. |
| `Final-Listener.png` | The gaze asks a question. Keep the head tilt, pinned hair, high collar and gathered ink-blue wool distinct in warm light. |
| `Final-Grip.png` | Preserve the rounded pads, nail widths, curled support fingers and private fold. Both hands hold the paper without crossing it. Front and rear gaps stay below 0.25 mm in this pose. |

Open `Artifacts/bm-supper-thumb/review/index.html` locally and press **2** for the approved revision or **1** for its predecessor. R1, R2-14 (`8af2843a`) and the old R2 ZIP show earlier work. Only the three views above were rerendered for the correction. Capture new Wide, Aisle and other controls from the corrected master before using them as matched references. The oblique Saloon view partly overlaps glass and paper. Judge their separation from Seat.

## Sequence

These are visual studies within [Before Midnight](./phase-2-tasks.md), separate from the archived Titanic M1–M5 shown by `nw.py status`. Rows after 1 propose an order using the [chapter production list](../chapters/before-midnight-art.md#consolidated-production-list). Start only the authorized milestone. Keep each result linked to its own task and record which comparisons it establishes.

| Visual milestone | Question and exit evidence | Related work |
| --- | --- | --- |
| 1 · Marta and the saloon · **Approved** | Can we read her question and her grip at the same table? Corrected posed master and three matched views above. | ENV1, PROP1, CAST1, LIGHT |
| 2 · [The supper spill](#milestone-2) · **In progress** | Can the player see what will hit the glass and whose dress is at risk? Show the clean table, contact and four distinct outcomes. | ENV1, PROP1, CAST2, FX |
| 3 · The doorway wave | Can we tell who is waiting for whom? Compare Tomas’s raised hand and Lina’s delayed answer from the table and doorway. Establish the travelling companion’s distinct silhouette and a daylight reversal. | CAST1, MOT1, ENV1 |
| 4 · The steward’s station | Can we find the steward in either direction? Compare a loose list, each person holding it and the missed catch. Keep the spare menu and immediate way to the steward visible. | ENV2, PROP1, CAST1–2 |
| 5 · The appeal and crossing | Follow the early appeal from seat to desk to open rail. Compare wake against calm water, a changed course and late action at the same camera. Keep faces and the way back legible. | ENV3, LIGHT, FX |
| 6 · The bend and departure | With a small group, distinguish palm from beckon, separation from reunion and a missed invitation from a later boarding. Check the reverse route, lowered boat and empty rail before adding density. | ENV4, CAST1–2, MOT2 |
| 7 · Who came back | Compare known arrivals, a continuing search and absence. On prevention, return to breakfast and reverse the wave. Check the same people in outerwear and daylight. | ENV5, ENV1, CAST1, LIGHT |
| 8 · Crowd and performance | Retest the same signals, identities and paths under occlusion. Compare detailed sources with rigged, costed runtime copies, including transitions and lower detail. | CAST3, MOT1–2, G-01–05 |
| 9 · Integrated chapter | Check the six choices, unprompted approaches, effects reset, accessible UI and BM01–03 in play. Compare watching, skipping and interruption. Repeat affected H checks and an unchanged route on new builds. | G-01–08, H09 |

Test representative Unity imports and motion as soon as their production scope is authorized. Bring failures back to the affected source before multiplying assets. Stills cannot establish motion or play. Keep [cutscene work](../engineering/cutscenes.md#production-stages), G-06 audio and the [single final hands-on review](./phase-2-tasks.md#final-hands-on-test) in their own workflows. Screenshot review remains separate from player testing and distribution.

## Milestone 2

**Fresh session brief**

> Start Before Midnight Visual Quality Milestone 2 only in `D:/GameDev/neverwas`. Follow `AGENTS.md` and `docs/planning/before-midnight-visual-milestones.md`. Use the approved corrected R2 master as a protected reference. Stage the woman in white, turning diner and waiter with tray at the existing supper table. Use the R2 specialist waves and independent checks. Test the elbow reach and visible skirt in clay before detailing. Deliver matched full-resolution Blender screenshots and the saved source for review. Stop before animation, Unity or the next milestone.

**First check.** Verify checkout and current owner against the session list and task record. Follow the [fresh-session procedure](../../AGENTS.md#start-each-milestone-with-fresh-context), including `fork_turns="none"` for every child. Do not duplicate an active or uncertain owner. Run from the root in PowerShell.

```powershell
git rev-parse --show-toplevel
git status --short
python tools/nw.py status
$master = 'art/blender/bm-supper-thumb/Marta-Saloon-Thumb-14.blend'
$approved = 'c152325e70d8074c9be391c81ac8487a75421ebeca02ea4e14b56cade795f90d'
if ((Get-FileHash -LiteralPath $master -Algorithm SHA256 -ErrorAction Stop).Hash -ne $approved) { throw 'Check the approved Marta master before editing' }
```

Check the [project record](../project-record.md), local render manifest `Artifacts/bm-supper-thumb/14/render-provenance.json` and three original PNG hashes. These artifacts are local and ignored by Git. If missing, recover the matching evidence or recapture from the verified source and label the new captures. Never substitute the earlier ZIP. On a missing or mismatched master, recover the approved file before editing.

**Plan on authorization.** Read any existing `docs/tasks/bm-vq02-spill.md` first. Preserve it on resume. Use [3d-model](../../.agents/skills/3d-model/SKILL.md) for new models. The shorter [refinement](../../.agents/skills/refine-model/SKILL.md) plan applied only to the thumb repair.

```powershell
python tools/nw.py plan --brief "Before Midnight Visual 2 - stage the supper spill and interventions" --area blender --model create --delivery source --stage 07 --save bm-vq02-spill
```

Complete the specification, tolerances, staffing, skill and tool counts, stage choices and [checklist per model](../templates/model-checklist.md) before dispatch. Work in `art/blender/bm-vq02-spill/` and `Artifacts/bm-vq02-spill/`. Keep a clean control with the new people hidden. Log any necessary changes to table blocking separately and repeat affected checks.

**Blockout rejection test.** From Seat, show the white skirt on the left, glass within reach, paper on the right and waiter approaching from rear left. Check the elbow arc against the bowl in profile and tray clearance from Aisle. Test whether the wine can land on either fabric. Reject an impossible reach, hidden skirt, floating tray, blocked exit or a composition that only works after moving the camera. Preserve the existing 0.95 m clear aisle in the unoccupied control. Recheck occupied paths separately.

**Posed comparison set.** Use the [supper composition](../design/interface/supper.png) for staging and the [first intervention](../chapters/before-midnight-art.md#six-decisions-in-motion) for consequences. Pair the clean return with the instant before contact. Keep the same camera and exposure across the branches.

| Choice | Visible result |
| --- | --- |
| No intervention | The elbow tips the bowl. Wine reaches the white skirt and the woman looks down as she rises. |
| Move the glass | The elbow misses the displaced glass. Both fabrics stay dry. |
| Warn the woman | She clears her skirt. The cloth takes the wine. |
| Stop the waiter | The waiter goes around with the tray clear. The glass stays upright. |

Include a close view of each new face and its telling gesture, a side view of the contact and an aisle view. Repeat corrected Grip, Listener and Seat as controls. Keep the clean live start distinct from the remembered spill. Defer fluid motion, the five-second window, access to the steward in play, BM01 editing and watch/skip parity to runtime verification. Finish with the screenshots and remaining limits. Leave the next milestone unstarted.

## R2 review standard

Use the [Art Bible](../design/art-bible.md#quality-and-production-review), [chapter art direction](../chapters/before-midnight-art.md), [D26–38](./phase-2-decisions.md#art-and-movement) and [15 stages and 10 checkpoints](../engineering/3d-modeling.md#quality-checkpoints). R2 used harness `34c65e3`. Follow the current checkout’s safeguards and keep that level of evidence. A visible miss requires **Rework** even when every measurement passes.

1. **C01–02.** Dispatch reference research, art direction and technical art together. Agree on dated evidence, inventions, scale, camera, contacts, protected features and cost. One `blender_specialist` verifies the isolated scene and device and alone operates Blender MCP. Have an independent `asset_reviewer` pass the saved multi-angle blockout before detail.
2. **C03–06.** Follow the planner’s waves. Separate character, garment, prop and material assignments by file. The operator integrates one revision at a time. Inspect primary and secondary forms, detail and topology in order. Compare clay, silhouette, close and seated views, wireframe, joints, gaze, contacts, clearance and shading. Reject a generic face, rigid sleeve or implausible grasp. Save the first assembly and each accepted pass.
3. **C07–09.** Declare UV, baking and deformation stages when applicable. Give reasons for every exclusion. Compare neutral and scene light in color and grayscale. Check skin, cloth, glass and paper separation. Test working and extreme poses and transitions for any rig. Static R2 exclusions never carry over automatically.
4. **C10.** Keep the detailed master before any reduction. Record evaluated cost, materials and dependencies. Reopen in isolation, verify the source hash and repeat the failure case and unchanged control. Save matching assembly and breakdown views, full frames, camera settings, logs and hashes by revision. Compare technical and artistic verdicts independently. For Unity delivery include stage 15 and the [runtime comparisons](../design/art-bible.md#quality-and-production-review).

**Capture and recovery.** Match framing, field of view, pose, light, exposure and color management for each control. R2 used Blender Cycles CPU, AgX Medium High Contrast, exposure −0.82, denoising and 16 samples for main 1920 × 1080 frames. Match these settings for the supper comparisons. Inspect the full frames at 1:1. Use regional previews for iteration. Before long operations save a numbered source and note the path, completed stage, open defect, next operation and camera. Recheck ownership and completed work on resumption. Never lower the target to meet elapsed time.

**Closeout for Milestone 2.** The lead inspects the actual reopened images and evidence. Repeat affected checks after any revision. Record distinct visual and technical decisions, deviations, remaining gaps and next owner in the task, then link it from the project record. Update this sequence with the verified result. Run the checks below on the finished record. They validate the written evidence. The independent reviews establish visual quality.

```powershell
python tools/nw.py check
python tools/nw.py check --model bm-vq02-spill
git diff --check
```

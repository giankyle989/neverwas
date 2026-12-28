# Task opening-concepts

## Specification

**Goal** · Show the opening of Before Midnight through the seated player's eyes in two widescreen concept paintings.

**Starting point and scope** · Follow [the Art Bible](../design/art-bible.md) and the [BM01 boards](../chapters/before-midnight-art.md#cutscene-inventory-and-storyboard-beats). Study the remembered spill and the live return. Leave the rules, existing studies, historical approvals, cutscenes and Unity unchanged.

**Expected behavior** · The same view links wine on white fabric to the intact glass and Marta addressing us over a folded wire. No HUD, countdown, exposition or disaster clues in the saloon.

**Acceptance** · Compare both images at the same scale for chair height, credible reach and identifiable people. Reject a spectator camera, swapped seats, a spill confined to the cloth, or a stain persisting on return. Check the untouched HUD study separately. Still concept review only.

**Revision 2 · Approach** · The waiter gets lost behind the seated diner in the first pair. Add a separate BM01-10 view just before contact. At a glance the approaching man should visibly stride toward our table, tray in hand. The seated guest turns toward him, with the glass still upright. Reject a static or obscured approach. Preserve the original files and the earlier wake-up beat.

**Revision 3 · Interrupted** · The user clarified the task list covers Phase 2. Retain the single earlier-pose study only.

## Plan

**Revision 3** · One lead planned the seated view before the turn, return and intervention. Two read-only specialists, supper_direction and supper_review, checked staging and the risk of an ambiguous reach. The lead used neverwas-plan and imagegen. The team used neverwas-cutscene and the reviewer used neverwas-evidence. Seven tools covered inspection (Git, PowerShell, view_image), planning (nw.py, collaboration), generation (image_gen) and record edits (apply_patch).

### Earlier plans

- One lead owns this record, prompt set, generation, selection and files under Local/opening-concepts. Two read-only specialists start together. Art director (opening_look) checks style and saloon staging. Playability reviewer (opening_read) identifies continuity risks and independently checks the finished pair.
- Three skills. Lead uses neverwas-plan for coordination and imagegen for images. Reviewer uses neverwas-evidence to test the counterexample.
- Six tools. Git and PowerShell for shared inspection, nw.py for lead checks, image_gen for lead generation, view_image for visual inspection and collaboration for lead dispatch and review.
- Compare independent readings with the existing supper study. Generate the live view then derive the memory. Lead inspects both and runs nw.py check and Git whitespace checks. Reviewer checks saved outputs and rechecks corrections before lead handoff.

**Revision 2 assignments** · Isolated correction. One lead uses the same tools and skills to generate, inspect and save a new view with its prompt. One independent specialist (opening_read, read only) checks the actual revised image for direction of movement, separate roles and unchanged pre-spill state. Lead runs the same checks and records the result.

## Evidence and handoff

### Revision 3 delivery

Stopped after the first frame at the user's scope correction. The lead inspected `Local/opening-concepts/A-first-second.png` and verified the copy by SHA-256. The approaching waiter is in full stride, the seated guest faces ahead and his sleeve is clear of the glass. Both specialists supplied advance notes only. No independent review of this new image or further image assignment. Continue with the [Phase 2 task list](./phase-2-task-list.md).

### Earlier studies

**Revision 2** · Saved `Local/opening-concepts/00-approach.png` and `approach-prompts.md`. A second pass softened the waiter's exaggerated stride. Hashes confirm both original files are unchanged. Project and whitespace checks passed. The assigned review was interrupted. During the [storyboard](./opening-board.md) review, board_check independently inspected this image and confirmed that the white jacket, tray and stride read in the left aisle. The dark elbow already overlaps the glass, so the board shows a prior pose as well. The wider view and older waiter are exploratory.

**Results** · One lead and both reviewers completed their assignments. The art director flagged the hidden skirt and elbow distance in the old HUD plate. I used that plate as a reference, then replaced an awkward arm at the left with a seated diner behind the glass and derived the memory from the corrected live view. The built-in image generator produced two selected 1672 × 941 PNGs. The local copies match the generated files by SHA-256. See `Local/opening-concepts/01-memory.png`, `02-marta.png` and `prompts.md` in the same ignored directory.

**Independent review** · The playability reviewer confirmed the stain follows the skirt past the table edge, distinguishing the missed chance from the warning. The seat and cast match. The clean return shows the filled glass by the fork, distant waiter and Marta looking at us over her wire. No HUD or disaster cue is visible. The lead inspected both images and the original study. The project and whitespace checks passed.

**Decisions and next action** · These are proposed supper views. The intervening hull and headline inserts remain in the boards. The saloon and cast designs are illustrative. Check elbow contact, glass trajectory and reach in a future 3D layout. No changes to the HUD study or Unity and no playtest.

# Task bm-visual-milestones

## Specification

**Goal** · Record creator approval of the corrected R2 supper master and document the Before Midnight visual milestones and Milestone 2 handoff

**Scope** · Document approval of [the corrected R2 pose](./bm-supper-thumb.md), identify the next visual study and outline later milestones against the existing chapter work. Preserve the previous evidence, all approved design decisions, development status and withdrawn build. Documentation only.

**Acceptance** · From the project record and the Phase 2 task list, find the same approved source, comparative views, milestone sequence, exact fresh start and stop conditions. A successor can reproduce the harness and distinguish open runtime work from source approval. Reject an old R2 source digest, avoid reusing the earlier gallery for the corrected grip, and check that H02 remains withdrawn and G and H09 open. Verify links, commands and existing model entries.

## Plan

One lead owns this task record, the new docs/planning/before-midnight-visual-milestones.md, docs/project-record.md, docs/planning/phase-2-tasks.md, docs/playtesting/before-midnight.md and the status in bm-visual-supper, bm-supper-r2 and bm-supper-thumb. Three specialists in parallel, read-only.

- vq_writer (project_writer) traces the chapter production order, suggests the next study and flags invented requirements.
- vq_check (verification_engineer) verifies hashes, comparison evidence and safe command syntax, then checks the integrated handoff.
- vq_scope (scope_reviewer) checks the boundary between creator approval and playable delivery, then walks the final instructions as a fresh lead.

Two skills. Lead uses neverwas-plan for task scope and handoff. Reviewers use neverwas-evidence to test the instructions and challenge stale proof. Five tools. All use Git and PowerShell to inspect this checkout. Lead uses collaboration for staffing, Python for edits and evidence validation, and nw.py for planning and project checks. Reviewers may use Python and nw.py read-only.

Lead reconciles the proposed sequence against chapter art and G, writes and cross-links it, checks remaining approvals, verifies the saved master and runs nw.py check and relevant model checks. Reviewers challenge the result. Lead fixes and repeats affected checks. No production session starts here.

## Evidence and handoff

**Result** · Recorded the creator’s approval of [corrected R2](./bm-supper-thumb.md) c152325e. Updated [R1](./bm-visual-supper.md) and [R2](./bm-supper-r2.md) to identify the earlier evidence. The [project record](../project-record.md) and [Phase 2 task list](../planning/phase-2-tasks.md) point to the same [new visual roadmap and fresh brief](../planning/before-midnight-visual-milestones.md#milestone-2). The [facilitator sheet](../playtesting/before-midnight.md) now distinguishes archived H02 from a future replacement. All eight G rows and H09 remain open.

**Decision** · The existing task list did not name Visual Milestone 2. One lead and three parallel specialists followed the plan. vq_writer traced the first decision to the costume, service and prop inventory. The proposed next study tests whether the elbow can reach the bowl and whether the skirt is visible at Seat before detail work. The sequence after Milestone 1 is a proposal. Existing decisions and gameplay rules stand.

**Independent review** · vq_check walked both entry points, verified links, confirmed that the PowerShell check accepts c152325e and rejects 8af2843a, and checked the three corrected renders. vq_scope checked the integrated brief against the four spill outcomes, archived package restrictions and open G and H09 gates. Both passed. The lead repeated the source and image hash checks including grayscale and earlier references, checked all eight documents for unfinished fields and whitespace and confirmed there is no VQ2 production record.

**Checks and next action** · The plan preview without saving produced six waves and stage 07. Project check, model checks for bm-visual-supper, bm-supper-r2 and bm-supper-thumb and Git diff --check passed. Git reported line-ending warnings. No changes to the harness, art, Unity or packages. No editor runs or new runtime claims. Start the proposed VQ2 study only in a fresh authorized session in this checkout. Preserve the local master and ignored evidence when changing machines.

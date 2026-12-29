# Blender visual quality during long sessions

## Specification

Keep the art target fixed when a character takes hours. Give Blender operators a safe resume point and reviewers a visual comparison for every applicable checkpoint. An attractive preview alone cannot establish a finished asset. Preserve blockout and correction scope, historical records and the current chapter work.

## Plan

One lead, no subagents in this side conversation. Three skills guide the plan and the operator and reviewer handoffs (neverwas-plan, neverwas-blender, neverwas-asset-review). Four tools cover file inspection and edits (PowerShell), scoped commit review (Git), plan and project checks (nw.py), and regression tests (unittest).

Update the [procedure](../engineering/3d-modeling.md), model checklist, operator and reviewer skills and model plan output. Verify creation, blockout and correction plans, including the existing rejection of incomplete reviews. Check the commit paths. No changes to live Blender, GPU preferences or assets.

## Evidence and handoff

The planner now carries the review and resume rules into both previews and saved plans. Added regression assertions for creation and refinement. All 54 test_nw tests passed in a full archive of a7076b3 with only these seven files overlaid. The project check passed in the live checkout. In that checkout 12 tests hit an unrelated link to MakeTitanic.cs from the untracked before-midnight-cost.md inside the reduced test fixture. Left ongoing chapter files untouched. No live render or independent specialist review in this side conversation.

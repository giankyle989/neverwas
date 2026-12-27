# Model creation and refinement skills

## Specification

The [Blender workflow](../engineering/development-guide.md#blender-mcp) covers session safety and review. Add two project skills with distinct entry points for making a new model and correcting an existing one. Route each through the sole Blender operator and retain independent review. Preserve the original asset, scope, historical uncertainty and first-person checks. Leave the editor, Unity, backlog and MCP configuration unchanged.

Accept when Codex discovers both exact names, a Blender plan selects the requested skill and counts it once, a misplaced model option fails without saving, and ordinary plans still work. Check that a new landmark has a clear design-to-saved-model comparison and an existing prop can be improved without hiding a regression. No asset production in this task.

**Scope update** — The user requested a standard procedure for model quality. Define a common sequence, evidence and pass criteria for new and revised assets. Make the procedure reachable through the operator, reviewer and general workflow. Include a reusable per-model checklist automatically in new modeling records. A successful blockout cannot stand in for finished art, a polished render cannot excuse a broken interaction, and Blender checks cannot establish Unity results.

## Plan

**People** — 1 lead and 3 parallel subagents. The lead owns the planner, shared skill, Blender agent, instructions, guide, records and integration. The creation writer owns `.agents/skills/3d-model/SKILL.md`. The refinement writer owns `.agents/skills/refine-model/` including a landmark comparison helper. The verification engineer owns regression tests in `tools/test_*.py` for the new behavior and independently reads the integrated workflows.

**Skills (5)** — The lead uses `neverwas-plan` for dispatch. Both authors and the lead use `skill-creator` for discoverability and `neverwas-blender` for operator constraints. The verifier checks `neverwas-asset-review` for reviewer boundaries and uses `neverwas-evidence` for counterexamples.

**Tools (8)** — Git and PowerShell for workspace inspection, apply_patch for edits, nw.py for planning and harness checks, Python unittest for verifier and lead regression runs, quick_validate.py for the lead's skill validation, Codex app-server for discovery and compare.py for matched landmark tests by the refinement writer and verifier.

**Order** — Write both skills, design tests and implement routing concurrently. Use `--area blender --model create` or `--model refine`. Keep generic Blender planning available. The lead integrates links and checks, then the verifier challenges the combined result and rechecks corrections.

**Second wave** — With the same team, the creation writer owns the quality standard in `docs/engineering/3d-modeling.md`, the refinement writer owns independent quality criteria in the asset review skill and reviewer role, and the verifier tests checklist inclusion and preservation. The lead owns the checklist, its integration with saved plans and the workflow links. The lead and verifier also inspect the two new skills, bringing the distinct skills used in review to 7. Walk a poor-quality candidate through the procedure before closing.

## Evidence and handoff

**Delivered** — One lead and the three assigned specialists completed both waves. Added [3d-model](../../.agents/skills/3d-model/SKILL.md), [refine-model](../../.agents/skills/refine-model/SKILL.md), a measurement helper and the [six-stage procedure](../engineering/3d-modeling.md). Updated the Blender operator, reviewer, Unity integrator, planning guidance and entry points. New creation and refinement records carry the [checklist](../templates/model-checklist.md). Existing records remain intact. The second wave extended the initial skill work to cover quality decisions at the user’s request.

**Checks** — A fresh Codex app-server skill listing found both names enabled at repository scope with no local discovery errors. All 10 skills passed quick validation. `python tools/nw.py check` passed and all 32 harness tests passed. Saved and previewed plans selected the appropriate skill once, kept one MCP operator, and rejected a model option outside Blender without writing a record. Temporary records verified checklist placement, link targets and safe resumption. Generic and unrelated plans retained their prior behavior.

**Independent review** — The verification engineer confirmed that a landmark shown only in close-up lacks evidence for route visibility and final review. A better hook with a displaced grip needs rework. Measured fixture errors changed from 10% to 2% and from 0% to 5% of calibrated height respectively. Invalid coordinates failed and existing overlays remained intact.

**Limits and next action** — These checks used fixtures and a procedural walkthrough. No live asset, Blender scene, Unity project or numbered task changed. On the first assigned asset, set tolerances and views in its task, inspect the saved blockout before detailing finished art, then verify the reopened result independently. Unity verification awaits an assigned import.

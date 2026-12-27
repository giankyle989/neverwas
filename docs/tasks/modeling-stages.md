# Modeling stages and quality checkpoints

## Specification

Expand the [modeling procedure](../engineering/3d-modeling.md) across six milestones into the agreed 15 production stages and ten quality checkpoints. Cover references through Unity validation, including conditional work, independent review and correction dependencies. Add art direction, research, technical art and materials roles. Keep the single Blender operator and the Unity import owner. No assets, editor sessions, backlog changes or new software.

New creation and refinement plans must expose all stages and checkpoints with evidence, owner guidance and realistic parallel waves. Preserve saved work and generic plans. Reject invalid sequences, missing roles and incomplete quality results on completed model records. Walk through an early blockout, a rigged character, a modular wall and a refinement that invalidates previous evidence.

## Plan

**People** — 1 lead plus 3 parallel specialists. Procedure writer owns `docs/engineering/3d-modeling.md`. Workflow specialist owns the Blender, creation, refinement, asset review and Unity skills and seven corresponding art and integration role files. Verification engineer owns regression tests under `tools/test_*.py` and independent read-only review after integration. The lead owns the checklist, planning and validation code, planning skill, shared guidance, records and final checks.

**Skills (8)** — Lead uses `neverwas-plan` for coordination. Writers and lead use `3d-model`, `refine-model`, `neverwas-blender`, `neverwas-asset-review` and `neverwas-unity` for production and delivery boundaries. Workflow specialist and lead use `skill-creator` to maintain discoverability. Verifier uses `neverwas-evidence` to challenge unsupported passes.

**Tools (7)** — Git and PowerShell for inspection, apply_patch for changes, nw.py for planning and validation, Python unittest for isolated regressions, quick_validate.py for skill metadata and Codex app-server for discovery. The lead runs integrated checks and the verifier runs independent controls.

**Order** — Agree on stage, checkpoint and delivery identifiers first. Build procedure, role guidance, tests and harness concurrently. Compare rendered plan and saved checklist to the procedure, challenge failures and preservation in disposable fixtures, correct and recheck as needed.

## Evidence and handoff

**Delivered** — The lead and three specialists completed the planned split. The [procedure](../engineering/3d-modeling.md) and [checklist](../templates/model-checklist.md) now cover 15 stages and C01–C10. Updated the six planning, production and review skills and seven role briefs, including four new art specialists. Updated AGENTS.md, the [development guide](../engineering/development-guide.md#model-evidence), the project record, `tools/nw.py`, `tools/planning.py`, `tools/modeling.py` and `tools/test_nw.py`.

**Checks** — Both planning modes showed the full sequence. Temporary records verified safe resumption, separate asset results and rejection of incomplete delivery. Added explicit conditional stage IDs so a required rig or import cannot be omitted by excluding both the work and the checkpoint. The strict check also applies to unnumbered briefs through `python tools/nw.py check --model <id-or-slug>`. All 43 unit tests and `python tools/nw.py check` passed. All 10 project skills passed quick validation and were enabled in a fresh Codex skill listing. The harness parsed 16 agent definitions and verified the required roles. The app-server listing exposed skills only, so the four new roles were checked through their files and planner output.

**Independent review** — The verifier exercised a blockout, rigged Unity character, modular wall and correction with disposable evidence. Incomplete or stale results stayed open in drafts and failed completion. Review identified two planning ambiguities. The revised previews now place original research before construction and keep blockout review conditional for a narrow correction. The verifier rechecked both previews and the lead reran the suite.

**Limits and next action** — No change to the numbered backlog, assets or MCP settings. Neither Blender nor Unity ran. The checks validate the declared scope and entries. On the first assigned model, compare real views, measurements and revisions independently at each applicable checkpoint. Record an actual import only when Unity exists.

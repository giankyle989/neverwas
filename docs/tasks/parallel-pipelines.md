# Parallel scenario and modeling pipelines

## Specification

Extend [scenario creation](../design/scenario-creation.md) to 22 stages and eight independently reviewed checkpoints. Keep numbered tasks and T01–T14. 0.1 covers G01 S01–02 and G02 S03–05, 0.2 covers G04 S09–11 on provisional roles, 0.3 covers G03 S06–08 and reconciles the sketch. 0.4 covers G05 S12–15 and G06 S16–18 with an early S19 feasibility check. Review G07 S19–20 at 7.3 and G08 S21–22 at 8.4. Preserve the open 0.1 plan and leave progress unchanged.

Split both workflows into focused reusable skills, with explicit dependencies, assigned owners, handoffs and independent checks. Plan only applicable work in waves of up to three specialists, two for small work. Keep a single chapter writer, Blender operator and Unity integration owner per shared target. Preserve the 15 modeling stages, 10 checks and safe resumption. The harness generates plans for the lead to dispatch. No live asset, game, participant or research work.

Verify the new procedure, worksheet, roles, skills, numbered and custom planning, scoped model work and strict evidence rules. Reproduce the old generic mixed assignment and test a combined layout and rehearsal revision with no history work. Reject missing evidence, invalid scopes and broken routing. Exercise a blockout and a correction with downstream checks. Confirm ordinary planning and existing files remain safe.

## Plan

One lead owns tools production code, agents, the scenario coordinator, project documentation, task records and integration. Four specialists in two waves, at most three concurrent.

- `project_writer` owns docs/design/scenario-creation.md and docs/templates/prototype-worksheet.md.
- `scenario skills writer` owns the 16 new scenario-* skills only.
- `modeling skills writer` owns the modeling coordinators, focused model-* skills and docs/engineering/3d-modeling.md. No live Blender access.
- `verification_engineer` owns tests in tools after a slot opens. Challenge the integrated changes and repeat failures after fixes.

Nine skills. The lead uses neverwas-plan and neverwas-evidence for coordination and proof. Writers use skill-creator, neverwas-scenario, 3d-model, refine-model, neverwas-blender and neverwas-asset-review for decomposition, plus neverwas-playtest for observation boundaries. Six tools. Git for baseline, PowerShell for local inspection, apply_patch for edits, nw.py for previews and checks, unittest for regression fixtures, quick_validate.py for skill validation.

Agree IDs and paths before dispatch. First three work concurrently with lead coding. Then test actual previews, malformed records and preserved controls, review integrated files and rerun checks. Lead records limits and handoff.

## Evidence and handoff

**Delivered** · One lead and four specialists across two waves as planned. The writer updated the [procedure](../design/scenario-creation.md) and [worksheet](../templates/prototype-worksheet.md). Two workers created 16 [scenario skills](../../.agents/skills/neverwas-scenario/SKILL.md) and 20 [modeling skills](../engineering/3d-modeling.md#parallel-handoffs) with short coordinating skills. The lead updated agent briefs, guidance, the open 0.1 plan and the planner in `tools/workflows.py`, `planning.py`, `scenario.py`, `modeling.py` and `nw.py`. The verification engineer owned `tools/test_nw.py` and independent review. Git showed an untracked tree, so integration included direct inspection of new files.

**Behavior** · The old mixed district and rehearsal brief selected generic historical work. G04 plus G06 now schedules the walk, timeline, knowledge, missing-meeting checks and rehearsals without web research. The planner names the stage inputs and deliverables, budgets two or three simultaneous specialists and preserves existing records. Creation defaults to a finished source. Refinement without affected stages stops at diagnosis. The lead dispatches the proposed waves and reviews actual evidence.

**Checks and fixes** · `python tools/nw.py check` and all 59 unittest cases passed. The verifier exercised 510 scenario and 118 model previews and rechecked two corrections. A numbered inspection now retains its Blender assignments without granting editor access to reviewers. Small override waves no longer duplicate a reviewer. Resuming 0.1 preserved the saved plan. Its strict check exited 1 for missing G01 evidence, as intended. All 46 skills passed quick_validate.py. An additional seventh tool, the Codex app-server skills list, confirmed all 46 enabled on a fresh discovery pass.

**Limits and next action** · The checks verify assignments and evidence structure. No live Blender or Unity operation, historical selection or participant test ran. All 35 numbered items remain open. Begin [0.1](./0.1.md) with G01 pitches and emotional direction, then G02 historical review.

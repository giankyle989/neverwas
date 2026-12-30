# NEVERWAS

A first-person historical mystery about learning enough in one lifetime to change the next.

**First playable goal** · A stranger can recognize a danger, change someone’s fate, see why it happened, and choose whether to live through the day again.

## Play the Windows prototype

Open `Neverwas.exe` in the extracted `Builds/Play-0.1.1/` folder on the development PC. See the [controls](./docs/playtesting/controls.txt). The archive and extracted player are local outputs. For a fresh checkout follow the [Unity build instructions](./docs/engineering/development-guide.md).

## Start here

Open the **[project roadmap](./docs/planning/roadmap.md)** to find the current phase, the next deliverable, and the path from prototype to release and support.

Run these from the repository root with Python 3.11+ and Git. The harness uses the Python standard library. It works before a Unity project exists.

```powershell
python tools/nw.py status
python tools/nw.py check
```

If Windows resolves Python to the Store alias, run `.\tools\nw.ps1 doctor` and use `.\tools\nw.ps1` in place of `python tools/nw.py`. Set `NW_PYTHON` to select an installed interpreter. Add `--require unity`, `--require blender` or `--require uvx` when needed. The probe opens no editors.

`status` includes an active project pointer when the latest record identifies one. Use `status --task KEY` for a specific task or `context KEY` for a bounded brief. The default also shows the first unfinished [Phase 1 task](./docs/planning/prototype-plan.md#5-build-backlog) and the five archived Titanic delivery records. Filter with `--phase 2` for that archive. Use the [roadmap instructions](./docs/planning/roadmap.md#pick-up-work) to plan Before Midnight by brief or resume Phase 1 by number. Use `python tools/nw.py dashboard --html` for a local snapshot. The [workflow guide](./docs/engineering/workflow.md) covers staffing, measurements, visual regression and fresh handoffs. A direct user request can take priority over backlog order.

| Question | Start here |
| --- | --- |
| What experience are we building? | [Concept v0.3](./docs/design/game-concept.md) |
| What is left for Phase 2? | [Before Midnight task list](./docs/planning/phase-2-tasks.md) and [debug menu for comparing choices](./docs/planning/phase-2-tasks.md#c--first-development-build-and-debug-menu) |
| How should NEVERWAS look, sound and feel? | [Game-wide Art Bible](./docs/design/art-bible.md) and [Before Midnight art direction](./docs/chapters/before-midnight-art.md) |
| Can the player prevent a disaster? | [Prevention and mitigation](./docs/design/game-concept.md#prevention-and-mitigation) and [how to plan the alternatives](./docs/engineering/workflow.md#planning-a-chapter) |
| How do we plan and parallelize every task? | [Working agreement](./AGENTS.md) and [planning guide](./docs/engineering/development-guide.md#plan-before-dispatch) |
| Which specialist and skill handle each stage? | [Parallel assignments](./docs/engineering/development-guide.md#parallel-pipeline-work), [scenario skills](./.agents/skills/neverwas-scenario/SKILL.md) and [modeling handoffs](./docs/engineering/3d-modeling.md#parallel-handoffs) |
| Where do I find a task’s specification and plan? | `docs/tasks/<id-or-slug>.md` · [First task](./docs/tasks/0.1.md) · [Template](./docs/templates/task-record.md) |
| How do I create or revise a scenario? | [Scenario stages and checkpoints](./docs/design/scenario-creation.md) and [review commands](./docs/engineering/development-guide.md#scenario-reviews) |
| How do I plan a cutscene? | [Phase 2 plan](./docs/planning/phase-2.md), [production stages](./docs/engineering/cutscenes.md) and [cutscene team](./docs/engineering/development-guide.md#cutscene-work) |
| How do I create or review a 3D asset? | [3D modeling procedure](./docs/engineering/3d-modeling.md) and [Blender MCP setup](./docs/engineering/development-guide.md#blender-mcp) |
| What task comes next, and how do we test it? | [Development plan](./docs/planning/prototype-plan.md) and [prototype worksheet](./docs/templates/prototype-worksheet.md) |
| Where does a change belong? | [Architecture and ownership](./docs/engineering/architecture.md) |
| How do I run checks, build, or involve a specialist? | [Development guide](./docs/engineering/development-guide.md) |
| How can I check task briefs offline? | [Opt-in worker and 20-job pilot](./docs/engineering/autonomy.md) |
| What decisions and evidence should survive a handoff? | [Project record](./docs/project-record.md) |

## How we work

Prepare one [linked Git worktree](./docs/engineering/workflow.md#task-worktrees) per new writing task. Verify its branch and root before saving the plan, and give all assigned specialists that same path.

The lead shares the objective, acceptance checks, counts and names of the subagents, skills and tools, and a focused assignment for each specialist. Use [scope-based staffing](./docs/engineering/workflow.md#staffing) and review the saved change after integration.

The lead saves the specification and plan before dispatch, then records evidence and the next action in the same file. `plan --save` creates a draft or returns the path to the existing record without overwriting edits. Use `plan` alone for a read-only preview.

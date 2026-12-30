# NEVERWAS

A first-person historical mystery about learning enough in one lifetime to change the next.

## Play the prototype

**The Last Letter** is the current visual prototype. Walk up to the postal counter, send the letter or give it back, and watch the clerk. [See the review criteria](./docs/planning/roadmap.md#visual-review).

Open `NeverwasPrototype` in Unity and play `Assets/Neverwas/Scenes/LetterRoom.unity`. Use WASD to move, mouse or arrow keys to look, **1** to dispatch, **2** to return, **R** to retry and **Esc** to pause or resume. Choices last only for this session.

The [Blender post office](./art/letter-office.md) sets the counter heights, layout and material assignments. The [character workflow](./docs/engineering/3d-modeling.md#character-creation) and [clerk source guide](./art/letter-clerk.md) cover the reusable A-pose, clothing and rig.

For development builds run the player from an empty, writable evidence directory. `-vfSmoke` saves clean and HUD views of the room, outcomes and clerk. `-vfTour` writes 360 numbered frames under `frames/` for a silent 24 fps walkthrough. `-vfBenchmark` measures 600 offscreen frames after warmup at 1280 × 720. Add `-vf1080` for 1920 × 1080. The report separates synchronized drawing cost from background update cadence. These modes write to the working directory and exit.

For a private Windows player select **Neverwas → Build Windows player**. With no `NW_BUILD` set, launch `Builds/local/Neverwas.exe` from the repository root. The Archive menu holds the independent Passage benchmark. The London and Titanic sources were removed. Their last shared revision here is `223ae24`.

## Start here

Open the **[project roadmap](./docs/planning/roadmap.md)** to find the current phase, the next deliverable, and the path from prototype to release and support.

Run these from the repository root with Python 3.11+ and Git. The harness uses the Python standard library. It works before a Unity project exists.

```powershell
python tools/nw.py status
python tools/nw.py check
```

If Windows resolves Python to the Store alias, run `.\tools\nw.ps1 doctor` and use `.\tools\nw.ps1` in place of `python tools/nw.py`. Set `NW_PYTHON` to select an installed interpreter. Add `--require unity`, `--require blender` or `--require uvx` when needed. The probe opens no editors.

Use `status` for active work, `context visual-foundation` for the prototype brief and `dashboard --html` for a local snapshot. Explicit `status --phase 1` and `status --phase 2` show historical London and Titanic records.

| Question | Start here |
| --- | --- |
| What experience are we building? | [Concept v0.3](./docs/design/game-concept.md) |
| How should NEVERWAS look, sound and feel? | [Game-wide Art Bible](./docs/design/art-bible.md) and [archived Before Midnight art direction](./docs/chapters/before-midnight-art.md) |
| Can the player prevent a disaster? | [Prevention and mitigation](./docs/design/game-concept.md#prevention-and-mitigation) and [how to plan the alternatives](./docs/engineering/workflow.md#planning-a-chapter) |
| How do we plan and parallelize every task? | [Working agreement](./AGENTS.md) and [planning guide](./docs/engineering/development-guide.md#plan-before-dispatch) |
| Which specialist and skill handle each stage? | [Parallel assignments](./docs/engineering/development-guide.md#parallel-pipeline-work), [scenario skills](./.agents/skills/neverwas-scenario/SKILL.md) and [modeling handoffs](./docs/engineering/3d-modeling.md#parallel-handoffs) |
| Where do I find a task’s specification and plan? | `docs/tasks/<id-or-slug>.md` · [First task](./docs/tasks/0.1.md) · [Template](./docs/templates/task-record.md) |
| How do I create or revise a scenario? | [Scenario stages and checkpoints](./docs/design/scenario-creation.md) and [review commands](./docs/engineering/development-guide.md#scenario-reviews) |
| How do I plan a cutscene? | [production stages](./docs/engineering/cutscenes.md) and [cutscene team](./docs/engineering/development-guide.md#cutscene-work) |
| How do I create or review a 3D asset? | [3D modeling procedure](./docs/engineering/3d-modeling.md) and [Blender MCP setup](./docs/engineering/development-guide.md#blender-mcp) |
| What task comes next, and how do we test it? | [Roadmap](./docs/planning/roadmap.md) and [prototype worksheet](./docs/templates/prototype-worksheet.md) |
| Where does a change belong? | [Architecture and ownership](./docs/engineering/architecture.md) |
| How do I run checks, build, or involve a specialist? | [Development guide](./docs/engineering/development-guide.md) |
| How can I check task briefs offline? | [Opt-in worker and 20-job pilot](./docs/engineering/autonomy.md) |
| What decisions and evidence should survive a handoff? | [Project record](./docs/project-record.md) |

## How we work

Prepare one [linked Git worktree](./docs/engineering/workflow.md#task-worktrees) per new writing task. Verify its branch and root before saving the plan, and give all assigned specialists that same path.

The lead shares the objective, acceptance checks, counts and names of the subagents, skills and tools, and a focused assignment for each specialist. Use [scope-based staffing](./docs/engineering/workflow.md#staffing) and review the saved change after integration.

The lead saves the specification and plan before dispatch, then records evidence and the next action in the same file. `plan --brief "Review the controls" --area docs --save review-controls` creates a draft or returns the path to the existing record without overwriting edits. Use `plan` alone for a read-only preview.

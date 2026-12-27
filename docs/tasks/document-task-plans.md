# Document task specifications and plans

## Specification

The lead needs to recover a task’s intended behavior, assignments, checks, and next action from the repository without access to the original conversation. Small tasks previously stayed in chat. Save one editable Markdown record per task before dispatch, including unnumbered work. Keep the [prototype backlog](../planning/prototype-plan.md#5-build-backlog) as the only completion tracker.

Acceptance requires a saved numbered plan, a saved small brief, safe reuse after manual edits, a read-only preview, and a diagnostic for a finished backlog item missing its record. A new developer should be able to pick up task 0.1 from the roadmap. Leave all 35 tasks open and the game unchanged.

## Plan

One lead owns the template, workflow docs, skills, this record, and the initial 0.1 record. Three specialists work in parallel.

- `harness_engineer` owns the planning CLI and checks in `tools/nw.py` and `tools/planning.py`.
- `verification_engineer` owns regression tests in `tools/test_nw.py`. Try repeat saves, invalid names, and missing evidence in disposable projects.
- `scope_reviewer` checks developer instructions read-only, then reviews the integrated result independently.

Two skills cover coordination (`neverwas-plan`, lead) and independent review (`neverwas-evidence`, reviewer). Four tools cover inspection and editing (Git and PowerShell, team), planning and validation (`nw.py`, lead and engineers), and regression checks (`unittest`, engineers and lead).

Agree on the template and CLI before dispatch. Integrate documentation and tool changes, exercise the commands, run repository checks and tests, then obtain a fresh review. Record corrections and repeat affected checks.

## Evidence and handoff

The original command only printed assignments. The lead saved this task manually before dispatch, then used the new command to create [0.1](./0.1.md) and the [Blender brief](./blender-mcp.md). `python tools/nw.py plan --save` returned the edited 0.1 record unchanged. No historical setting was selected.

The lead updated the [template](../templates/task-record.md), [working agreement](../../AGENTS.md), planning and evidence skills, README, roadmap, prototype plan and engineering guides. The engineers implemented and tested the CLI in their assigned files. The scope reviewer identified outdated chat-only guidance and the risk of replacing a saved plan with a fresh proposal. The lead corrected the guidance and made resumption explicit.

All 25 combined harness tests passed, including preview, create, preserve-edits, unsafe-name, empty-section and missing-record cases. The repository check passed. Completion remains 0/35. The harness checks structure and unfinished prompts. Human or agent review still assesses the quality of the evidence.

Independent review passed for the roadmap link, saved 0.1 plan, repeat-save behavior and unchanged backlog.

Next · Read the saved 0.1 plan before starting historical research.

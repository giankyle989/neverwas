# Development guide

## Plan before dispatch

Follow [AGENTS.md](../../AGENTS.md) for every project task. The lead starts with [neverwas-plan](../../.agents/skills/neverwas-plan/SKILL.md), inspects the request, working tree and [record](../project-record.md), then saves the specification and plan before dispatch. Use one [task record](../templates/task-record.md) per task, even for a small fix. The user’s requested scope takes priority.

Prepare and verify the [task worktree](./workflow.md#task-worktrees) before saving. Use the same key for preparation and planning. From that tree choose one command for the next open item, a specific numbered task, or a named brief.

```powershell
python tools/nw.py plan --save
python tools/nw.py plan 2.1 --save
python tools/nw.py plan --brief "Repair the worksheet link" --area docs --scope trivial --save repair-worksheet-link
```

The command creates `docs/tasks/<id>.md` or `docs/tasks/<slug>.md`. For a brief, choose a unique lowercase name with hyphens. Repeating the command returns the existing path without modifying the file. **Read that file first.** Compare the saved scope, decisions and next action with the current request and worktree. Update a continuing task in place. Use a new slug for unrelated work.

Omit `--save` and its optional name for a read-only preview. A preview recomputes suggestions and may differ from the saved plan. Neither command launches agents.

Maintain [current state](./workflow.md#context-and-rechecks) above the specification for new records. Keep history below the working summary. Preserve existing assignments and checklists on resume.

1. **Specification** describes the intended behavior, constraints, exclusions, and observable success and failure cases. Link the source and describe the smallest check that would expose a regression.
2. **Plan** turns the proposal into assignments. Replace the draft with the actual team, file ownership, dependencies and checks. Share the plan and record path before dispatch.
3. **Evidence and handoff** starts with what is pending. Record the observed results, corrections, review, remaining uncertainty and next action as work progresses. Update the spec and rationale if requirements change.

Use [task 0.1](../tasks/0.1.md) as a worked specification. Keep completion in the [numbered backlog](../planning/prototype-plan.md#5-build-backlog). When adding a numbered item, give it a field and failure case in `tools/planning.py`.

| Before work begins | What the lead shares |
| --- | --- |
| Goal and boundaries | Observable result, affected files, current baseline, and what should remain unchanged |
| Team | Follow [scope-based staffing](./workflow.md#staffing). Name each owner, field, permitted files or read-only scope, and deliverable. |
| Resources | Separate counts of distinct skills and tools. Name each, who needs it, and why. Count a shared tool once. Adjust the draft for the actual environment. |
| Sequence | Inputs to agree on first, independent assignments starting together, dependent work in later waves, and who owns integration |
| Acceptance | Criterion, method, failure case, required evidence and reviewer. For a trivial edit record the lead’s self-check. |

### A small task in practice

For a broken worksheet link, the saved plan can fit in three lines.

> **One lead and zero specialists.** The lead edits only the link in README.md.
>
> **One skill and two tools.** The lead uses neverwas-plan, Git and nw.py.
>
> **Done when** the target heading opens, a nearby link still works and the repository check passes. Record self-review.

### Integrate and challenge the result

The lead is responsible for actual delegation. Give each specialist one problem and a clear output. An analyst can check assumptions while an implementer writes code and a verifier designs the counterexample. For a read-only review, split by question and make every assignment read-only. No specialist delegates further. When capacity is limited, report the actual staffing and use later waves.

Reserve one writer per asset, including its metadata. Coordinate shared interfaces first. The lead retains scenes, prefabs, package changes, project settings, and final integration unless explicitly assigning exclusive ownership. Run one Unity instance against a checkout at a time.

Review evidence after integration. Except for trivial self-checks, a specialist who did not author the result checks the saved artifact, including relevant new files. Correct confirmed issues, rerun affected checks and ask for another read-only pass on the revised result. If a disagreement remains, compare both claims with the acceptance criterion. Report what remains unverified. Leave failed and blocked work open.

Before closing the task, replace all `[fill]` prompts with actual evidence. The static check requires all three sections in task files and a record without unfilled markers for each checked backlog item. The reviewer assesses the evidence itself. Link milestone decisions and unfinished handoffs from the [project record](../project-record.md). For scenario design, use sections 1–4 of the [prototype worksheet](../templates/prototype-worksheet.md) in `docs/chapters/`. Keep raw participant data in ignored `Local/`. Record architecture decisions with their alternatives, trade-offs, reversibility, and the evidence that would justify revisiting them.

Use a small diff per behavior. Inspect untracked files as well as staged and unstaged changes. When committing, keep generated output out and use an ID where available, such as `2.1 Advance scheduled events once across a time jump`. Keep unrelated changes separate.

## Parallel pipeline work

`plan` generates assignments for the lead to dispatch. Each wave names its inputs, parallel specialists, focused skills, outputs and handoff. The skill list counts distinct skills across the plan. Give a specialist only their row, the shared brief, revision and relevant acceptance checks. The lead supplies any missing inputs or postpones dependent work until they exist. For a small task use `--small` to limit each wave to two concurrent specialists. Otherwise use up to three. Reuse a specialist for the same role across waves.

1. Agree on the starting revision. Identify assumptions that can be explored concurrently and results needed before anyone can proceed.
2. Dispatch the independent assignments together. Reviewers can prepare counterexamples while the writer or operator works. Only the assigned owner changes the chapter, Blender source or Unity scene.
3. Collect each output with its input revision, evidence, failures, uncertainties and next dependency. The writer reconciles conflicting drafts. The reviewer checks the integrated revision before dependent work uses it. The lead records actual owners, tools, deviations and results in the task.
4. On a correction, rerun affected stages and one protected case. If the scope changes, preview again without `--save` and update the existing plan and checklist in place. Keep earlier results tied to their revision.

## Cutscene work

Use [neverwas-cutscene](../../.agents/skills/neverwas-cutscene/SKILL.md) for a sequence, animatic, transition or review. Preview a brief below. Add `--save phase-2-aftermath` for a new writing task. Copy the relevant [brief fields](../templates/cutscene-brief.md) into that task record.

```powershell
python tools/nw.py plan --brief "Compare two aftermaths in the selected Phase 2 chapter" --area cutscene
```

The planner proposes editorial work. The [director](../../.codex/agents/cutscene_director.toml) owns the brief and edit decisions, the [cinematic artist](../../.codex/agents/cinematic_artist.toml) owns assigned boards and shot timing, and the [reviewer](../../.codex/agents/cutscene_reviewer.toml) tests the comparison independently. With `--small` the director also supplies shot notes. The lead owns the task record. Review the shared revision at each [production handoff](./cutscenes.md#production-stages).

For implementation, add the Unity integrator as sole scene and package owner. Assign asset work through the modeling process when needed. Pair the operator with independent review of captions, continuity and state. Run editor and player checks in sequence. A paper review covers only the design.

## Scenario reviews

Follow the [22 stages and eight checkpoints](../design/scenario-creation.md#quality-checkpoints). Use the [scenario skill index](../../.agents/skills/neverwas-scenario/SKILL.md) to find the assigned instructions. The planner includes G01–G02 for 0.1, G04 for 0.2, G03 for 0.3, G05–G06 for 0.4, G07 for 7.3 and G08 for 8.4. At 0.2 use provisional roles and at 0.3 recheck the sketch with the named cast. Estimate costs at 0.4. Check actual production evidence at 7.3.

For an unnumbered paper design, `--area scenario` defaults to G01–G06. Select specific reviews G01–G08 with one `--scenario` per checkpoint. Use `--area layout` for G04 or `--area rehearsal` for G06. In a revision, include G05 if the inferred action or clues change. Trace the fallback clue through the remaining travel and preparation time before accepting the route.

```powershell
python tools/nw.py plan 0.1 --save
python tools/nw.py plan --brief "Move the meeting and recheck the walk and deadlines" --area scenario --scenario G04 --scenario G06 --save meeting-time
```

For each affected row link the [evidence for what can change](../design/scenario-creation.md#what-can-change). A claim that the event is fixed needs a reason. For prevention, include the last effective action and what the player can still do if it fails. Report any timing that remains a prediction.

Keep the generated **Scenario review** table under **Evidence and handoff**. Record the independent reviewer and a reference to evidence for every stage in the group. Keep raw observations local. When resuming an older six-checkpoint record, match the work by subject using the new procedure, update the declaration and rows together and mark uncovered work unverified. Older IDs have changed meaning.

Run `python tools/nw.py check` during work. Before closing a review, run the strict check with the saved ID or slug.

```powershell
python tools/nw.py check --scenario 0.1
```

**Unverified** and **Rework** keep the review open. Each row needs **Pass**, a reviewer and evidence to close. The same rules apply when marking the numbered task complete. The tool checks the record’s structure. The reviewer checks the historical claim, rehearsal, build or observations behind it.

## Blender MCP

Use the [3D modeling procedure](./3d-modeling.md) for every new or revised model. Choose [3d-model](../../.agents/skills/3d-model/SKILL.md) for creation or [refine-model](../../.agents/skills/refine-model/SKILL.md) for a correction. Plain `--area blender` covers inspection or export. A simple Unity blockout can still use primitives.

```powershell
python tools/nw.py plan --brief "Block out the district landmark" --area blender --model create --delivery blockout --save district-landmark
python tools/nw.py plan --brief "Restore the landmark silhouette from the alley" --area blender --model refine --stage 05 --stage 06 --small --save landmark-silhouette
python tools/nw.py plan 1.3 --area blender --model create --delivery unity --stage 09 --save
```

Both model options show 15 stages grouped under 10 checkpoints and add the [quality checklist](../templates/model-checklist.md) to a new task's evidence section. The planner preserves existing records. When resuming older work, keep the ID, transfer previous findings to matching rows and leave missing evidence unverified. Name any additional tools used for references, measurements or renders in the plan.

Creation defaults to `--delivery source`. Choose `blockout` or `unity` when appropriate. Refinement uses `--delivery refinement`. Without affected IDs a refinement plan covers diagnosis only. Once diagnosed, repeat `--stage` for each affected stage and dependent check. Copy the new assignments and scope into the saved record before changes. The planner always includes stage 14 in delivery requirements.

The [Blender specialist](../../.codex/agents/blender_specialist.toml) uses [neverwas-blender](../../.agents/skills/neverwas-blender/SKILL.md) as the sole MCP operator. The [asset reviewer](../../.codex/agents/asset_reviewer.toml) uses [neverwas-asset-review](../../.agents/skills/neverwas-asset-review/SKILL.md) to evaluate saved evidence independently. Follow [parallel handoffs](./3d-modeling.md#parallel-handoffs) for advisory work, C02 review and any assigned Unity import.

### Model evidence

Before dispatch, choose a delivery and declare additional work for each asset. For a finished rigged Blender character with a high-detail sculpt, UVs and baked maps, set `Delivery: source` and `Additional stages: 07 09 10 12`. For a blockout with an assigned Unity import use `Delivery: blockout` and `Additional stages: 15`. The [procedure](./3d-modeling.md#quality-checkpoints) defines the minimum checks and evidence.

During work run `python tools/nw.py check`. This allows open checks in drafts. Before closing a saved modeling task, use its actual ID or slug.

```powershell
python tools/nw.py check --model district-landmark
```

This checks every model in the record. Required stages need a pass. Other stages need a pass or a justified exclusion. A checkpoint needs a pass when any stage in its group applies. Resolve any **Rework** or **Unverified** items before claiming delivery. The same checks apply to checklists in completed numbered tasks. The validator checks the entries. The reviewer verifies the actual captures, measurements, exclusions and revision identity.

### Connect a session

For Before Midnight VQ3–6 use the [isolated Blender commands](./vq-parallel.md) throughout instead of the default connection below. Leave the active VQ2 editor and configuration untouched.

The [project configuration](../../.codex/config.toml) runs `mcp-for-blender@2.5.3` through `uvx` on `127.0.0.1:9876` with MCP telemetry disabled. This matches the installed Blender add-on protocol 19. Run `codex mcp get blender --json` to inspect registration. If a running client lacks the four tools, open a fresh project session. Registration alone cannot verify the scene.

1. Check the listener with `Get-NetTCPConnection -State Listen -LocalPort 9876 -ErrorAction SilentlyContinue`. If Blender already owns the port, verify the session before using it. Leave unrelated listeners alone.
2. When the port is free and the assignment needs Blender, the specialist can launch a clean session with the installed add-on enabled for that process. Use the installed executable path. Record the returned PID. This starts an isolated editor without saving preferences.

```powershell
$editor = 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe'
$session = Start-Process -FilePath $editor -ArgumentList '--factory-startup','--disable-autoexec','--addons','blender_mcp' -WindowStyle Hidden -PassThru
$session.Id
```

3. Wait for the listener. Call `get_addon_status` and `get_scene_info`. Confirm protocol, scene, selection and dimensions. Use this read-only query with `execute_blender_code` to confirm identity before changing anything.

```python
import bpy, os
print(os.getpid(), bpy.app.version_string, repr(bpy.data.filepath), bpy.data.is_dirty, bpy.context.scene.name)
```

4. Match the process and absolute file path to the task. An empty path is expected only for a known new session. If the file differs, unsaved edits are unexplained, or a call disconnects, inspect the state again before proceeding. Never replay a write blindly.
5. Use `look` for visual checks and scoped local Blender Python for assigned changes. Keep the bridge on loopback. The code tool can execute Python with the editor’s permissions. Avoid external scripts, downloads, preference changes and unrelated file access.

Keep editable sources under `art/blender/` and observations in `Artifacts/`. Record revision, measured bounds, pivot, camera and findings in the task. Only assigned exports and their Unity metadata belong in `NeverwasPrototype/Assets/Neverwas/Art/`. Close only a session you launched after confirming its PID and that all requested work is saved. Leave user sessions untouched.

## Game design dictionary

The [project MCP configuration](../../.codex/config.toml) connects Codex to [Hypercho](https://hypercho.com/) as `game-dictionary`. It is a development reference. Unity builds and harness checks have no network dependency on it.

For a relevant plan, count Hypercho once and assign the lookup to one specialist or the lead. Use `search_terms` with a generic phrase, then `get_term` with the returned slug. Use `list_categories` or `list_popular_terms` for discovery. Send only public vocabulary. Keep scripts, unpublished scenarios, files, and player notes local. If unavailable, use the linked dictionary pages or note what remains unverified.

| Design question | Reference | What to try in the prototype |
| --- | --- | --- |
| Can someone return without a waypoint? | [Leading Lines](https://hypercho.com/dictionary/games/leading-lines) | Frame a landmark with street edges. Check the reverse approach and an intentional wrong turn. |
| Can someone interact through a wall? | [Line of Sight](https://hypercho.com/dictionary/games/line-of-sight) | Compare a visible object at close range with the same object behind a closed door. |
| Can players infer who left? | [Environmental Storytelling](https://hypercho.com/dictionary/games/environmental-storytelling) | Change a familiar work area in the aftermath and ask an unbriefed player what happened. |
| Can the world show urgency? | [Diegetic UI](https://hypercho.com/dictionary/games/diegetic-ui) | Check whether a period-appropriate signal conveys time pressure while preserving accessible prompts. |
| Can someone locate a routine by ear? | [Spatial Audio](https://hypercho.com/dictionary/games/spatial-audio) | Place a sound at its source, then repeat with audio muted to verify another cue remains. |

Treat suggested values as hypotheses. Keep historical claims tied to historical sources, and keep time, causal rules, and accessibility under project control. When a lookup changes a decision, link the term and state what observation would justify keeping the change.

To verify the connection in a fresh trusted project session, inspect `codex mcp get game-dictionary --json` and ask Codex to call `get_term` for `leading-lines`. The first check shows configuration. The second checks live access.

## Verification by change

| Change | Minimum useful evidence |
| --- | --- |
| Docs, task list, skills, or agent definitions | `python tools/nw.py check` plus review what a reader would do next |
| Harness code | The check above and `python -m unittest discover -s tools -p "test_*.py" -v` |
| 3D model or correction | [Stage checks](./3d-modeling.md), saved views, measured results and an independent review for the delivered revision |
| Chapter content | [Scenario review](#scenario-reviews) for the assigned stages, with the working worksheet, timed traces or observations appropriate to that checkpoint |
| Timing, rules, or state | Edit Mode tests for the affected T01–T06 cases, including a fresh attempt |
| Movement, UI, or scene integration | Play Mode coverage for T07–T09 and a reproduction in the standalone build |
| Reset, persistence, accessibility, or delivery | Relevant T10–T14 checks with a disposable profile and a build ID |

Use the [full verification matrix](../planning/prototype-plan.md#6-verification) at M7. Mark an unavailable check as unrun. An editor pass cannot substitute for a standalone check or a human observation.

### Build the first Windows player from M1

1. Open `NeverwasPrototype/` with the editor in `ProjectSettings/ProjectVersion.txt`. The project started from Unity 6000.3.30f1's 3D URP template. Keep its package lock. The Input System handles movement and menus. Both input backends are enabled for IMGUI keyboard and mouse events.
2. Keep project content under `Assets/Neverwas/`. Save the entry scene at `Assets/Neverwas/Scenes/Prototype.unity`. Verify text serialization and visible metadata. Review generated package changes before accepting them.
3. In the Windows build profile select x86-64 and include the prototype as the first scene. Build to `Builds/<build-id>/Neverwas.exe`. During development, enable diagnostics only for an internal build. For a participant build disable development options and strip developer controls.
4. Launch the executable from the output folder. Verify the current milestone outside the editor. Keep every file Unity emits with the executable. Record source revision or a unique local build ID, editor version, machine, test route, and result.
5. At M7 extract the full archive into a clean folder and repeat the smoke test. Keep internal route descriptions, private records, and debug outputs out of the archive.

#### Repeat a Windows build

Use **Neverwas → Build Windows player** for `Builds/local` or run the command below from the repository root with this project closed. Choose a new output ID for each candidate. `MakePlayer.Bootstrap` was used once to create the scene. Rebuild the saved scene with `MakePlayer.Build`.

```powershell
$env:NW_BUILD = 'candidate-01'
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe'
New-Item -ItemType Directory -Force Artifacts | Out-Null
& $editor -batchmode -quit -projectPath "$PWD/NeverwasPrototype" -executeMethod MakePlayer.Build -logFile "$PWD/Artifacts/$env:NW_BUILD.log" | Out-Host
if ($LASTEXITCODE) { throw 'Check the build log' }
```

Only IDs beginning with `dev-` enable the private player checks. Run that build with `-nwcheck -nwdir <absolute-output-folder> -logFile <absolute-log>` and wait for `NW DONE`. Inspect failures and captures, then test the packaged release independently. In an internal build hold F9 for faster time or press F8 for a single extra second. Release builds omit these controls. Keep raw captures, logs, and unshipped debug information out of the participant archive. See [the session procedure](../playtesting/sessions.md) for profile isolation.

Use fresh logs under `Artifacts/` for every run. For unattended checks wait for the completion line and a clean exit. Treat exceptions, a missing completion line or any `NW FAIL` as incomplete or failed even if the player exits normally.

| Development player arguments | Evidence |
| --- | --- |
| `-batchmode -nographics -nwcheck` | Ten accelerated retries. Require `NW DONE failures=0 retries=10`. |
| `-batchmode -nographics -nwrealtime` | Baseline, rescue and baseline on the normal clock. Allow about 35 minutes. Require three matching morning snapshots, the expected wall times and `NW full days complete failures=0`. |
| `-nwwalk <route> -nwdir <absolute-output-folder>` | Run one of `baseline`, `nell`, `cart`, `tie` or `cover` in a rendered player. The last two reach both commitments. Check the saved prompts, costs, captions and decisions, then require `NW keyboard <route> failures=0` and a normal quit. Omit `-nwdir` for performance sampling. |
| `-nwprofile <guid> <pass>` | Use a new disposable GUID for the three sequential launches `first`, `replay`, `verify`. Check each `NW PROFILE` line. |

The walk rehearsal uses Unity's virtual keyboard for movement and look, and delivers IMGUI events to the game's command and dialogue handlers. It bypasses desktop focus and knows where to turn. Check actual hardware in the extracted release. Set `NEVERWAS_TIMING=1` only on a timing run to log blocks of 120 active frames and elapsed time from restart selection to the first controllable update. Compare capture-free runs at 1920 × 1080. Screenshot writes can stall the game.

### Run Unity tests

Use the open editor’s Test Runner, or close the project and use the harness once the relevant test assembly exists.

```powershell
python tools/nw.py test edit
python tools/nw.py test play
```

Each command runs one suite through [Unity Test Framework’s command line](https://docs.unity3d.com/Packages/com.unity.test-framework@1.4/manual/reference-command-line.html). The harness looks for the project’s pinned editor in the standard Windows Hub location. For another install, set `UNITY_EDITOR` to the matching executable path. Keep runs sequential. A project lock stops the command. Check the open editor before investigating stale locks.

Look under `Artifacts/` for the per-run log and XML. Missing, empty, failed, skipped, and inconclusive runs fail the check. The static `check` command verifies local Markdown links, task and QA structure, skill and agent metadata, and project layout and asset pairs when present. It also checks every numbered task’s assignments and verifies the simulation assembly declaration once simulation C# exists. It never starts Unity.

## Specialists

The lead selects focused roles for the actual problem. A named role describes an assignment. Where a client exposes only general subagents, give each the corresponding project brief directly. Review-only limits are part of the brief. See the [skills](https://developers.openai.com/codex/skills/) and [custom agent](https://developers.openai.com/codex/subagents/) guides for configuration.

| Field | Parallel assignments to draw from |
| --- | --- |
| Design | [project_writer](../../.codex/agents/project_writer.toml) owns prose. [scenario_reviewer](../../.codex/agents/scenario_reviewer.toml) tests assumptions. [level_designer](../../.codex/agents/level_designer.toml) measures routes. |
| Scenario research and story | [historical_researcher](../../.codex/agents/historical_researcher.toml) sources claims. [narrative_designer](../../.codex/agents/narrative_designer.toml) develops pitches, relationships and deductions. [dialogue_writer](../../.codex/agents/dialogue_writer.toml) drafts responses. |
| Scenario rules and feasibility | [systems_designer](../../.codex/agents/systems_designer.toml) traces the timeline and interventions. [production_planner](../../.codex/agents/production_planner.toml) estimates dependencies and scope. |
| Cutscenes | [cutscene_director](../../.codex/agents/cutscene_director.toml) owns editorial decisions. [cinematic_artist](../../.codex/agents/cinematic_artist.toml) stages shots. [cutscene_reviewer](../../.codex/agents/cutscene_reviewer.toml) independently reviews branches and return to play. |
| Art direction | [reference_researcher](../../.codex/agents/reference_researcher.toml) checks historical evidence. [art_director](../../.codex/agents/art_director.toml) compares design targets, proportions and visual hierarchy. |
| Asset production | [blender_specialist](../../.codex/agents/blender_specialist.toml) operates Blender. [technical_artist](../../.codex/agents/technical_artist.toml) checks mesh, maps, deformation and cost. [material_artist](../../.codex/agents/material_artist.toml) checks surfaces and lighting. [asset_reviewer](../../.codex/agents/asset_reviewer.toml) independently assesses evidence. |
| Implementation | [simulation_engineer](../../.codex/agents/simulation_engineer.toml) owns C# rules. [unity_integrator](../../.codex/agents/unity_integrator.toml) owns assigned adapters. [harness_engineer](../../.codex/agents/harness_engineer.toml) owns tooling. |
| Player experience | [playability_reviewer](../../.codex/agents/playability_reviewer.toml) traces deductions and consequences. [accessibility_reviewer](../../.codex/agents/accessibility_reviewer.toml) checks focus, pacing and cue alternatives. |
| Assurance | [verification_engineer](../../.codex/agents/verification_engineer.toml) tests acceptance and regression cases. [scope_reviewer](../../.codex/agents/scope_reviewer.toml) examines the final change against the requested boundaries. |

For a model needing original research, start reference research, art direction and technical planning together before construction. Once C01 passes, pair the operator with the independent reviewer and assign materials or Unity checks as appropriate. Use later waves for remaining fields. For a small correction start with the operator and reviewer. Count only assigned people, skills and tools in the saved plan.

Use [neverwas-scenario](../../.agents/skills/neverwas-scenario/SKILL.md) for historical and route design, [neverwas-unity](../../.agents/skills/neverwas-unity/SKILL.md) for implementation, and [neverwas-determinism](../../.agents/skills/neverwas-determinism/SKILL.md) to compare clocks, resets and equivalent runs. [neverwas-evidence](../../.agents/skills/neverwas-evidence/SKILL.md) checks what was actually proven. [neverwas-playtest](../../.agents/skills/neverwas-playtest/SKILL.md) covers build QA and player observations.

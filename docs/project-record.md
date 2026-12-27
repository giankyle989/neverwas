# Project record

Keep this short. Add the newest milestone result, consequential decision, or interrupted handoff first. Include the affected task, why the choice matters, evidence or uncertainty, and the next action. Keep raw participant notes in ignored `Local/`. The [development plan](./planning/prototype-plan.md#5-build-backlog) remains the task list.

## Phase 2 planning · In-engine cutscenes

The [vertical slice plan](./planning/phase-2.md) includes an opening, personal moments, disaster, branching aftermath and epilogue. Reserve cutscene production for the selected Phase 2 chapter. *What we owe* serves only as a paper example in the [workflow](./engineering/cutscenes.md). The [task record](./tasks/phase-2-cutscenes.md) tracks tooling and review. Phase 1 verification and the playtest decision remain open.

## Phase 1 · What we owe 0.1.3 · pre-playtest candidate

Use `Builds/Play-0.1.3/Neverwas.exe`. The [archive record](./tasks/7.2.md) identifies both ZIPs and the remaining desktop pass. [2.4](./tasks/2.4.md) fixed time charged before control on retry. Three full-speed days lasted 720.006, 665.003 and 720.010 seconds. The second baseline restored the original result. [6.3](./tasks/6.3.md) passed the muted keyboard and large-text rehearsals. The [matrix](./chapters/first-playable.md#verify-the-candidate) has 13 passes and T14 partial.

**Next** · With an unlocked Windows desktop and Unity closed, run `python tools/visit.py 0.1.3 --qa` for the [release checks](./tasks/7.2.md). G07 stays open. [7.3](./tasks/7.3.md) records the isolated profile launcher, unused session sheets and [facilitator instructions](./playtesting/sessions.md). No recruitment, bookings or player observations. The technical rehearsal in [5.4](./tasks/5.4.md) is complete. Recruitment awaits authorization.

## Workspace move

The [move record](./tasks/move-to-d.md) covers the new working folder at `D:\GameDev\neverwas`, the compatibility link on C and the recovery ZIP. Keep the recovery ZIP while D reports Full Repair Needed.

## Phase 1 · Playable Windows build · What we owe 0.1.1

Open `Builds/Play-0.1.1/Neverwas.exe`. The [release record](./tasks/7.2.md) identifies the local archive. [Controls](./playtesting/controls.txt) are included. Use the [build record](./chapters/first-playable.md#4-build-record--m6m8) for the measured routes, test matrix and limitations. The integrated prototype covers M1–M6. Formal verification continues in [7.1](./tasks/7.1.md).

The first extracted player missed short automated Windows key presses. Version 0.1.1 routes discrete keys through the dialogue event stream. The new build started on Enter, waited on T and opened a conversation on E. Pausing, resuming and canceling kept 08:00:33. Confirming once changed it to 08:00:43. No outcome was recorded for the user.

**Next** · Repeat [2.4](./tasks/2.4.md) at normal pace and check muted navigation, sustained input, restarts and all four outcomes on the extracted release. Do not close [G07](./tasks/7.3.md) based on development automation. No invitations or bookings have been made. The [session protocol](./playtesting/sessions.md) and [8.4 decision criteria](./tasks/8.4.md) are ready. There is no player evidence yet.

## Phase 1 · M0 · What we owe

[The working chapter](./chapters/first-playable.md) places Kit in a fictional riverside household during the Great Fire of London. [0.1](./tasks/0.1.md) compared London and Halifax. [0.2](./tasks/0.2.md) established the district. [0.3](./tasks/0.3.md) gave Nell, Will and Joan their reasons to stay. [0.4](./tasks/0.4.md) rehearsed four outcomes. The six reviews cover the paper design. At the paper checkpoint all interactions, walking times and player reactions still needed testing.

**Original M0 handoff** · Measure the rail, shortcut, sight of the freight and cart clearance in [M1](./planning/prototype-plan.md#m1--walk-the-space--3-days). The long detour reaches the cutoff exactly. An informed walk can also finish both commitments with over eight minutes left. Test the wait controls and the value of staying to see people leave before extending the clock.

## Phase 0 · Browser review and setup

The [Phase 0 review](./tasks/phase-0.md) verified setup. The [local Chrome retest](./tasks/phase-0-retest.md) reached 0, 3 and 42 rescues in browser v2. Start fresh stalled the clock until a paid action and the identity prompt persisted after gate clearance. Compare new and restarted days in T09. Keep the Unity build free of objective prompts. Travel estimates and blind player behavior still need [separate checks](./tasks/phase-0.md#questions-for-the-first-playable).

## Parallel scenario and modeling work

The [scenario procedure](./design/scenario-creation.md) now has 22 stages and eight checkpoints. Keep the existing backlog order. Use G04 for the provisional district before G03 names the cast, then repeat affected walks and knowledge checks. The [parallel pipeline record](./tasks/parallel-pipelines.md) covers the revised assignments, tests and scope. The older [scenario record](./tasks/scenario-pipeline.md) describes the original six checkpoints.

Use the [generated waves](./engineering/development-guide.md#parallel-pipeline-work) to assign focused skills. Keep one [working worksheet](./templates/prototype-worksheet.md) per chapter and one Blender operator per live target. A reviewer checks the combined revision before dependent work proceeds. [Task 0.1](./tasks/0.1.md) shows how to compare two pitches before making the historical selection.

## Blender asset work

The six milestones now contain [15 production stages and 10 quality checkpoints](./engineering/3d-modeling.md). Keep a [checklist](./templates/model-checklist.md) per asset and declare conditional work before building. The [implementation record](./tasks/modeling-stages.md) covers specialist assignments and completion checks. The [earlier workflow record](./tasks/model-skills.md) documents creation and refinement routing.

Use the [project Blender MCP connection](./engineering/development-guide.md#blender-mcp) for assigned 3D models. One specialist operates the editor while a second reviews the saved revision. See the [connection record](./tasks/blender-mcp.md) for tested versions and limits. Asset production remains separate from M0.

## Planning and parallel specialist work

**Decision** Save the specification, execution plan, and evidence together in `docs/tasks/` for every task. Use two independent specialists for small changes and three for broader work. One lead owns integration. The plan names and counts agents, skills, and tools and connects each assignment to a testable result.

**Why** Single-file tasks still have independent questions about scope and regression. One writer and one verifier can address them concurrently without conflicting edits. Revisit the split if the observed workload or available capacity changes.

**Evidence** The [workflow record](./tasks/document-task-plans.md) covers saved plans and safe resumption. Run `python tools/nw.py plan --save` to locate the next numbered record. See the [first task](./tasks/0.1.md) for an example.

## Foundation · Project harness

**Decision** Use one local Git repository for the design, tools, and eventual Unity project. Keep one numbered backlog. The harness derives current progress from it, so moving between sessions requires no separate tracker.

**Boundary** The first playable still begins with M0. The named roles, clock, and interventions in the plan are design hypotheses. Unity project generation belongs to M1.

**Verification** Run `python tools/nw.py check` and the harness tests in [Development](./engineering/development-guide.md#verification-by-change). No game or player results are implied.

**Starting point** The [scenario worksheet](./templates/prototype-worksheet.md#1-chapter-choice--m0) preserves historical uncertainty before dialogue work.

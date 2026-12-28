# Task titanic-development

## Specification

**Goal** · Plan development of the Phase 2 Titanic chapter from the first rescue experiment through a verified Windows slice

**Starting point and scope** · Expand the existing [Phase 2 plan](../planning/phase-2.md) from the [Titanic worksheet](../chapters/titanic.md). Keep the paper design, Phase 1 backlog, pending playtest decision, Unity project, assets and recruitment unchanged.

**Expected behavior** · A contributor can identify the work open now, start the first experiment after the decision, and follow dependencies, ownership, effort, cuts and evidence through a packaged chapter and player comparison.

**Acceptance** · Walk the plan from a successful Ada rescue to a one-second miss with all else held fixed. Check what happens on a full skip, failed write and replay. Trace all eight survival outcomes from four stair starts. Reconcile the estimate and distinguish proposed checks from observed results. Preserve Phase 1 isolation and the existing sequence coverage.

## Plan

**People** · One lead writes this file, the Phase 2 plan, its project record link and any needed roadmap correction. Three read-only specialists work in parallel. The production planner proposes work packages and reconciles costs. The Unity integrator traces reuse and risks to current code. The verification engineer derives counterexamples and independently reviews the integrated revision.

**Skills and tools** · Four skills. The lead uses neverwas-plan to coordinate, the verifier uses neverwas-evidence to challenge claims, the planner uses scenario-feasibility for costing and the integrator and lead use neverwas-unity for implementation boundaries. Six tools. PowerShell and Git for file inspection, collaboration for lead dispatch and review, apply_patch for lead edits, Python for arithmetic and link checks and nw.py for lead planning and checks.

**Order** · Start from the same worksheet revision P. Lead integrates findings, walks the acceptance cases, checks references, inspects the diff and new files and runs nw.py check. Recheck any corrections with the verifier before handoff.

## Evidence and handoff

**Results** · One lead and three specialists as planned. The [Phase 2 plan](../planning/phase-2.md) now describes five playable deliveries, a first controlled comparison, Unity ownership, verification and estimated costs. Corrected the [roadmap](../planning/roadmap.md) claim that only Phase 1 has an estimate and linked the plan from the [project record](../project-record.md). Preserved the existing Titanic design and sequence work.

- The production planner allocated S19 across deliveries. Python checks of row and column sums returned 142–260 person-days including 4–7 for the first comparison. The Unity integrator identified London dependencies in Day, AttemptController, ProfileStore and MakePlayer. Plan separate chapter state, scene, save and build output. Actual reuse remains untested.
- The verification engineer independently walked the integrated instructions. With Ivy and George lost, +110 to +111 changes Ada alone and removes Continue. A full skip preserves the named account. Failed writes retain the choice and suppress the letter. Replay preserves the accepted result. The reviewer and lead independently checked 32 paper combinations with 28 eligible and four retry-only, allowing for travel to Ivy and the officer.
- The first nw.py check rejected a folder link. Replaced it with a path in code formatting. The rerun, local reference and anchor checks, cost and timing arithmetic and git diff --check passed. Git reported line-ending conversion warnings. Clarified that production depends on a proceed decision.

**Decisions and next action** · Expanded the skills and tools list to reflect feasibility, Unity inspection and arithmetic. Documentation only. No editor, build or participant runs. Keep [Phase 1 release verification](./7.2.md) and the [playtest decision](./8.4.md) open. If proceeding, start [delivery 1](../planning/phase-2.md#first-experiment) with the Ada deadline test and gesture comparison. Remeasure before commissioning the rest of the chapter.

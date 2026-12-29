# Task bm-vq-worktrees

## Specification

Extend the [parallel visual workflow](../engineering/vq-parallel.md) with a Git worktree and branch per new VQ3–6 study. Keep active M2 in the primary checkout with its editor, uncommitted inputs, roadmap and shared records untouched. Prepare on demand from committed main. No automatic milestone start, migration, reset, removal or merge. Keep the master read-only and editor outputs private. A main checkout claim, wrong branch or duplicate must fail. Two linked worktrees must see the same leases and exclude overlapping renders. Verify with disposable Git repositories and a clean staged snapshot.

The creator clarified that Git worktrees are project-wide. Require one linked tree per new writing task, including numbered tasks, documentation and all specialist pipelines. Existing primary tasks may finish in place. Keep previews and checks available everywhere. Guard plan saves before writing.

## Plan

One lead and three concurrent specialists. Fresh briefs only.

- wt_git (harness_engineer) owns tools/worktrees.py for Git discovery, preparation and validation. No live worktree changes.
- wt_tests (verification_engineer) owns tools/test_vq_tree.py and tools/test_worktrees.py for disposable real Git coverage, wrong branch and contention. Recheck both study and general command paths after integration.
- wt_review (scope_reviewer) independently audits the workflow, scope and integrated safeguards read-only.
- Lead owns this task, tools/nw.py, tools/test_nw.py, tools/vq.py, tools/test_vq.py, AGENTS.md, the parallel guide, supporting instructions and local link corrections in bm-vq-parallel. Integrate the changes with the original harness in one scoped commit after verification.

Following independent review, lead also updates the general onboarding in README.md, docs/planning/roadmap.md and docs/engineering/workflow.md, the neverwas-plan skill and the generated successor brief in tools/delivery.py with tools/test_efficiency.py. Leave the M2 visual roadmap and historical records with their current owners.

Two skills. Lead uses neverwas-plan for ownership and checks. Reviewers use neverwas-evidence to challenge results. Seven tools. Lead uses Codex app for session checks and collaboration for dispatch. Everyone uses PowerShell and Git for inspection. Implementers use Python, lead and verifier use nw.py and unittest for integrated checks. Lead verifies the staged export, shared status, test results and commit scope. Defer shared project links until M2 releases them.

## Evidence and handoff

Initial state · M2 alone active alongside coordination. Only main registered. No M3–6 lease. A clean export failed nw.py check because links targeted the untracked roadmap. Keep that document with its current owner and identify it by its primary checkout path.

**Delivery** · One lead and three fresh specialists completed the assignments above. The lead continued the existing setup in D:/GameDev/neverwas on main from 34c65e3. New writing tasks use [project worktrees](../engineering/workflow.md#task-worktrees). The harness checks task ID, registered path and branch on save. A primary resume returns an existing path without writing. Visual studies use the same Git helper plus a shared ownership registry and render reservation in primary, private editor logs in each linked checkout and read-only approved references. The general roadmap and generated successor brief now direct new work to a verified tree.

**Failure and review** · The original harness accepted a primary VQ3 claim in a disposable repository. wt_tests independently verified rejection, preparation from committed HEAD despite unrelated edits, numbered and brief flows, active task protection, detached and wrong branches, redirected Git variables and cross-tree render contention. All twelve Git fixture tests passed. wt_review found missing local references in clean trees, outdated startup instructions, incomplete plan lease validation and release after a failed check. The lead corrected the guide, guard, handoff and tests. The reviewer passed all five findings after rechecking malformed leases and valid controls.

**Staged export** · A clean copy of the index passed nw.py check with 169 documents. In a disposable Git repository made from that copy, the lead prepared task/smoke-doc and vq/bm-vq03-wave, verified the documentation assignment, claimed the study with a private copy of the approved R2 input in the disposable primary, saved both plans, passed both project checks and released the study. Neither task record appeared in the disposable primary. No real project worktree, branch, editor, production model, Unity run or milestone was started. The original Blender smoke preceded the worktree change. No live linked-tree editor run is claimed.

**Final checks and limits** · All 105 tests passed with python -m unittest discover -s tools -p "test_*.py" -v. See Local/vq/worktree-final.log. Project and staged whitespace checks passed. VQ2 retained PID 51572 on 9876. The four new ports and shared render slot were free. Create worktrees on demand from committed main. The guard covers harness plan saves and VQ routing. Manual edits still depend on the assigned writer. Preserve ignored evidence and defer the shared project record link to the integration owner after M2 releases it.

# Task phase-2-cutscenes

## Specification

**Goal** · Add cutscenes to [Phase 2](../planning/previous-roadmap.md#phase-2--finish-one-chapter) and make the researched process usable through one repository skill and dedicated agents.

**Scope** · Cover the opening, personal moments, disaster, branching aftermath and epilogue from intent through playable review. Preserve the existing Phase 1 backlog, approval criteria, chapter and Unity files. No scene production or package installation here.

**Acceptance** · Trace decisions to primary production and engine sources. Show dependencies, evidence, ownership and a repeatable handoff. Walk one existing outcome through the brief, compare a contrasting outcome and a skip, and catch any false save or change in a deadline. Verify planning discovers all three roles and skill, a missing dependency fails, a small job keeps independent review and existing plans still work.

## Plan

**Complete the local repository** · The user subsequently requested all 246 remaining files. Add exactly those files on main and update this record. Keep ignored builds, caches and private data out. One lead owns the record, staging, isolated verification and local commit. Two read-only specialists work in parallel. Scope reviewer checks the additions for unwanted paths and harness engineer checks project dependencies. Use the same two skills and six tools as the initial commit. Compare staged paths to the input list, run checks from Git alone and verify the resulting tree and status. No push.

**Local commit** · Save the 17 cutscene work files on main, including this record. This repository has no earlier commits. Keep unrelated files untracked and do not push. One lead owns staging and commit. Two parallel read-only specialists check the paths (scope reviewer) and planning behavior (harness engineer). Two skills, neverwas-plan for lead coordination and neverwas-evidence for scope review. Six tools, PowerShell and Git for inspection and commit, collaboration for dispatch, apply_patch for this record, nw.py and unittest for verification. Compare the staged and committed lists against the named files, excluding game assets, builds and private data.

**Follow-up specification and plan** · The user clarified that the Phase 1 test needs no cutscene. Leave the London illustration on paper. The first production brief should use the selected Phase 2 chapter. Check for accidental prototype assignments in sample commands while preserving the general workflow and all five sequence types.

**Follow-up assignments** · One lead and two parallel specialists. Project writer edits only the sample command and slug in the development guide. Scope reviewer independently checks production references read-only and reviews the integrated edit. Lead updates the plan, project record and this record, then verifies links and preview. Two skills, neverwas-plan for the lead and neverwas-evidence for review. Five tools, Git and PowerShell for inspection, apply_patch for writers, collaboration for dispatch and nw.py for lead verification.

**People** · 1 lead and 3 parallel specialists. Lead owns this record, research synthesis, Phase 2 plan, project navigation, cutscene workflow and template, skill and agent definitions. Harness engineer owns only tools/planning.py and tools/test_nw.py for the cutscene area and regression fixtures. Production planner researches production stages, costs and handoffs read-only. Scope reviewer derives counterexamples read-only then independently exercises the integrated workflow.

**Skills (4)** · Lead uses neverwas-plan to coordinate and skill-creator to build and verify the new skill. Scope reviewer uses neverwas-evidence for proof and neverwas-cutscene for a trial once available.

**Tools (9)** · Git and PowerShell for local inspection by all, web search for lead and production planner to check primary sources, apply_patch for writers, nw.py and Python unittest for lead and harness to check plans and regressions, init_skill.py and quick_validate.py for lead to generate and validate the skill, collaboration for lead to dispatch and collect reviews.

**Order** · Research, planner tests and baseline challenge run together. Lead integrates a common revision, checks the skill, plan previews, repository and suite, then requests independent review and retests corrections. Record remaining limits and next action here.

## Evidence and handoff

**Repository completion review** · The 246 additions matched the original untracked list. Two independent reviewers checked scope and dependencies. The index contained 263 paths, excluding local outputs and participant data. An isolated checkout from the index passed repository validation and all 64 Python tests. Existing whitespace in Unity metadata was preserved. No Unity editor run or remote push.

**Local commit review** · The scope reviewer confirmed exactly 17 staged files. The harness engineer confirmed both planning previews. Repository checks and 64 tests passed in the full workspace. Git flagged six existing Markdown hard breaks, retained for formatting. This initial commit captures complete files for the cutscene work. The remaining project, including the planner entry point and its dependencies, is still untracked. A fresh checkout requires those files to run the checks.

**Follow-up complete** · One lead and two specialists as planned. The lead excluded *What we owe* from cutscene production in the plan and project record. The writer updated the guide example. The scope reviewer confirmed the first brief depends on selecting the Phase 2 chapter and all five sequence types remain. The revised preview returned three roles without saving a task. Repository checks passed. No production work or runtime changes.

**Delivery** · One lead and three specialists as planned. The production planner compared Avalanche, Guerrilla and Supermassive workflows. The lead integrated those sources and Unity and Xbox guidance into [nine stages](../engineering/cutscenes.md), a [brief](../templates/cutscene-brief.md) and [the Phase 2 plan](../planning/phase-2.md). The concept, roadmap, development guide, README, working agreement and project record point to the new scope. The [project skill](../../.agents/skills/neverwas-cutscene/SKILL.md) and [three roles](../engineering/development-guide.md#cutscene-work) cover direction, shot production and independent review. The harness engineer added the planning area and tests in `tools/planning.py` and `tools/test_nw.py`.

**Verification** · The harness engineer reproduced the missing area before implementation. Full and small previews now select three and two roles respectively, keeping the independent reviewer. Saved fixture and missing-role and missing-skill checks passed. A cutscene brief with an incompatible scenario flag was rejected. Reopening this record preserved its contents. The full suite passed 64 tests. `python tools/nw.py check` passed for 35 tasks, 14 QA cases, 110 documents, 47 skills and 24 agent definitions. Inspected new files directly because the baseline is untracked. The skill validator, prompt and agent metadata checks and new table widths passed. One extra tool, uv, supplied PyYAML in an isolated environment for validation, bringing the tool count to ten.

**Independent review** · Scope reviewer passed the integrated planning workflow and independently repeated the checks and 64 tests. In a read-only trial, the reviewer used the new skill to stage Kit with the sling tied and the cart present. They kept Nell conditional on the frozen outcome, left the sling at the workshop if she missed the walkers, restored untimed control on skip and kept a failed write at the decision without an epilogue. This agreed with [S16](../chapters/first-playable.md#g06--s16-outcome-and-aftermath-design).

**Limits and next action** · No Unity work, installed project dependencies, measured production costs or player evidence. Phase 1 stays at 27/35. After its decision, choose the chapter and test the smallest setup and payoff pair. The cuff example and duration ranges are hypotheses.

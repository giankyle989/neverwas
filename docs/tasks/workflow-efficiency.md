# Task workflow-efficiency

## Specification

**Goal** · Add non-disruptive workflow improvements for staffing, fresh handoffs, phase status, local metrics, visual checks and dashboard

**Starting point and scope** · The CLI tracks the Phase 1 backlog. [Phase 2](../planning/phase-2.md) already has its own active sessions. Preserve those sessions, builds, task records, default planning behavior, specialized reviews and generated assets. Make improvements additive for new work.

**Expected behavior** · Add scope-based staffing, phase-aware status, a dashboard, local duration and usage tracking, screenshot comparison and a read-only check that produces a compact fresh-session brief. Never launch a session or modify another task.

**Acceptance** · Exercise good and rejected cases with temporary fixtures. Check missing or stale handoff evidence, duplicate starts, incomplete usage, missing frames and protected work. Compare existing captures without running Unity. Run the harness tests, static checks and inspect the diff.

## Plan

**Ownership and order** · One lead, zero subagents as required in this side conversation. No specialist review claimed. The lead owns Python harness code, tests and workflow guidance. Inspect existing behavior, add commands and fixtures, run checks and document results. No edits to other tasks, Unity, builds or release state.

**Skills and tools** · Zero selected-environment skills. Six tools. Git for scope, PowerShell for inspection and image decoding, apply_patch for edits, Python for the CLI, unittest for fixtures and nw.py for repository checks.

## Evidence and handoff

**Results** · Added staffing options in tools/planning.py, commands in tools/nw.py and new delivery, metrics and visual modules. Updated AGENTS.md, README, the planning skill, development guide and [workflow guide](../engineering/workflow.md). The first suite run exposed 12 failures in the pre-Unity documentation fixture due to real source links in the Titanic plan. tools/test_nw.py now verifies those links against the live checkout before keeping just their labels in the temporary pre-Unity copy. Added eight tests in tools/test_efficiency.py. All 72 tests passed on the final run. The repository and whitespace checks passed with Git line-ending warnings. Self-review only.

**Controls** · A temporary copy of Greeting-80.png differed in zero of 921,600 pixels. The opposite M1c greeting changed 383,921 pixels, correctly failing exact comparison. The live M1 handoff check rejected a duplicate after M2 had a record. A fixture verified a valid brief and blocked missing confirmations, revisions, stale or failed results and an occupied editor. The dashboard correctly treated pending M2 implementation as started. Timed repository checks wrote only to ignored local measurement storage.

**Limits and next use** · Current assignments and session records were left intact. No build, Unity run, live dispatch, recruitment or player data access. Keep the new commands optional for ongoing deliveries. On a future handoff the lead verifies the actual review, matching revision and session metadata. Use real provider counts for token and cost tracking when available. No savings claimed.

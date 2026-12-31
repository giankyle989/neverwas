# Task docs-git-conventions

## Current state

**Status** · Verified locally
**Owner** · Lead on docs/git-conventions in D:/GameDev/neverwas-docs-git-conventions
**Revision** · 223ae24
**Next** · Ready for integration when authorized.
**Limits** · Commit guidance has no hook. Keep existing branch identities and VQ assignments.

## Specification

Add semantic commit and branch rules to [AGENTS.md](../../AGENTS.md). Check that a scoped docs subject and the current branch comply, a Codex trailer and codex/ prefix fail, and fixed harness names still work. No hooks or history changes. Remove task/ from new branches. Map typed slugs to type/description, numbered IDs to feat/ID and plain slugs to chore/slug. Verify old assignments and preserve VQ.

## Plan

One lead owns AGENTS.md, this record, tools/worktrees.py and tools/nw.py. Two parallel specialists update tests and docs, then a third reviews integration. Two skills (neverwas-plan for planning and workflow guidance, neverwas-evidence for tests and review) and three tools (Codex sessions for ownership, Git for branches and diff, Python for tests and nw.py). Lead runs checks and records handoff. Stop on ownership conflicts. All work in D:/GameDev/neverwas-docs-git-conventions at 223ae24 on docs/git-conventions.

verification_engineer | neverwas-evidence | tools/test_worktrees.py regression tests
project_writer | neverwas-plan | docs/engineering/workflow.md instructions only
scope_reviewer | neverwas-evidence | Read-only review of integrated change

## Evidence and handoff

Initial guidance review passed but was superseded by user direction to remove the task prefix. Renamed this assignment in place.

The CLI now creates semantic branches and reports the actual verified branch. Existing assignments remain usable. AGENTS.md requires Conventional Commits and excludes Codex attribution. A scoped docs subject conforms. Adding a Codex co-author trailer violates the written rule.

The independent reviewer passed the integrated change. All six worktree tests and seven VQ tree tests passed, including legacy resume, typed branches, rejected Codex keys and wrong-checkout refusal. The renamed checkout passed worktree verify. Git diff checks and nw.py check passed. Git required a process-local safe.directory exception for this linked path. No global setting changed. Unity was outside scope. Keep this tree pending integration.

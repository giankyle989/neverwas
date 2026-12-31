# Task docs-workflow-efficiency

## Current state

**Status** · Review complete. Local integration into main authorized.
**Owner** · Lead 01a2cb8c on docs/workflow-efficiency in D:\GameDev\neverwas-docs-workflow-efficiency
**Revision** · Guidance and record based on eb150befdbff855a1861234f658b397f4695db80
**Next** · Compare similar tasks after adoption.
**Limits** · Preserve creative quality, review gates and exact evidence. Defer shared record links during VQ2.

## Specification

**Goal** · Incorporate Ponytail and Caveman principles into local instructions without installing plugins or hooks.

**Starting point and scope** · [Workflow](../engineering/workflow.md#staffing) already sets context budgets. Add a decision to engineering plans and clarify concise technical reporting within existing records. Leave tools, templates and staffing intact.

**Expected behavior** · Engineers check existing behavior, configuration and reuse before adding code. Review unnecessary complexity. Technical returns lead with the outcome and retain reproducible evidence. Creative work and user conversations keep natural language.

**Acceptance** · Walk through a configuration fix, a tempting shortcut that breaks retry, and a failed check with a skipped consumer. Keep creative critique and independent verification intact. Inspect changed files, references, parallel docs compatibility and repository checks. Define a comparison using existing measurements.

## Plan

One lead writes and integrates AGENTS.md, .agents/skills/neverwas-plan/SKILL.md, .agents/skills/neverwas-evidence/SKILL.md and this record. One independent specialist reviews after integration. Two skills cover lead planning (neverwas-plan) and verification (neverwas-evidence). Four tools cover sessions (Codex app, lead), inspection (PowerShell and Git, both) and checks (nw.py, lead).

verification_engineer | neverwas-evidence | Independently challenge lost evidence or reduced quality against the integrated guidance and unchanged controls. Read only.

**Ownership and order** · Use the checkout and base above. Stop on ownership mismatch. Lead runs git diff --check and python tools/nw.py check, resolves findings and repeats affected checks before handoff. Commit the four reviewed files, fast-forward local main and repeat checks. Keep the worktree and leave the remote unchanged.

## Evidence and handoff

**Results** · AGENTS.md scopes simplicity to engineering and brevity to technical updates. The planning skill records reuse decisions and the evidence skill preserves reproducible findings. No plugin, hook, runtime or template changes. The role lookup returned the assigned reviewer. Git whitespace and nw.py check passed across 194 documents, 47 skills and 24 agent definitions.

**Independent review** · The verification engineer found no blockers. A configuration change that meets all criteria qualifies. A cache surviving retry fails the reset requirement. A timing failure must retain the revision, exact error and control, with skipped dialogue verification explicitly unassessed. Visual critique retains natural prose and matched views remain required. These were instruction walkthroughs only.

**Compatibility** · The first patch check against docs/active-docs at 5e30162 failed at the AGENTS.md introduction. Moving the same text under Context and staffing let all three edits pass git apply --cached --check against a temporary index at that revision. The other tree remained untouched. Git verification used a process-only safe.directory entry for this new tree because the volume lacks ownership metadata.

**Follow-up** · Use [existing usage records](../engineering/workflow.md#progress-and-measured-usage) to compare three similar engineering fixes before and after adoption, matching scope, model and staffing where possible. Compare median input and output tokens and elapsed time alongside review findings, first-pass acceptance and correction rounds from task records. Leave missing data unknown. Investigate extra rework or omitted evidence before attributing savings. No efficiency gains measured yet. The reviewer confirmed the final placement. A Windows encoding error in the handoff broke the check and role lookup. Rewrote the record in UTF-8 and reran both. Shared project record link deferred during VQ2.

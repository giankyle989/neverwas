# Task titanic-sessions

## Specification

**Goal** · Start Phase 2 in separate, sequential Titanic milestone sessions and preserve the outstanding Phase 1 evidence

**Starting point and scope** · The user requested ongoing development with a separate session for each of the [five deliveries](../planning/phase-2.md#production-order). Start local production now. Leave all Phase 1 results, outstanding decisions and user changes intact.

**Expected behavior** · Each session owns one milestone in the existing checkout. Hand off on disk after checks. Avoid simultaneous Unity writers, repeated starts, unrelated projects, publishing and participant contact. A blocked dependency stays visible.

**Acceptance** · Confirm the first development session is running against NEVERWAS. Trace who starts the next session, including when a required test fails or a successor exists. Verify documentation, unchanged backlog and separation of start authorization from player proof.

**Revision · Fresh context** · The user wants each new session to receive only the context needed for its task. Preserve the active Ada work. Require a new conversation for every future handoff. Check that no fallback imports conversation history, the compact brief identifies the correct checkout, and later milestones remain sequential.

## Plan

**Revision plan** · One lead owns only this record and the handoff correction to the active Ada lead. Two parallel read-only specialists with fresh context check scope and failure paths respectively. The verification engineer rechecks the integrated revision. Same two skills and six tools below. Verify the live instruction, review the diff and run nw.py check. No second Unity writer or premature milestone start.

**People and order** · One lead edits this record, planning/phase-2.md, planning/roadmap.md and project-record.md. Two read-only specialists work in parallel. The scope reviewer checks the new authorization against prior conditions. The verification engineer tests duplicate and failed handoffs, then checks the integrated instructions. Lead checks the diff, runs nw.py check and launches the first session. The milestone leads own their implementation records and verification separately.

**Skills and tools** · Two skills, neverwas-plan for the lead and neverwas-evidence for review. Six tools, PowerShell and Git for inspection, collaboration for parallel review, apply_patch and nw.py for lead changes and checks, and Codex app thread management for the lead to start and verify sessions.

## Milestone handoff

The user requested continued Phase 2 development with one separate session per milestone to keep implementation out of the parent conversation. Work only in `D:\GameDev\neverwas`. Use the existing working tree with its uncommitted design files. The [production order](../planning/phase-2.md#production-order) supplies the deliverables and checks. Each session is the lead for its own milestone and follows [AGENTS.md](../../AGENTS.md) including planning, parallel specialists, verification and evidence. Keep the implementation in this checkout and the results private.

| Session title | Main record under docs/tasks | Playable handoff |
| --- | --- | --- |
| NEVERWAS · Titanic 1 · Ada at the lamp | titanic-m1.md | Guide Ada, compare arrival by +110 against +111, watch and skip, explore and read all five names |
| NEVERWAS · Titanic 2 · From stair to boat | titanic-m2.md | Walk the landings, reach the deck, reunite or bring the witness, retry from the stair |
| NEVERWAS · Titanic 3 · Everyone accounted for | titanic-m3.md | All rescues, 32 combinations, save failure, replay and London isolation |
| NEVERWAS · Titanic 4 · Finished chapter | titanic-m4.md | Finish environments, characters, cues and performances with branch and skip checks |
| NEVERWAS · Titanic 5 · Private Windows candidate | titanic-m5.md | Package and verify the extracted build, record limits and prepare private playtest materials |

1. Before editing, set the working directory to `D:\GameDev\neverwas` and verify it with `git rev-parse --show-toplevel`. Confirm the session number, previous handoff and lack of another writer for this milestone. Read AGENTS.md and use only the relevant sections of the prior evidence, plan and worksheet. Create or resume the named task with nw.py and the appropriate area. Record the session identity when available. Keep any specialist task records linked from it. Start new specialists with `fork_turns="none"` and give each its own scoped brief.
2. Implement and test the milestone. Repair failures in this session. If a check is unavailable, continue all independent work, document the gap and distinguish technical evidence from human observations. An unresolved failure that prevents the next build must be fixed before advancing. On a hard blocker leave a precise recovery step in the project record. Do not mark unobserved player reactions as passed.
3. After independent review, save build paths, checks, outstanding limits and the next small test in the milestone record. Link it in the project record. Finish writing and release Unity and Blender before handing off.
4. Each finishing lead starts **only the next numbered session**. Check task records and thread metadata across project and projectless sessions for duplicates, including after any timeout. If a successor exists, report its link without launching another. Exclude only a verified inactive request explicitly superseded under the repository handoff rule below. Stop after 5. No recurring jobs, recruitment, publishing, pushes or Phase 3.

### Fresh session launch

Follow the [repository handoff rule](../../AGENTS.md#start-each-milestone-with-fresh-context). Use Codex `create_thread` with the title above and a short task brief when the project is available. If the app cannot target this checkout, use the fresh child session fallback. A projectless chat can lack access to the checkout.

Pass only the milestone number and goal, relevant file paths, immediate predecessor’s verified result and outstanding risk, first test, acceptance checks and scope limits. Example for the next handoff, replacing the bracketed items with actual evidence:

> Lead Titanic M2 in `D:\GameDev\neverwas`. Use that working directory for every command, verify the Git root and read AGENTS.md before edits. M1 delivered [build and checks]. Watch for [remaining risk]. See the handoff in docs/tasks/titanic-m1.md, delivery 2 of docs/planning/phase-2.md and the relevant stair and witness rules in docs/chapters/titanic.md. Build and verify the stair-to-deck route. Start with a missed reunion and prove the witness can still save Ada. Check full deck time and retry. Preserve London and keep work local. Follow docs/tasks/titanic-sessions.md for a fresh M3 handoff after verification.

Verify the new session started with the requested brief and correct working directory. Include its link or child session name in the outgoing summary. Leave implementation to the incoming owner.

## Evidence and handoff

**Results** · One lead and two reviewers. Updated phase-2.md, roadmap.md and project-record.md to start development independently of Phase 1 results. The scope reviewer identified stale sequencing in the worksheet, explicitly superseded in the plan. The verification engineer traced duplicate, timeout, blocking failure, sequential launch and stop cases on paper. Corrected the remaining roadmap decision wording. The Phase 1 backlog remains 27/35. nw.py check and git diff --check passed with line-ending warnings from Git.

**Initial launch** · The local app did not recognize the remote project ID. Session 1 `01a2b8b0-6349-7473-ad7a-4d5cf16c17b7` started in `D:\GameDev\neverwas` with inherited context before the revised request. Preserve its work. All subsequent launches follow the fresh session instructions above.

**Fresh context revision** · The app accepted the updated instruction for the active Ada session. Two reviewers started without parent history and identified the old fallback as the failure case. Independent recheck confirmed the revised instructions preserve checkout verification and duplicate protection even when the project is missing from the app. The repository check and git diff --check passed. M1 retains Unity ownership. The first live fresh milestone launch and its checkout access remain to be verified at the M2 handoff.

# Local workflow tools

Run from the assigned repository root. Existing milestone assignments stay in force. The harness does not start chats or change completion marks.

## Task worktrees

Every new task that writes project files gets one linked Git worktree, including a single documentation edit. Use the backlog ID for numbered work and the brief slug otherwise. All specialists for that assignment share its tree. Use the [visual study procedure](./vq-parallel.md) for Before Midnight VQ3–6. Existing tasks underway in the primary checkout can finish there. Read-only checks and plan previews need no new tree.

1. Check active sessions, the task record, `git status --short`, `python tools/nw.py status` and `python tools/nw.py worktree list`. Inspect the relevant project record and inputs. Reuse a task's verified branch and owner. If a path, branch or owner is uncertain, reconcile it before proceeding. Never force a second checkout or prune an unknown registration.
2. From primary on main, prepare a new assignment once. The harness uses committed HEAD, creates a sibling directory named `<repo>-<key>` on `task/<key>`, and checks Git registration. It refuses a conflicting path, branch or unfinished primary task record. A linked tree has its own index and files. Uncommitted assets, local configuration, ignored evidence and Unity caches stay in their original checkout. Check for required dependencies before editing. Read explicitly approved local references at their original paths. Never copy the entire dirty tree.
3. Switch to the printed root, verify it, repeat startup checks, then save the plan. The following example starts a documentation task. For numbered work use the same ID in prepare, verify and `plan 2.1 --save`, for example.

```powershell
$key = 'repair-worksheet-link'
python tools/nw.py worktree prepare $key
if ($LASTEXITCODE) { throw 'Check existing worktrees and ownership' }
Set-Location -LiteralPath "$($PWD.Path)-$key" -ErrorAction Stop
python tools/nw.py worktree verify $key
if ($LASTEXITCODE) { throw 'Unexpected task checkout' }
git status --short
git rev-parse HEAD
python tools/nw.py status
python tools/nw.py plan --brief "Repair the worksheet link" --area docs --scope trivial --save $key
```

Record the absolute root, branch, starting commit, owner and allowed files in the task. Set that working directory in every shell and specialist brief. The save guard checks the task's registered path and branch. In primary it can report an existing record, never create one. Manual edits still require the same ownership checks. On resume skip preparation and verify again. If a command times out, inspect the worktree list and status before any retry.

Use the task tree for code, evidence and checks. Worktrees do not authorize concurrent dependent milestones or additional editors. Keep one integrating owner for shared scenes, packages, settings, backlog and record updates. Run Unity sequentially and verify the editor project path. Check changes and untracked files against the starting commit, run `python tools/nw.py check` and the relevant acceptance tests. Record results, review, branch, commit if made and any ignored or uncommitted evidence paths. Preserve the tree and gallery through handoff. Only integrate authorized changes after review, one branch at a time, and rerun affected checks against the combined result. Never automatically merge, remove a worktree, delete branches or push.

## Staffing

For new work, pick the narrowest applicable scope. Retain the task record and checks. Increase staffing if a fix grows.

| Work | Plan option | Team |
| --- | --- | --- |
| Wording or link only, docs brief | `--scope trivial` | Lead writes, checks the result and records self-review |
| Isolated low-risk fix, docs, harness, world, access or dialogue brief | `--scope isolated` | Lead implements, one reviewer checks the failure case and final result |
| Small feature | `--small` | Lead and two specialists |
| Broad feature | Default | Lead and three specialists in the first wave |

Keep the existing staffing for numbered work, specialist pipelines, simulation, persistence, release verification and studies. Use the full workflow whenever a change crosses ownership boundaries or affects a player promise.

```powershell
python tools/nw.py plan --brief "Fix one link" --area docs --scope trivial
python tools/nw.py plan --brief "Correct one diagnostic" --area harness --scope isolated
```

Append `--save <slug>` after checking the proposed scope. Previous records resume unchanged.

## Planning a chapter

Preview the [scenario workflow](../design/scenario-creation.md#what-can-change) before assigning work. For a new chapter use the whole paper plan. For a revision, select every affected checkpoint.

```powershell
python tools/nw.py plan --brief "Can the accident be prevented and who can still be helped after a miss?" --area scenario
```

Save with `--save <slug>` and give each specialist the same [worksheet](../templates/prototype-worksheet.md). Compare the unaided day, partial intervention and fullest credible outcome. Record why prevention is feasible, ruled out or still uncertain. Verify a first-visit route, a useful late response and the decision to keep an imperfect outcome. Follow the [review commands](./development-guide.md#scenario-reviews) before closing.

**Example paper checks** · In these fictional pitches, keep the starting conditions identical across attempts.

| Pitch | Without help | Partial help | Fullest credible change |
| --- | --- | --- | --- |
| A loose cart rolls toward the market | The driver calls out. A porter clears the lane but the cart strikes a stall. | Too late to stop the cart, the player gets the stallholder clear. | The driver acts on a warning in time to secure the cart. The stallholder opens for business. |
| A storm reaches the coast | Some neighbours leave on their own. Others stay on the shore. | The player escorts a neighbour uphill. | The storm still arrives. A local organizer gets the exposed households to shelter in time. |

In the first case, delay the driver’s reply without delaying the action. The stall should remain intact. Then delay the action itself and check that the player can still reach the stallholder. A test that only checks whether the warning was sent would miss the difference.

## Progress and measured usage

```powershell
python tools/nw.py status --phase 2
python tools/nw.py dashboard
python tools/nw.py dashboard --html
python tools/nw.py --track titanic-m3 check
```

The Phase 1 plan still owns numbered tasks. The Phase 2 view reads the delivery table and task files. A started record, a recorded next step and a successor record describe documents. Verify completion independently. Optionally add a single line `**Delivery** · blocked`, `ready` or `verified` under the milestone's evidence heading when supported by the evidence. HTML snapshots go to unique files in ignored Artifacts.

Put `--track TASK` before any normal command to log wall time and success or failure. Use `usage TASK --tokens-in N --tokens-out N` for actual usage increments from a provider. Optional `--usd AMOUNT` and `--seconds NUMBER` can also be logged separately. Never enter cumulative totals twice or add a manually timed interval already tracked. Measurements append to ignored `Local/harness/metrics.jsonl`. Counts and amounts are supplied by the operator. The CLI has no billing or chat access. Missing fields stay unreported and partial totals cover only supplied values. Durations sum measured intervals, including overlaps.

## Windows visual regression

```powershell
python tools/nw.py visual Artifacts/baseline Artifacts/candidate --tolerance 2 --max-percent 0.1
```

Use two distinct PNG files or two flat folders with identical PNG names. Choose known good stills and match camera, viewport, lighting, branch and timing. The example allows up to 0.1% of pixels to differ by more than two levels in any BGRA channel. Defaults are exact. A missing, uniform, fully transparent, invalid or resized capture fails. The decoder uses Windows PowerShell and WPF. The tool never replaces the baseline. Review unexpected differences and check movement, audio and UI separately. Camera-only stills exclude overlays.

## Fresh handoff

Use the [session instructions](../tasks/titanic-sessions.md#milestone-handoff). For new development revisions use a short unique ID such as `m3a`. Keep the executable in `Builds/Titanic-dev-m3a/Neverwas.exe` or pass `--build Titanic-m3a` for a different matching folder. Save both reports under Artifacts. In the existing milestone record, add these lines under Evidence and handoff after checking the final revision.

```text
**Delivery** · ready
**Review** · m3a, m3a-EditMode.xml and m3a-PlayMode.xml, reviewer, result and build path
**Limits** · Remaining uncertainty in one short line
**Next** · First test for the next milestone and its unchanged control
```

After independent review, releasing all writers and editors, and checking session metadata for duplicates, run the equivalent of this example for the actual revision.

```powershell
python tools/nw.py handoff 3 m3a --reviewed --released --no-successor
```

The flags attest to checks only the lead can perform. Inspect the printed brief before starting a fresh session. Recheck duplicates after any timeout. The command checks local files, revision names, timestamps, case counts, Titanic coverage, locks and milestone order. It cannot prove the executable came from the tested source or that a remote session is idle. A failure returns a nonzero status. Correct the underlying issue before passing work onward. Older deliveries with different artifact layouts retain their documented manual procedure. M5 ends the chain.

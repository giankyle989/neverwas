# Local workflow tools

Run from the repository root. Existing milestone assignments stay in force. The tools read files and never start chats, launch builds or change completion marks.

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

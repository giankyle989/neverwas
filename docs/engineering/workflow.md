# Local workflow tools

Run from the assigned repository root. Existing milestone assignments stay in force. The harness does not start chats or change completion marks.

## Task worktrees

Every new task that writes project files gets one linked Git worktree, including a single documentation edit. Use the backlog ID for numbered work and the brief slug otherwise. All specialists for that assignment share its tree. Use the [visual study procedure](./vq-parallel.md) for Before Midnight VQ3–6. Existing tasks underway in the primary checkout can finish there. Read-only checks and plan previews need no new tree.

1. Check active sessions, the task record, `git status --short`, `python tools/nw.py status` and `python tools/nw.py worktree list`. Inspect the relevant project record and inputs. Reuse a task's verified branch and owner. If a path, branch or owner is uncertain, reconcile it before proceeding. Never force a second checkout or prune an unknown registration.
2. From primary on main, prepare a new assignment once. The harness uses committed HEAD, creates a sibling directory named `<repo>-<key>` on a new branch, and checks Git registration. It refuses a conflicting path, branch or unfinished primary task record. A linked tree has its own index and files. Uncommitted assets, local configuration, ignored evidence and Unity caches stay in their original checkout. Check for required dependencies before editing. Read explicitly approved local references at their original paths. Never copy the entire dirty tree.
3. Switch to the printed root, verify it, repeat startup checks, then save the plan. The following example starts a documentation task. For numbered work use the same ID in prepare, verify and `plan 2.1 --save`, for example.

Keep the task key unchanged in commands and directory names. For new branches the harness splits a recognized type from the description (`fix-link` becomes `fix/link` and `docs-git-conventions` becomes `docs/git-conventions`). Numbered IDs use `feat/` (`1.1` becomes `feat/1.1`). Other slugs use `chore/` (`plain` becomes `chore/plain`). Existing assignments on `task/<key>` still verify. For example, resume `task/fix-link` with `python tools/nw.py worktree verify fix-link` in its registered tree.

```powershell
$key = 'docs-repair-worksheet-link'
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

## Fresh sessions and recovery

Before handing off, save evidence on disk, release the assigned writers and editors, and check for an existing owner in the task record and session list. Recheck after a timeout. Verify the new session's Git root and ownership before edits. Outside Before Midnight visual quality, if the app cannot start a thread in this checkout, use a fresh child session here with `fork_turns="none"` for the milestone implementation. Keep the parent to coordination and verification. Record the fallback and leave any superseded approval pending. Never change permissions, use a different checkout or launch a duplicate. If blocked, record the blocker and recovery step.

An active or uncertain successor blocks a second launch. Only supersede a blocked request after verifying it has done no work and recording that it has no write assignment. A delayed session must recheck ownership on startup and stop if superseded.

After an interrupted action, check the actual branch, files, process, lease and evidence before retrying. Preserve the failed result and any unchanged control. On a second failure of the same criterion change the diagnostic method. After a third, get a focused independent diagnosis. If there is still no measurable change, reconsider the hypothesis and budget before another expensive run. Record the blocker and a recovery check if work cannot proceed. Never turn a timeout or exhausted budget into acceptance.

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

For new docs, harness, world, access or dialogue briefs, `--risk low` selects the isolated team, `medium` the small team and `high` the full team. Choose one of risk, scope or small. Use high risk for changes across owners. A reviewer needs a distinct failure to challenge. Preserve specialized staffing and existing plans. `--concurrency 1`, `2` or `3` independently caps parallel work. Split waves retain their input and final gate. On a full chapter or model pipeline `--small` caps width at two without extra reviews. For a diagnosed 05/06 model repair select `--diagnosis fit`, `silhouette` or `both` when applicable.

Use scripts for deterministic checks. Route lookups to lower effort, scoped implementation to standard effort and conflicting evidence, architecture and consequential verification to strong reasoning. These are suggestions for the lead when model selection is available. The harness neither pins models nor launches sessions.

### Context and rechecks

Use `status --task KEY` or `context KEY` before reading history. Update the five lines under **Current state** in place. Record status, owner and checkout, revision, next action and limits including the failed criterion, blocker or unchanged control. Keep historical evidence below. Never treat a recorded owner as a live lease. The default status links the top project entry when explicitly active. An archive heading never reactivates an earlier assignment.

Aim for 200–400 words of current state, 100–200 per assignment and 150–300 per specialist return. `context KEY --role ROLE --wave 2 --budget 200` selects a unique Plan row. Omit wave for a unique role. A shortened excerpt, missing field or legacy record requires inspecting the relevant source before acting. Keep role, skill and assignment on one line separated by pipes under `Wave N | Input` for repeat assignments. Preserve warnings and unresolved risks. Summarize successful commands in 20 lines or less and reference detailed logs by path.

Recheck the failed unit and any consumer whose inputs changed. Compare the revision, settings and control before reusing evidence. A changed schedule can reopen route, dialogue and timing checks. A joint change can invalidate weights and exports. Keep every required delivery check. For capture batches test a representative frame first, including UI when required. Inspect cheap geometry and targeted preview angles before full renders. Keep final matched views and independent review.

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

Use `--track TASK` before a command for local execution time from script entry through command completion, including imports and parsing. Interpreter startup, log writing and parse failures are outside the measurement. Compare complete launches with an external timer. Command durations can overlap. The dashboard keeps them separate from task wall time.

Record real increments with `usage TASK`. Use `--run-id ID` unique to each increment within a task for safe replay. Keep labels short and non-sensitive. Supply any measured combination of the following.

- `--seconds` is a non-overlapping wall interval. Report its disjoint `--wait-seconds` and `--human-seconds` portions, including explicit zeros, to derive active time.
- `--tokens-in` and `--tokens-out` go together. `--cached-in` is part of input. Supply actual `--agents`, `--model`, `--effort`, `--milestone`, `--category` and provider `--usd` when available. No prompt, command arguments or automatic billing access.
- `--outcome accepted`, `rework` or `blocked` records a review decision. This never marks a backlog item complete. The latest decision determines acceptance. First-pass counts accepted tasks with no earlier rework or block among reviewed tasks.

Use `dashboard --all-worktrees --group-by category` to compare registered local checkouts. Other groupings are task, milestone, model and effort. Labels can be mixed within a task. Data stays in ignored `Local/harness/metrics.jsonl` per checkout. Repeated IDs must agree. Missing amounts remain unknown. USD per accepted task includes unfinished spend and requires complete reported spend on every measured usage increment, including time-only entries. Enter each increment once with all known values. Commands and decision-only rows are separate.

For process changes compare equivalent tasks at the same quality gates before and after. Record elapsed time, human repair, first-pass results, launches, cost coverage and regressions. Retire redundant rules only after replaying the failure they protected against. Do not infer savings from assignment counts.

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

The flags attest to checks only the lead can perform. Inspect the printed brief before starting a fresh session. Recheck duplicates after any timeout. The command checks local files, revision names, timestamps, distinct test identities, declared mode and revision when present, case counts, Titanic coverage, locks and milestone order. It cannot prove the executable came from the tested source or that a remote session is idle. A failure returns a nonzero status. Correct the underlying issue before passing work onward. Older deliveries with different artifact layouts retain their documented manual procedure. M5 ends the chain.

## Specialist requirements

For new Titanic work see the [fresh handoff](#fresh-handoff) for timed checks, captured frames and fresh handoff validation. Keep milestone sessions sequential outside the visual source exception and context limited to the task.

For every Passage performance build, opening `Passage.exe` must run the [automatic test](../tasks/passage-auto.md) without key presses and produce one `data.csv` for the user to send. Keep manual controls available. Update the build identifier and stage descriptions with each release. Verify the extracted package and check that an interrupted run cannot publish partial results.

- For every chapter, ask [what the player can prevent](../design/game-concept.md#prevention-and-mitigation). Offer prevention where credible. Explain any fixed hazard and identify which losses can still be avoided. Compare the unaided day, partial help and fullest credible intervention. Keep a useful response playable after a missed chance.
- For chapter work follow [scenario creation](../design/scenario-creation.md) with [neverwas-scenario](../../.agents/skills/neverwas-scenario/SKILL.md). Keep the working design in the chapter worksheet. For [checkpoint tasks](../engineering/development-guide.md#scenario-reviews), record independent review in the task file and run `python tools/nw.py check --scenario <id-or-slug>` before closing.
- For cutscenes use `--area cutscene` and [neverwas-cutscene](../../.agents/skills/neverwas-cutscene/SKILL.md). Follow the [production stages](../engineering/cutscenes.md) through the requested delivery. Keep changes to chapter rules with the scenario team. Compare watching and skipping from the same state.
- For navigation, interaction, visual or sound cues, consult the [Hypercho dictionary workflow](../engineering/development-guide.md#game-design-dictionary) when it helps answer a concrete design question. Use generic public terms only. Verify the proposed behavior in NEVERWAS.
- For new models use `--area blender --model create` and [3d-model](../../.agents/skills/3d-model/SKILL.md). For corrections use `--area blender --model refine` and [refine-model](../../.agents/skills/refine-model/SKILL.md). Use plain `--area blender` for inspection or export.
- Follow the [15 modeling stages and 10 checkpoints](../engineering/3d-modeling.md). Set delivery and additional stages before dispatch. Keep one [checklist](../templates/model-checklist.md) per model in the record. Independently review the blockout before detailing and the reopened result at delivery. Run `python tools/nw.py check --model <id-or-slug>` before reporting completion.
- Assign one `blender_specialist` to operate [Blender MCP](../engineering/development-guide.md#blender-mcp) and one `asset_reviewer` to check saved evidence independently. Verify the target scene before editing. The Unity integrator owns import settings and scene integration.

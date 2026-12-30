# Run an approved local objective

Use the worker to check task briefs and compile a draft for review. It is opt-in. The [task worktree, staffing and review rules](./workflow.md) still apply. Live model use and eight hours of unattended operation remain unqualified.

## Try the offline pilot

From the assigned checkout root, confirm branch, owner and scope. Review the [objective](../templates/autonomy-pilot.json) before submitting it. It reads 16 historical briefs, checks each task path and goal text, then assembles four reports. No model calls or spend. The excerpts can omit fields and show unconfirmed status. Read the source record before acting.

```powershell
python tools/nw.py autonomy start docs/templates/autonomy-pilot.json
python tools/nw.py autonomy status autonomy-pilot
python tools/nw.py autonomy worker autonomy-pilot --concurrency 2
python tools/nw.py autonomy events autonomy-pilot
python tools/nw.py autonomy analyze autonomy-pilot
python tools/nw.py autonomy bundle autonomy-pilot
```

`start` records the approved inputs and queues work only. Expect 20 pending jobs on first submission. Check each response before continuing. A clean worker run returns `succeeded`, 20 successful jobs and zero agent calls. The worker creates the bundle. `bundle` verifies it again or creates it after manual steps. Inspect the returned path under ignored `Local/autonomy/`. Compare `manifest.json` with the job files and read the chapter, interface, performance and delivery sections in `report.txt`. Keep the digests with your review evidence.

Keep drafts and `state.sqlite3` private. Check excerpts for sensitive material. Adopt only reviewed text through the normal writing and verification process. No automatic source integration, publication, playability verdict or creative approval.

## Approve a new objective

Review the exact JSON, checkout revision, inputs, output criteria, resource use and retry allowance with the owner. Submission records that choice locally. It cannot authenticate a reviewer. Identical resubmission preserves prior work. For a fresh run or changed inputs, use a new approved ID in a copy under `Local/`.

- Supply `id`, `goal`, 1–128 `jobs` and optional `limits` in at most 256 KiB of UTF-8 JSON. Run and job IDs use up to 64 ASCII letters, digits, underscores or hyphens, beginning with a letter or digit.
- Each job needs a unique `id` and `kind`. Use `context` with `task` for a 400-word soft budget, `check` for the repository check, or `report` to concatenate verified direct `deps` in order. Keep dependencies acyclic. Use matching `resources` names to serialize competing jobs within this checkout.
- Set `requires` and `forbids` to lists of literal, case-sensitive text fragments. Output must be nonempty UTF-8 text within 64 KiB. Verification binds the objective, Git revision, selected tool and source inputs, attempt, dependencies and text. It does not cover every file or assess meaning.
- CLI concurrency defaults to one. The objective cap, CLI cap (1–8), active claims and host headroom constrain dispatch. Optional `min_ram_mib`, `min_disk_mib`, `min_vram_mib` and `max_cpu_percent` block work if required measurements are unavailable.
- Each claim consumes one of `max_attempts` and its full `timeout` from `max_seconds`, even if interrupted or cancelled before dispatch. The pilot allows exactly 20 attempts at 30 seconds each, leaving no retry budget.
- A `draft` needs `prompt`, an explicit `model`, `NW_OPENAI_API_KEY`, a positive `max_agent_calls` and `--allow-agent` on that step or worker. Obtain permission to send the prompt and dependency text to the OpenAI Responses API over HTTPS. OpenAI [bills API use separately from ChatGPT](https://developers.openai.com/api/docs/quickstart). The adapter uses [request options](https://developers.openai.com/api/reference/resources/responses/methods/create) to disable tools, sets `store: false`, caps output at 1,024 tokens and does not retry. A missing key consumes the call reservation without launching a request. Reservations cannot guarantee total tokens or cost. Keep calls disabled when those limits apply.

## Control and recover

Use `python tools/nw.py autonomy` before each command below, replacing `RUN` with the submitted ID.

| Situation | Action |
| --- | --- |
| Supervised execution | Use `step RUN` for one ready batch or `worker RUN` for a finite loop. Avoid competing drivers. |
| Background execution | Use `worker RUN --detach` only when authorized. `launched` acknowledges startup. Check `events RUN` for worker PID and exit, then `status RUN` for jobs and budget. Investigate missing acknowledgement before any relaunch. |
| Interruption | `pause RUN` and permanent `stop RUN` prevent new claims. Jobs cancelled at the dispatch check retain their budget charges. Allow running adapters to finish. After `resume RUN` on a paused run, inspect status and remaining budget before restarting an exited worker. |
| Pressure or failure | The worker backs off three times under sustained pressure. Wait for capacity before restarting. Only eligible check or context execution failures get one automatic retry within budget. Investigate rejected output, stale evidence or exhausted limits before approving another run. |
| Uncertain attempt | Timeout or lease expiry holds the claim. Verify the worker, adapter and descendants have exited. For drafts, check provider records for the request outcome and possible charges before reconciling. Leave unresolved attempts held. With evidence use `reconcile RUN --job JOB --attempt N --confirm-exit --evidence "observed exit details"` with the exact job, attempt and real observations. This returns the matching job to pending without refunding its budget. |

## Compare schedules offline

`analyze RUN` separates observed attempts, elapsed time and rework from simulated schedules. Missing usage is unknown. Compare projections only on verified completion with unchanged inputs. The simulation reuses observed durations at different concurrency levels and omits changing host pressure and competing runs. An unavailable comparison returns a nonzero exit and a reason.

Review ranked recurring failures before approving more work. For example, if several briefs lack required text, inspect one failed excerpt alongside a passing control. Check truncation and task identity. Correct the cause and repeat the original acceptance test. Never insert required text just to pass. Projections and recommendations never change permissions or retry policy.

## Optional build evidence

For a clean Unity source tree, use `build-manifest REV --build NAME-REV` with an existing Windows player in `Builds/NAME-REV/` and distinct passing `Artifacts/REV-EditMode.xml` and `Artifacts/REV-PlayMode.xml`. Pin the returned digest separately at review. Use `build-verify REV --build NAME-REV --digest SHA256` to compare the files and commit later. Verify provenance and run the player separately.

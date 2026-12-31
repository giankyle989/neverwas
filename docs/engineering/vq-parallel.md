# Before Midnight parallel visual studies

> **Archive.** For current work use the [project roadmap](../planning/roadmap.md).

Independent source studies for visual quality milestones 2–6 can overlap. Each runs in a separate NEVERWAS sidebar chat. M2 keeps its existing primary checkout. Each new study uses its own [linked worktree](./workflow.md#task-worktrees). The existing M2 chat continues at its current checkpoint. Only its operator may touch the default Blender MCP session. Keep the archived Titanic milestones and other work sequential.

| Study | Task slug | Loopback port | Independent scope |
| --- | --- | --- | --- |
| 2 | bm-vq02-spill | 9876 | Existing supper spill team and its current editor |
| 3 | bm-vq03-wave | 9877 | Tomas, Lina, companion, table and doorway views |
| 4 | bm-vq04-station | 9878 | Steward, station, passenger list and spare menu |
| 5 | bm-vq05-crossing | 9879 | Appeal route, deck, sea, wake and lighting |
| 6 | bm-vq06-departure | 9880 | Bend, boat, davits, small group and departure gestures |

Inside the assigned worktree each lead owns only docs/tasks/SLUG.md, art/blender/SLUG/ and Artifacts/SLUG/. Include private modules, reviews, logs, caches, images and galleries in that allocation. The harness keeps leases, command locks and the render reservation in the primary Local/vq/. Each editor uses its own worktree’s Local/vq/ for temporary files and logs. No changes to shared art, configuration, project settings, packages, Unity or another study's directories. VQ2 retains its existing shared record assignment. Defer other shared handoffs, including [harness evidence](../tasks/bm-vq-parallel.md), until one integration owner can reconcile them after VQ2 releases the roadmap and project record.

Use the corrected R2 master c152325e as an immutable reference. Check the three original PNGs against its provenance manifest. New studies can work from a verified private copy, or start in an empty factory project and inspect the approved images. Never load the master as the writable scene. Follow the R2 review standard in the primary roadmap. Record provisional interfaces such as positions, scale, sightlines, lighting and which earlier assets are missing. Use local stand-ins only for layout tests. Never claim final continuity or approval from a stand-in. Resolve dependencies against accepted revisions in order before integration. Repeat affected checks and one unchanged control.

## Lead procedure

For 3–6 read current inputs in the verified primary checkout even when already in a linked worktree. The primary checkout holds `docs/planning/before-midnight-visual-milestones.md`, `docs/project-record.md`, `docs/tasks/bm-vq02-spill.md`, the current chapter art and flow in `docs/chapters/before-midnight-*.md`, the master and `Artifacts/bm-supper-thumb/14/render-provenance.json` with the three frames. Some files are uncommitted or ignored. Check for current changes such as the companion’s revolving chair. Read these inputs in place and record paths and revisions. Do not edit them or depend on a stale chapter copy.

Verify the Git root, read AGENTS.md, inspect git status, nw.py status, the project record, session list and any existing task. Compare the study number and owner across those sources. Distinct active studies are expected. Stop on an active or uncertain duplicate. Use the full sidebar thread UUID of this lead as owner for every operation, including by the specialist. Share the record path, number, slug, port and owner explicitly. Do not generate replacement IDs.

For a new assignment run the example below from primary. Substitute the matching row and owner. Prepare creates the sibling `<primary>-SLUG` on `vq/SLUG` from committed main. It starts no editor and grants no lease. If the tree already exists, check the registration, owner, branch and files before reusing it. Skip prepare on resume. Use the absolute study root in each shell and specialist brief. The claim and subsequent commands verify the registered path and branch. Each new shell needs the same variables. On resume, if the task, session and existing lease all match the same owner, skip claim and preserve the plan. Verify the current PID before using an existing editor. Stop on any ambiguous or foreign lease.

```powershell
$n = 3
$slug = 'bm-vq03-wave'
$owner = '<lead sidebar thread UUID>'
$primary = git rev-parse --show-toplevel
if ($LASTEXITCODE -or (Resolve-Path -LiteralPath $primary).Path -ne $PWD.Path) { throw 'Start in the verified primary root' }
python tools/nw.py worktree list
python tools/nw.py vq status
python tools/nw.py vq prepare $n
if ($LASTEXITCODE) { throw 'Inspect worktree ownership before retrying' }
Set-Location -LiteralPath "$primary-$slug" -ErrorAction Stop
git status --short
git rev-parse --show-toplevel HEAD
git branch --show-current
python tools/nw.py status
python tools/nw.py vq claim $n --owner $owner
if ($LASTEXITCODE) { throw 'Resolve the owner or listener before planning' }
python tools/nw.py plan --brief "Before Midnight visual $n $slug" --area blender --model create --delivery source --stage 07 --vq-owner $owner --save $slug
if ($LASTEXITCODE) { throw 'Check the plan, branch and lease' }
```

Resume an existing verified assignment in place. Specify one checklist per asset, stage additions and exclusions, quantitative tolerances, staffing, skills and tools before dispatch. Preserve the six specialist waves with fresh subagents and one Blender operator per study. Require independent C02 on saved clay before detail, ordered intermediate reviews, separate artistic and technical findings on reopened C10 and full-size matching evidence. Creator feedback on earlier work can reopen affected checks.

## Blender operator

Use only the commands below on 3–6. Never use the default registered tools, change shared MCP settings or preferences, start an editor by hand or switch to a free port. The adapter runs the cached mcp-for-blender@2.5.3 through uvx offline on Windows, with loopback, protocol 19, telemetry disabled and a private editor temp and config directory. The launch script sets the assigned scene port before auto-start and on file load. If dependencies are missing, leave the assignment open and report the missing component.

Check available memory and active renders first. Stagger launches if needed. Preserve work and defer an editor when the host is under pressure. Parallel authoring does not require keeping every editor resident. Run one step at a time and inspect its result before continuing.

For a saloon study, create a local starting copy once. Verify the original digest in the primary roadmap’s approved reference. Never overwrite a previous starting copy.

```powershell
$src = Join-Path $primary 'art/blender/bm-supper-thumb/Marta-Saloon-Thumb-14.blend'
$seed = "art/blender/$slug/R2-reference.blend"
$hash = 'c152325e70d8074c9be391c81ac8487a75421ebeca02ea4e14b56cade795f90d'
if ((Get-FileHash -LiteralPath $src -Algorithm SHA256 -ErrorAction Stop).Hash -ne $hash) { throw 'R2 source mismatch' }
New-Item -ItemType Directory -Force -Path "art/blender/$slug","Artifacts/$slug" | Out-Null
if (!(Test-Path -LiteralPath $seed)) { [IO.File]::Copy((Resolve-Path $src).Path, (Join-Path $PWD $seed), $false) }
if ((Get-FileHash -LiteralPath $seed -Algorithm SHA256 -ErrorAction Stop).Hash -ne $hash) { throw 'Private copy mismatch' }
```

Launch once. Omit --file to start a factory scene. For a saved revision pass its actual path inside the assigned tree. A known owner may relaunch after clean shutdown on the same claim. Check every exit code.

```powershell
python tools/nw.py vq launch $n --owner $owner --file $seed
python tools/nw.py vq verify $n --owner $owner
python tools/nw.py vq probe $n --owner $owner
```

Confirm the printed process, path, scene, collection and dirty state against the record. Probe calls get_addon_status, get_scene_info and a read-only execute_blender_code query. Set the expected file and scene for every subsequent operation. For a factory scene omit --file and use its observed scene name. Pass --dirty only for an understood, unsaved edit by this operator. Stop on unexplained changes. Confirm the renderer and device with the inspection script below before modeling, and verify the actual device in render logs.

```powershell
$target = @('--file', $seed, '--scene', 'Supper Thumb 14')
python tools/nw.py vq look $n --owner $owner @target
python tools/nw.py vq exec $n --owner $owner @target --script "Artifacts/$slug/inspect.py"
```

Look saves a unique viewport image for inspection. Author and inspect each local operator script before exec. For example, inspect.py may print the current renderer, device and units with `print(scene.render.engine, scene.cycles.device, scene.unit_settings.system)`. The command checks ownership and the live listener, then rechecks the editor identity inside the same execute_blender_code call as the script. It supplies bpy, scene, VQ_SOURCE and VQ_ARTIFACTS (absolute Python Paths for this study) and VQ_RENDER (boolean). Save numbered .blend revisions to VQ_SOURCE and artifacts below VQ_ARTIFACTS. Preserve the seed, first assembly and detailed master. Update the expected file and scene after any change. These checks prevent accidental misrouting. Python is trusted operator code and can still write outside the assigned tree. Review every path, imported module and output before execution. No external processes from editor scripts.

## Render and release

M2 has priority. Its existing session runs independently of the new lock. Before reserving, check the M2 record and active Blender jobs, including background batches. Defer heavy work when M2 is rendering or its status is uncertain. Continue independent preparation and evidence review. Keep the same resolution and quality target. The lock serializes cooperating 3–6 render jobs. It does not schedule an existing M2 process. Wait for the slot without overwriting or removing another owner's reservation.

```powershell
Get-CimInstance Win32_Process -Filter "Name='blender.exe'" | Select-Object ProcessId,CommandLine
python tools/nw.py vq render-lock $n --owner $owner
python tools/nw.py vq exec $n --owner $owner @target --render --script "Artifacts/$slug/render.py"
```

Use --render and the reservation for every render, including calls through modules or timers. Keep render work short per request. For long jobs save a numbered source and recovery note first. Record completion in a revision-specific log. If the bridge times out, inspect the running job and evidence before retrying. Keep the reservation until the job has actually ended. Then run the unlock step. Never replay a write on timeout.

```powershell
python tools/nw.py vq render-unlock $n --owner $owner
python tools/nw.py vq probe $n --owner $owner
python tools/nw.py vq close $n --owner $owner @target
python tools/nw.py vq status $n
```

Close only a confirmed clean editor you launched. Wait for PID and listener to exit. For C10 launch again on the same claim with --file pointing at the saved candidate, repeat probe, look, critical views and controls, and verify hash and costs. Close that clean editor too. Check the final record, inspect actual images and present screenshots plus a local comparison gallery. Log the open handoff and any required comparisons. Release after the assigned work and checks end.

```powershell
python tools/nw.py check
if ($LASTEXITCODE) { throw 'Resolve the project check before release' }
python tools/nw.py check --model $slug
if ($LASTEXITCODE) { throw 'Review missing model evidence before release' }
git diff --check
if ($LASTEXITCODE) { throw 'Review the diff before release' }
python tools/nw.py vq release $n --owner $owner
```

Keep the branch, worktree and ignored galleries after release. Record the exact root and starting commit. Use plain paths for evidence outside Git. Integration and cleanup are separate decisions.

If interrupted, recheck session ownership, task evidence, vq status, process creation time and listener before resuming. A busy marker records the command PID. A pending launch may already have an editor. Inspect Local/vq/SLUG-*/blender.log and editor.pid in the linked tree and the ownership records in primary Local/vq/. Never assume a timeout released anything. A missing listener with a live process, unknown PID, stale marker or pending lease requires explicit reconciliation by the coordinating owner. Confirm all associated processes and writers have stopped before archiving only the verified stale record under Local/. Preserve logs, explain recovery in the task and repeat the claim checks. Never kill an unverified process.

## Copyable chat prompts

Send the first message only as an optional note to the **running** M2 chat. Open each other chat in the NEVERWAS project. The lead prepares and uses its own linked tree. Paste one block per chat. Each prompt authorizes only the named independent source study. The first submission should include actual inline images and a local comparison gallery. Report unfinished evidence honestly.

### M2 existing chat only

```text
Continue Before Midnight VQ2, the supper spill, in this existing M2 chat at its last verified checkpoint. Keep your current team, task bm-vq02-spill, Blender session on 9876 and output trees. Do not restart, switch ports or claim a new lease. M3–6 are isolated source studies under docs/engineering/vq-parallel.md. Keep your own shared record assignment and render priority. Preserve corrected R2, complete the enforced reviews, and show the clean return, imminent contact, all four outcomes, faces, gestures, profile, aisle and protected controls inline with a local gallery. Stop for my approval before expansion.
```

### M3 doorway wave

```text
Lead only Before Midnight Visual Quality 3, The Doorway Wave, in this fresh NEVERWAS sidebar chat at the verified primary root. Read AGENTS.md, docs/engineering/vq-parallel.md and docs/planning/before-midnight-visual-milestones.md. Check ownership and the worktree list. For a new assignment run python tools/nw.py vq prepare 3 once from primary. Use the absolute worktree printed by prepare for bm-vq03-wave on vq/bm-vq03-wave for all work and specialists. Keep primary references read-only. Claim 3 in the assigned tree using this lead chat UUID before writing and include it with --vq-owner when saving the plan. Use bm-vq03-wave and only the scoped nw.py vq Blender MCP commands on 9877. Leave M2 and port 9876 alone. Use the approved corrected R2 reference and your own files. Run the enforced specialist waves with fresh subagents, one operator and independent C02 and reopened C10 reviews. Stage Tomas waiting with hand raised, Lina’s delayed reply and the companion’s distinct silhouette. Compare table, doorway, portraits, gestures, daylight reversal and unchanged controls. Follow the render reservation and M2 priority. Run the checks, show matched full-resolution screenshots inline with a local gallery and stop for my approval. No shared integration, Unity or next milestone.
```

### M4 steward’s station

```text
Lead only Before Midnight Visual Quality 4, The Steward’s Station, in this fresh NEVERWAS sidebar chat at the verified primary root. Read AGENTS.md, docs/engineering/vq-parallel.md and docs/planning/before-midnight-visual-milestones.md. Check ownership and the worktree list. For a new assignment run python tools/nw.py vq prepare 4 once from primary. Use the absolute worktree printed by prepare for bm-vq04-station on vq/bm-vq04-station for all work and specialists. Keep primary references read-only. Claim 4 in the assigned tree using this lead chat UUID before writing and include it with --vq-owner when saving the plan. Use bm-vq04-station and only the scoped nw.py vq Blender MCP commands on 9878. Leave M2 and port 9876 alone. Use the approved corrected R2 reference and your own files. Run the enforced specialist waves with fresh subagents, one operator and independent C02 and reopened C10 reviews. Show the steward and station from both approaches, loose list, each holder, missed catch, spare menu, grasp details, clear route and unchanged controls. Follow the render reservation and M2 priority. Run the checks, show matched full-resolution screenshots inline with a local gallery and stop for my approval. No shared integration, Unity or next milestone.
```

### M5 appeal and crossing

```text
Lead only Before Midnight Visual Quality 5, The Appeal and Crossing, in this fresh NEVERWAS sidebar chat at the verified primary root. Read AGENTS.md, docs/engineering/vq-parallel.md and docs/planning/before-midnight-visual-milestones.md. Check ownership and the worktree list. For a new assignment run python tools/nw.py vq prepare 5 once from primary. Use the absolute worktree printed by prepare for bm-vq05-crossing on vq/bm-vq05-crossing for all work and specialists. Keep primary references read-only. Claim 5 in the assigned tree using this lead chat UUID before writing and include it with --vq-owner when saving the plan. Use bm-vq05-crossing and only the scoped nw.py vq Blender MCP commands on 9879. Leave M2 and port 9876 alone. Use approved corrected R2 and your own files. Run the enforced specialist waves with fresh subagents, one operator and independent C02 and reopened C10 reviews. Stage seat to desk to rail and the reverse approach. Compare early appeal, faces, calm water, wake, changed course and late action from matched cameras. Flag missing approved station or character inputs and defer dependent continuity checks. Follow render reservation and M2 priority. Run the checks, show matched full-resolution screenshots inline with a local gallery and stop for my approval. No shared integration, Unity or next milestone.
```

### M6 bend and departure

```text
Lead only Before Midnight Visual Quality 6, The Bend and Departure, in this fresh NEVERWAS sidebar chat at the verified primary root. Read AGENTS.md, docs/engineering/vq-parallel.md and docs/planning/before-midnight-visual-milestones.md. Check ownership and the worktree list. For a new assignment run python tools/nw.py vq prepare 6 once from primary. Use the absolute worktree printed by prepare for bm-vq06-departure on vq/bm-vq06-departure for all work and specialists. Keep primary references read-only. Claim 6 in the assigned tree using this lead chat UUID before writing and include it with --vq-owner when saving the plan. Use bm-vq06-departure and only the scoped nw.py vq Blender MCP commands on 9880. Leave M2 and port 9876 alone. Use approved corrected R2 and your own files. Run the enforced specialist waves with fresh subagents, one operator and independent C02 and reopened C10 reviews. Build the bend, boat, davits, ropes and a small group. Compare palm versus beckon, separation versus reunion, missed invitation versus later boarding, reverse route, lowered boat and empty rail. Show contact details and controls. Defer unapproved dependencies. Follow render reservation and M2 priority. Run the checks, show matched full-resolution screenshots inline with a local gallery and stop for my approval. No crowd expansion, shared integration, Unity or next milestone.
```

# Task titanic-m5

## Specification

**Goal** · Freeze and extract the normal Titanic M4 Windows build privately. Verify controls, rescue boundaries, replay and failure recovery, prepare private comparisons and recommend on G07 and G08. Stop after M5.

**Starting point and scope** · Session 01a2b8fc-2a8e-75f1-9751-996d50036b4e. [M4](titanic-m4.md) normal player from ebb9787 plus the uncommitted chapter. Follow [delivery 5](../planning/phase-2.md) and [session limits](titanic-sessions.md). Preserve the original, existing visits, London, backlog and unrelated workflow edits. No outreach, publishing, push or successor.

**Expected behavior** · Archive just the normal runtime and a controls card. Compare extracted bytes. Launch a new isolated visit with no test flags, skip, move at H. Separate normal input and rendered evidence from controlled comparisons on m4c. Leave blockers visible.

**Acceptance** · Map T01–14 to the revision. Contrast Ivy +210/211, officer at L, Ada witness +50 and direct +80, early +60, paired calls, all 32 nights and seven letters. Check large muted navigation, interruption, skip, ten alternating retries, missed meetings and both orders. Obstruct a disposable write, restore, accept, replay opposite and reopen the original letter. Record effort, defects, recommendation and separate G07/G08 evidence. No human conclusions from QA.

## Plan

**People and order** · One lead and five distinct specialists over two waves. Lead owns this record, archive, ignored local QA helpers, controls, player operation, integration and project record. Wave one in parallel on M4 and m4c, all read only. Production planner reconciles S19 costs and cuts. Unity integrator maps S20 walks and failure controls to input. Verification engineer independently challenges T01–14, then verifies the extraction and saved result. No editor work planned. Wave two after technical findings, with no authorized player data. Playability reviewer checks S21 eligibility and competing explanations and challenges the recommendation. Project writer owns docs/playtesting/titanic.md for the S21 protocol and S22 decision rules. Verification engineer checks the integrated evidence and delayed comparison. Lead inspects files, resolves conflicts and runs nw.py check and the scenario check. Keep the worksheet as design input.

**Skills (6)** · Lead coordinates with neverwas-plan and neverwas-scenario. Production planner uses scenario-feasibility for effort. Integrator uses neverwas-unity for control flow. QA and study specialists use neverwas-playtest for routes and eligibility and neverwas-evidence for independent review.

**Tools (7)** · PowerShell and Git for all inspection, collaboration for lead dispatch, Python for archive, hashes and local Windows automation, Windows player for lead tests, nw.py for lead planning and checks, image viewer for capture review.

## Evidence and handoff

### Candidate and method

**Freeze** · Normal Windows x64 [M4](titanic-m4.md), Unity 6000.3.30f1, Titanic scene, ebb9787 plus local chapter files. No recompile or change to saves, rules or London. `Builds/Neverwas-Titanic-M5.zip` is 37,895,028 bytes. SHA-256 `27e5b3d6725514368b7f0cd496b114ad0e27bc4d392464aab31698a57adfb1e8`. Extracted to the previously absent `Builds/Titanic-M5/`. All 167 shipped runtime files matched M4 byte for byte. The only addition was [Controls.txt](../playtesting/titanic-controls.txt). Omitted the Burst DoNotShip folder. ZIP CRC checked by `Artifacts/m5/freeze.py`. Names and SHA-256 manifest in `Artifacts/m5/freeze.json`. No probe methods in the runtime. ZIP creation took 9.48 s, 26.36 s including extraction and checks.

**Reproduce privately** · See the [facilitator procedure](../playtesting/titanic.md). Launch Neverwas.exe with a unique, unused GUID in N format in NEVERWAS_VISIT on the child. Extracting alone does not isolate saves. Only reuse an ID in the same QA replay test. Our QA logs, key timings, PNGs and scripts are local in `Artifacts/m5/`, with folder names below. Test PC i7-8700K, GTX 1060 6 GB, Direct3D 12, 1280 × 720. Normal runs used only log redirection. No project or Editor required. The harness posted commands to the player window and used Windows keyboard and relative mouse events for movement and look on a separate, temporarily active desktop. These are automated routes with known destinations.

**First divergence** · fresh and fresh2 initialized but did not own focus, so no input was issued. desk2 received Enter and Space but window messages alone did not walk. live1 moved with W from H and correctly paused on focus loss, making the harness's planned quit sequence invalid. Closed that window. Kept the test desktop active through each movement sequence and restored the original on exit. edges and later runs moved and quit normally. Other projects' editors were left alone. fresh3 recorded no Unity process before launching. Debug interface query warning 0x80004002 on D3D12, with successful display and input.

### G07 · S20 technical evidence

**Controlled reference** · Prior m4c XML, 85 Edit and 22 Play passes including 69 and 13 Titanic cases respectively. No editor rerun. Repeated the unchanged development player using `python Artifacts/m4-desktop.py m4c m5matrix` and `python Artifacts/m4-verify.py m5matrix` with a new prefix. See `Artifacts/m5matrix-play.log`, `m5matrix-evidence.json` and `m5matrix-frames/`. 64 unique comparisons, 16 Ada controls, ten resets, 63 images, zero failures. These tests can set precise states. They cannot certify the packaged executable alone.

| Checks | Observed behavior and limits |
| --- | --- |
| T01–06 | The rule suites and repeated m4c comparisons cover four stair starts × eight survivor sets × watch/skip. 56 eligible, eight retry-only. The checks cover identities, options, substitutions and seven distinct letter texts. The paired flag does not vary every preparatory insert. Timed and late runs remain distinct. George starts +220 or +221 give +300 or +301. |
| T07–08 | edges, muted, enlarged and fixed. Enter then Space gives H at 00:20. After waiting out the stair, offer Ivy at +150 or +151, confirm, skip, compare grip and miss, skip to L. Clock 01:23:30 aboard or 01:23:31 missed. E opens the officer's two orders in both. m4c hand gaps 0.066 m and 0.642 m respectively on both paths. Enter could not accept the loss. |
| T07–08 | edges relay at turn, guide from X at +80. save1 missed meeting, move left at X, start at +50, walk to red coat, invite, walk back, guide. Both returned at 01:21:50 with Ada aboard. Scripted outward W 3.27 s after a 0.32 s sidestep, S 2.43 s back through the trigger. Each leg still costs at least ten, plus ten for asking and thirty to guide. m4c +109 succeeds, +111 misses. |
| T07–08, T13 | pairs1 first door 150→210 shows helper then passenger. On deck Y at +109→139 shows closure then seat. After retry, escort Ivy, skip sleeve to X, cross +60→120 muted with large text. No old line behind the receipt. m4c logged both voice pairs in order, peak 0.395 for the stair calls and zero muted. No listening judgment. |
| T09–10 | ten alternates relay plus guide with no help, five each. R in the room, R at account, Enter to retry. All ten H images and immediate E menus show the original opportunity, no file created. Enter to sampled H image 46.09–65.67 ms (median 62.18 ms) including polling, with later samples generally slower. E succeeded after capture. This is not physical input latency. Retry is available after the account or from the end. Pause during travel resumes or quits. |
| T11–12 | save1, opposite1, reopen1, visit d312e24f06af445680535bb9104b4c33. Obstruct titanic.v1 with an empty directory in that new visit. Enter retained Ada's account and offered Retry save without a letter. Remove only that empty obstruction, retry and see the letter. Relaunch, save Ivy and George in play via the spare steward, End replay, L then Enter. Original Ada account and letter opening again, including after a third launch. Saved SHA-256 `c608a076ed2cd77a687013c2882602158ca70d69018fa198bc477aa1dadbf9c9` identical before replay, after replay and on reopen. London isolation separately covered by the [six development launches](titanic-m4.md). |
| T13–14 | Normal player with M, F2 and F3. fresh7 reached all five alive on the first attempt with neither stair success, witness, Ivy and personal relief. fresh3 secured both below, skipped the sleeve, guided Ada and interrupted Ivy after six paid seconds. Resume offered 54 and landed at +95 from +35. Reopening the account and letter retained both. |
| T13–14 | loss0 secured both downstairs, did nothing above and could not accept. Immediate retry, W, relative Windows mouse movement, pause, resume, arrow look and Q worked. Editor absence logged before loss0, fresh3, around4, fresh5, rev6 and fixed6. Both escort routes, both rail relief choices and all four stair starts exercised across runs. |

**Extracted outcome coverage** · Read across the eight adult outcomes in Ada, Ivy, George bit order (1, 2, 4). Ellis and Alf stayed alive. Compared images, decisions and stored fields. See `Artifacts/m5/audit.py` and `audit.json` for 13 checked launches. Only the save1 replay series shares an ID. A false editorAbsent field means absence was not recorded at startup.

| Adults aboard | Extracted trace | Acceptance |
| --- | --- | --- |
| None | loss0 | Retry only, no file |
| Ada | save1 | Recovered write, original after opposite replay and relaunch |
| Ivy | pairs1 | Early personal escort |
| Ada and Ivy | fresh3 | Interrupted crossing resumed |
| George | around4 | Covered rail personally |
| Ada and George | fresh5 | Spare steward |
| Ivy and George | rev6 and fixed6 | George escorted below, spare steward above |
| All three | fresh7 | Neither helped below, covered rail personally |

All seven eligible outcomes reached their letter opening across eight accepted visits with the expected saved identities. Full text and cast coverage comes from m4c. The exhaustive 4 × 8 × 2 did not run on the normal executable.

**Failed routes retained** · In doors6 the harness added 330 seconds from 141 and tried to play on deck while still at the door. In fixed6 added 340, reached X at 01:20, then found Ivy immediately. Asking George, interrupting and repeating I then completing II matched II then I before asking in rev6. Both saved George as escort. In fresh4 walking straight ahead from X hit Ada. In around4 sidestepping left before walking to L reached the officer after the call. These are navigation and script errors. No binary change.

### G07 · S19 cost and remaining defects

**Measured and estimated separately** · Local session estimates [M1](titanic-m1.md) 18 min, [M2](titanic-m2.md) 16, [M3](titanic-m3.md) 25 and [M4](titanic-m4.md) 24, about 83 elapsed minutes before this pass. These include parallel work, automation, failed captures and review. The original [142–260 person-days](../planning/phase-2.md#effort-and-scope) include 6–12 for M5, one to two engineering and five to ten QA. No defensible human labor conversion. M2 checked plans and wrote the retry rules, M3 wrote room and storage variations. M4 reported about 2 min of review, 4 solving shared capture, 6 overlapping environment, characters, performance and interface work, 4 sound and shot repairs, 8 builds, tests and review. No independent labor timers for research, writing, individual shots, VO or branches. No new historical research, art, performances or runtime implementation in M5.

**Reuse** · Shared camera, Walker, Unity figures and poses. Chapter-specific clock adapter, encounters, resets and store. Rework included contact and capture in M1, idle walk credit in M2, detours and prompts in M3, stale queues, audio and sleeves in M4. First route divergence remains H to turn. Controlled stairs 4.40 s each way, versus 20 budgeted for a leg. Controlled X to lamp and back 3.60 and 2.28 s, with minimum crowd charges intact. Signal plus personal escort 40 s versus 70 forecast. Leave those choices unchanged pending evidence of why people take them.

**Presentation** · M4 shared opening 55 s, two optional 7 s inserts, disaster 35 s, greeting 35 s and letter 50 s. Reading is separate from scene time. Reuse the distant hull, hand contact and absence poses before adding bespoke animation. A known gesture adds at least eight comparisons across four starts and both playback paths, plus two for an eligible letter. A different contact needs new layout, props, timing, caption and audio checks. No second chapter evidence for reuse. No measured player reading or search time.

**Defects and limits** · Saved title at 1280 × 720 wraps Q separately from Quit in reopen1/reopen.png. Cosmetic, also listed for the facilitator. Reflow together on a future revision, repeat fresh and saved titles at both text sizes. Figures remain stylised with synthetic English calls and mostly captioned dialogue. Repeat images vary slightly, so compare visible action, text, clock and file state separately. m5matrix sampled 910 development frames, medians 16.61–16.63 ms, p95 up to 16.85, worst 17.29, max control setup 3.300 ms. No sustained 1080p navigation benchmark or hands-on hardware and listening evaluation. Leave those outside the automated result.

### G08 · S21 and S22

**Unverified** · No participants, observed decisions, eligible counts, revision cohort or delayed returns. The [private sheet and blank log](../playtesting/titanic.md) separate spontaneous explanations from cues supplied by the account, assisted actions, forced returns, informed acceptance and voluntary retries. A new visit replays the opening, so reminders can contaminate delayed recall. Compare actual scene exposure and partial skips separately. Neither self-selection nor efficient routing demonstrates attachment.

**Recommendation** · Gather evidence. After separate authorization, observe a fresh unaided attempt through the next choice. Ask who survived, how they knew and who they sought before naming the gesture. Distinguish remembered concern from efficient travel or following a crew order. If skip hides causality, restore the cue in play and repeat the affected and unchanged paths. The smallest separate controlled comparison holds two fates and the stair start fixed and varies only Ivy +210 versus +211. Never count that prompted comparison as unaided play. No outreach, distribution, Phase 3 or successor.

### Integration and decision

**Actual staffing** · One lead and five fresh specialists as planned. Production planner reconciled S19 estimates, integrator traced interactions and cost boundaries, verification engineer challenged the matrix and independently rehashed the extraction, reviewed controls and found the Q wrap. Project writer produced the private protocol. Playability reviewer checked the actual form, eligible decisions and opening reminders. The lead integrated the first-choice clarification and the wrap note. No participant sessions took place.

**M5 effort** · About 15 minutes elapsed locally, including roughly two minutes for planning and packaging, three for desktop input and focus, eight for route, save and matrix verification with protocol work in parallel, and the balance for review and reporting. No bookings or external actions. This is automated session time.

**Final checks** · The independent verifier rechecked all 13 logged launches against the saved records and confirmed both door orders produced identical files. Corrected the visit count and CRC reference after review. Both reviewers confirmed the G08 eligibility and delayed reminder treatment. No release blocker found within automated scope. The archive audit, ordinary `python tools/nw.py check` and `git diff --check` passed with Git line-ending warnings. `python tools/nw.py check --scenario titanic-m5` stops at G08 because it requires every declared checkpoint to pass. Keep this result open until player evidence exists.

**Delivery** · ready

**Next** · Hold the original locally. No successor. Keep the [session limits](titanic-sessions.md) in force.

### Scenario review

Checkpoints: G07 G08

| Checkpoint | Stages | Status | Independent reviewer | Evidence |
| --- | --- | --- | --- | --- |
| G07 | S19 S20 | Pass | verification_engineer with production_planner and unity_integrator | M5 archive and audit, S19 cost reconciliation and S20 T01–14 above. Automated technical scope only. |
| G08 | S21 S22 | Unverified | playability_reviewer and verification_engineer | Private comparison prepared. No unaided sessions, eligible cohorts, revised build comparison or delayed observations. Gather evidence only after authorization. |

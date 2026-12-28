# Task before-midnight-countdowns

## Specification

**Goal** · Map countdowns and no-choice outcomes in Before Midnight pitch A, plan and player flow

**Starting point and scope** · Revise [G01 r4](./first-memory.md) pitch A using the [HUD study](./hud-countdown.md). Keep pitch B, clues, interventions, inquiry evidence, illustrative boat loads, Unity and the backlog unchanged. This is a proposal at G01. G02 research and production timing remain open.

**Expected behavior** · Identify each immediate physical opportunity, when its gold line starts and ends, what happens without input and what remains possible. Propose the glass, loose list and the crewman's chance to call Marta back before the bend. Distinguish these from time passing while moving and the pause for reading, dialogue and explicit acceptance. Preserve the 8 s, 16 s and Unlimited trials. One clock owns events.

**Acceptance** · Trace ignoring everything through the loss of Lina and Tomas's party and the first return. Miss both opening chances, prevent impact on a first attempt and see no evacuation. Delay the order and help at a later departure. Preserve advance help, the honest goodbye and an unchanged outcome for a delayed reply. Verify diagrams, links, narrow and wide interactive paths, saved selections and no automatic acceptance.

## Plan

**People** · 1 lead and 3 parallel specialists. The lead owns this file, docs/planning/phase-2.md, docs/chapters/before-midnight-flow.md, the conversation flow, docs/project-record.md and integration. S01 narrative_designer (timed_pitch) compares pitch A timing with B read-only. S02 project_writer (timed_chapter) alone updates docs/chapters/phase-2-first.md including the return and emotional control. Independent playability_reviewer (timed_review) challenges inaction and first-visit routes read-only.

**Skills and tools** · 6 skills. Lead uses neverwas-plan for scope, neverwas-scenario for G01 and visualize for comparison. Specialists use scenario-pitch, scenario-emotion and neverwas-evidence respectively. 10 tools. All inspect via Git and PowerShell. Writer and lead edit via apply_patch. Lead uses Python and nw.py for project checks, render.py, Playwright and Edge for the interactive flow, Mermaid to render diagrams and view_image for visual checks.

**Order** · Begin together from r4 and the HUD. Merge S01 advice into the S02 worksheet and reconcile the same r5 in both flows and plan. Reviewer checks the integrated revision and any fixes. Lead inspects changes and runs check and check --scenario before handoff.

## Evidence and handoff

**Delivery** · One lead and three specialists completed the G01 revision. The project writer updated the [worksheet](../chapters/phase-2-first.md). The lead integrated the [plan](../planning/phase-2.md#decisions-and-countdowns), [player flow](../chapters/before-midnight-flow.md), interactive comparison and [project record](../project-record.md). The only existing timed browser scene is the glass. The updated flow lets the reader compare a timeout with each intervention at their own pace.

**S01** · The narrative designer compared A's three visible moments with the unchanged B witness and staff rounds. The first two misses still leave the steward available. Skip the memory, lose Marta’s wire, ask the crew about ice and the calm sea and appeal for a course check and reduced speed. Delay only the reply and the ship still clears the ice. Delay the effective order and a fresh call after the bend can reach a later boat. A repeated call followed by an empty rail earns no rescue.

**S02** · The writer kept a willing companion in place through a missed call and left Lina’s reply untimed. A player might let the glass fall while looking for Tomas. Compare the honest goodbye with the promise while keeping boarding, elapsed time and all fates fixed. Neither a compulsory return nor a shorter walk establishes attachment.

**Independent review** · The playability reviewer passed both stages on paper, checking 1,440 comparison states including hidden choices and restored settings against the expected ending. The entirely unaided route loses the small party and waits for Go on. The reviewer rechecked the clarified diagrams, crew cue and distinction between a fresh input at zero and an earlier commitment finishing exactly on time. The lead corrected the ending punctuation.

**Verification and limits** · The lead rendered three Mermaid diagrams and tested Edge at 736 and 320 px. Checks included five glass choices, four desk paths, all warning and order cases, both call states, four boarding comparisons, restored selections and a fully unaided night. No Unity build or human test ran. At G02 challenge access to the captain and the line of sight at the bend. Rehearse actual movements, shortened windows and reading speeds before fixing durations. No later checkpoint advanced.


The project check, scenario evidence check and git diff --check passed. After correcting punctuation, the lead reran the browser checks and verified each ending’s final sentence.

### Scenario review

Checkpoints: G01

| Checkpoint | Stages | Status | Independent reviewer | Evidence |
| --- | --- | --- | --- | --- |
| G01 | S01 S02 | Pass | playability_reviewer | r5 paper comparison and independent challenge above. Missed prompts preserve first-visit prevention and later help. The goodbye and acceptance remain deliberate. |

# Task six-countdowns

## Specification

**Goal** · Add six countdown decisions, durations and no-input paths to Before Midnight’s plan and flow

**Scope** · Revise [G01 r6](before-midnight-acts.md) pitch A only. Preserve the six acts, 35–45 minute exploration estimate, historical uncertainties, pitch B, archived milestones, HUD prototype, game code and backlog.

**Behavior** · Show the trigger, numbered actions, duration, silence and recovery at each opportunity. Use 5 s for glass and list, 8 s for the misunderstanding, 10 s for the departing steward, 8 s for Marta and 10 s for Lina. Extended doubles these, Unlimited holds the offered choice. Preserve one clock and untimed dialogue.

**Acceptance** · Trace all six misses with no other intervention to loss of the small party. Recover a rumour and a missed departure on a first visit. A timely order even with late news removes both evacuation moments. With a late order, recover at a later boat, preserve agreed help and check actual boarding. Silence never makes a promise or keeps a result. Verify diagrams, narrow and wide comparisons and restored state.

## Plan

**People** · 1 lead and 3 parallel specialists. Lead owns this record, docs/planning/phase-2.md, docs/chapters/before-midnight-flow.md, conversation flow, docs/project-record.md and integration. S01 narrative_designer (six_pitch) challenges urgency against B read-only. S02 project_writer (six_chapter) owns only docs/chapters/phase-2-first.md, including emotional consequences and the return. Independent playability_reviewer (six_review) challenges the routes read-only and rechecks the integrated revision.

**Skills and tools** · 6 skills. Lead uses neverwas-plan for scope, neverwas-scenario for G01 and visualize for comparison. Specialists use scenario-pitch, scenario-emotion and neverwas-evidence respectively. 10 tools. Git and PowerShell for inspection by all, apply_patch for lead and writer edits. Lead uses Python and nw.py for checks, render.py, Playwright, Edge and Mermaid for previews and view_image to inspect results.

**Order** · Start together from r6. Reconcile both stages with the plan and flows as G01 r7. Independent reviewer retests the combined work and fixes. Lead verifies the diff and runs project and scenario checks before handoff.

## Evidence and handoff

**Delivery** · 1 lead and 3 specialists completed G01 r7 as planned. The writer updated the [worksheet](../chapters/phase-2-first.md). The lead aligned the [plan](../planning/phase-2.md#decisions-and-countdowns), [flow](../chapters/before-midnight-flow.md), interactive comparison and [project record](../project-record.md).

**S01** · The narrative designer compared A’s immediate relay with B’s uncertain sighting. An uninformed passenger can ask about the calm sea and ice, correct the rumour later and catch the steward on rounds without Marta’s paper. Missing every opportunity without other help loses the small party. A timely order still prevents both evacuation events even when the reply arrives late. A late order leaves a current invitation and later boarding in play.

**S02** · The writer traced the cost of following Marta while Lina loses sight of Tomas. A breakfast introduction makes no promise. A companion who agreed can still find Lina at the landing. Hold travel time, boarding and fates fixed to compare a voluntary return for the goodbye with a compulsory first return.

**Independent review** · The playability reviewer challenged both stages, including no help, missed warnings, committed help, earlier and later boarding and comparison state restoration. They caught the obsolete three-miss rehearsal, then rechecked all six and passed both stages on the revised plan. No input promises anything or confirms a result by default.

**Checks and limits** · The lead rendered all five Mermaid diagrams. Edge passed at 320 and 736 px, including expired choices, a direct appeal, a late reply, a late order, an empty rail, later boarding, reset and older selections. The comparison shows possible branches at the reader’s pace. The existing supper demo still uses 8 and 16 seconds. No Unity change or human timing trial. Next, challenge crew access and sight lines at G02, then test whether players can read the choices and still act in time.

The project check, scenario evidence check and whitespace check passed.

### Scenario review

Checkpoints: G01

| Checkpoint | Stages | Status | Independent reviewer | Evidence |
| --- | --- | --- | --- | --- |
| G01 | S01 S02 | Pass | playability_reviewer | r7 paper comparison and independent recheck above. First-visit prevention, late rescue and voluntary return remain possible. |

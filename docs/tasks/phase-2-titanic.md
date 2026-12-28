# Task phase-2-titanic

## Specification

**Expansion H–P · user request.** Let actions change actual survival and show who survived the sinking before acceptance. Extend the existing paper chapter through evacuation, loss of Titanic and rescue. Supersede the open fates and earlier decision point. Keep the 16 stair traces as controls. Test early help without embarkation, no intervention, partial and combined survival, a late miss, muted skips and a failed save. Separate historical testimony from invented people, lifeboat places and final confirmation. No game production.

**Original goal** · Select Titanic and design the full Phase 2 chapter on paper

The user chose Titanic. Update the [Phase 2 plan](../planning/phase-2.md), [project record](../project-record.md) and one [working worksheet](../chapters/titanic.md). Design a playable night, five sequence functions and a subsequent decision. Keep the Phase 1 build, playtest gate, backlog and campaign mystery intact. No production, asset work, invitations or invented playtest evidence.

**Original acceptance** · Separate records from conjecture. Test a steward's two interventions on paper including neither, each, both orders, missing the introduction and a source, a believable mistake, an exact deadline and one tick late. Preserve immediate informed action and explicit acceptance. Check that a late failure cannot erase a completed intervention or award a boat seat. Compare viewing with skipping. Check links, route sums, and the strict scenario record.

## Plan

**Expansion.** Repeat the nine parallel waves below with the same one lead, eleven specialists, nineteen skills and five tools. H compares ways to make survival playable, I checks crew and passenger boarding, rescue and knowledge limits, J develops personal costs, K maps and challenges the deck, L joins actions and clues, M tests the inferences, N rehearses the fate combinations, P checks cost and integrated scope. Lead updates only the same four files, retains the earlier evidence, reconciles each handoff before proceeding and reruns both checks. The question now is how to save people without transferring a real passenger’s place or hiding the answer in an epilogue. The chapter remains the single source for outcomes.


One lead owns the files and final integration, serving as the single worksheet editor. Specialists supply read-only drafts and independent challenges. Use the 11 roles below in nine waves, up to three concurrent subagents. Reuse specialists for a role. The project writer consolidates the character and outcome proposals for the editor. Review one revision before dependent work. Use the prior steward pitch and compare a passenger viewpoint within Titanic. Use the five Phase 2 sequence requirements at story level only. Five tools include the three below plus PowerShell for local reading and Python for the lead's worksheet edits and route arithmetic.

```text
Lead dispatches each wave on its named revision.
Goal (unlisted) | Select Titanic and design the full Phase 2 chapter on paper
Capacity | 1 lead + 3 parallel specialists in wave 1, 11 distinct specialist roles across 9 waves.
Skills (19) | $neverwas-plan (lead), $neverwas-evidence (independent review), $neverwas-scenario (lead), $scenario-pitch (see assignment), $scenario-emotion (see assignment), $scenario-research (see assignment), $scenario-authenticity (see assignment), $scenario-character (see assignment), $scenario-structure (see assignment), $scenario-relationships (see assignment), $scenario-layout (see assignment), $scenario-timeline (see assignment), $scenario-intervention (see assignment), $scenario-clues (see assignment), $scenario-dialogue (see assignment), $scenario-deduction (see assignment), $scenario-rehearsal (see assignment), $scenario-outcomes (see assignment), $scenario-feasibility (see assignment)
Shared tools (3) | Git (all inspect changes), nw.py (lead checks), web research (historical_researcher and scenario_reviewer check historical sources)
Order | Supply one input revision per wave. Return outputs, evidence, conflicts and retests to the lead.
Chapter | Lead alone edits the worksheet. Specialists return findings.
Wave 1 | Input: candidate ideas and the chapter question
  narrative_designer | scenario-pitch | S01 contrasting pitches and playable choices
  project_writer | scenario-emotion | S02 emotional turns and a return decision per candidate
  playability_reviewer | neverwas-evidence | challenge one pitch with an indifferent player
Handoff | playability_reviewer retests the chosen human problem without historical foreknowledge.
Wave 2 | Input: shortlisted pitches
  historical_researcher | scenario-research | S03 claims, sources and disputed premises
  scenario_reviewer | scenario-authenticity | S04 independent historical and ethical objections
  project_writer | scenario-character | S05 provisional identity, authority, limits and stakes
Handoff | scenario_reviewer checks the sourced identity and removes one premise per rescue.
Wave 3 | Input: accepted premise and available district sketch
  narrative_designer | scenario-structure, scenario-relationships | S06 beats and S08 relationship dependencies
  project_writer | scenario-character | S07 motives, routines and refusal conditions
  scenario_reviewer | neverwas-evidence | separate belief, willingness and ability
Handoff | scenario_reviewer checks each refusal against the relationship map and reopens affected G04 work.
Wave 4 | Input: approved setting, roles and time window
  level_designer | scenario-layout | S11 sketch with landmarks and walking times
  systems_designer | scenario-timeline | S09 unchanged events and deadline constraints
  narrative_designer | scenario-timeline | S10 individual routines and dated knowledge sources
Handoff | join the schedule and sketch before testing missing information.
Wave 5 | Input: joined district sketch and routines
  playability_reviewer | neverwas-evidence | follow directions after missing the meeting
  scenario_reviewer | neverwas-evidence | trace how separated people hear the news in time
Handoff | repeat the affected walk on the reconciled district revision.
Wave 6 | Input: people, timeline and routes
  systems_designer | scenario-intervention | S12 conditions, costs and irreversible changes
  level_designer | scenario-clues | S13 observable sources and alternatives by location
  dialogue_writer | scenario-dialogue | S15 draft reactions, interruptions and repeat requests
Handoff | merge provisional action, clue and dialogue drafts before testing S14.
Wave 7 | Input: G05 merged drafts
  narrative_designer | scenario-deduction | S14 inference paths with latest useful times
  playability_reviewer | neverwas-evidence | recover from one missing source without a solution sheet
  dialogue_writer | scenario-dialogue | S15 retest responses in reverse order
Handoff | playability_reviewer tests the joined inference and action trace before G05 passes.
Wave 8 | Input: integrated interventions, clues and responses
  verification_engineer | scenario-rehearsal | S18 recalculate deadlines for each order
  playability_reviewer | scenario-rehearsal | S17 unexpected actions, mistakes and recovery
  project_writer | scenario-outcomes | S16 four visible aftermaths and eligible decisions
Handoff | verification_engineer and playability_reviewer replay the same missed clue through B then A and A alone.
Wave 9 | Input: paper rehearsal before production
  production_planner | scenario-feasibility | early S19 inventory, cost risks and cuts
  scope_reviewer | neverwas-evidence | check a cheaper prototype still tests the decision
Handoff | carry the estimate to G07 without claiming build verification.
Lead integrates and runs nw.py check. Independent reviewers recheck the saved result after fixes.
Scenario review | Follow docs/design/scenario-creation.md. Record each decision against the integrated revision.
  G01 | S01 Scenario ideation, S02 Experience and emotional direction
  G02 | S03 Historical research, S04 Historical and ethical review, S05 Player identity and stakes
  G03 | S06 Narrative structure, S07 Character development, S08 Relationship mapping
  G04 | S09 Baseline timeline, S10 NPC knowledge and routines, S11 Spatial design
  G05 | S12 Intervention design, S13 Clue placement, S14 Deduction mapping, S15 Dialogue and interaction design
  G06 | S16 Outcome and aftermath design, S17 Edge cases and alternate solutions, S18 Timing and paper rehearsal
Completion | Run python tools/nw.py check --scenario <id-or-slug> after independent review.
```

## Evidence and handoff

### Expansion · revisions H–P

**Result.** The same lead and eleven specialists completed the nine follow-up waves. The four files in scope remain the same. [Worksheet](../chapters/titanic.md) sections 1–4, [slice plan](../planning/phase-2.md) and [record](../project-record.md) now carry actual rescue through the sinking. H chose active boarding over automatic survival. I checked the inquiry, kept Alf with the neighbour and gave each steward a distinct officer order. J gave each adult a physical obstacle. K and L made witnesses and relief walk. M preserved testimony and alternate cues after skips. N replaced the four earlier endings with four deck starts and eight final outcomes. P increased the rough estimate to 142–260 person-days for the second playable interval, sinking, Carpathia, evidence and letter variants.

**Checks and changes.** Independent reviewers required the stop just behind Alf to be visible, a reason Ada leaves before the second group, Ivy's position after a missed crossing and an officer's order separate from a station. The lead also enumerated 32 combinations of the two stair results and three selectable rescue actions using the route costs. The verification engineer reconstructed the walks, outcomes and equality cases independently. The playability reviewer checked the skip and one-second failures. The scope reviewer caught an early Ivy row missing B and language that ignored the two fixed survivors. Added the +195 control beside +70. Earlier timings still apply below decks. Only the earlier acceptance, aftermath, cost and open-fate assumptions are superseded. No playtest or Unity implementation. A real boarding location for the composite, deck traversal and the legibility of all fates remain unverified.

**Expansion verification.** P scope and arithmetic rechecks passed. The lead ran Python checks on all 16 stair timings, all 32 combinations against the eight complete survivor and death sets in S16, file links, table widths, encoding and whitespace. Both `python tools/nw.py check` and `python tools/nw.py check --scenario phase-2-titanic` passed. `git diff --check` passed with line-ending conversion notices for the plan and record. These are paper and documentation checks only.

**Next.** Verify the loading area and officer calls against deck plans and evidence, then after the Phase 1 decision build the smallest survival comparison in S20. Change one arrival by a second with the other outcomes held fixed. Test whether players can name the survivors and why each got aboard even after skipping.

### Earlier paper chapter · A–G

**Integrated result.** [Where You Left Me](../chapters/titanic.md) covers S01–S18 plus a preliminary S19 estimate and S20 test plan. The [slice plan](../planning/phase-2.md) and [project record](../project-record.md) now identify Titanic. No Phase 1 or backlog change. One lead edited four files. Eleven specialists supplied read-only work in nine waves as planned. The lead also checked sources and used Python for route totals. The independent reviews below apply only to the paper design.

**Revisions.** A chose the steward within the requested setting. B replaced two stairways with two landings after both history specialists challenged crossing bulkhead N. C separated Bell's consent from the unanswered calls. D made George walk to Bell. E added acknowledgement by the neighbours from the start, including a silent missed meeting, and retained Ada’s late climb. F corrected the A-first route from an initial 200 to 220 by counting the return from D. One caller now reserves a door, preventing duplicate answers during the overlap at 250. The unchanged relay still secures the meeting at 55. G priced the five story functions. Scope review caught inconsistent staging of the gesture and text encoding in the task. The opening now shows both halves of the exchange.

**Evidence.** The lead cross-checked 16 worksheet rows in Python using travel, exchanges, work, waits and the last independent arrival. Every finish and slack matched. The verification engineer separately reconstructed the walks and six boundaries. The playability reviewer retested the 200–260 reservation against George’s arrival at 250 and the 11-second interruption. Walking, sound, reactions, survival, production effort and viewing versus skipping have no build or player evidence. See S20 for the identical states required on return.

**Final checks.** Revision G passed the scope and playability rechecks. The two gestures, 80–151 person-day sum and five skip comparisons are present. Verify that the 11-second interruption remains possible when shortening the on-screen wait for a reply. Both `python tools/nw.py check` and `python tools/nw.py check --scenario phase-2-titanic` passed. Local file links, UTF-8, new table shapes and whitespace passed. Git reported a line-ending conversion warning for the project record. These checks establish document consistency only.

**Next action.** Check physical and acoustic separation against period plans, then review with Phase 1 findings. After the production decision, test the hand gesture with Bell held fixed and the shortcut with both doors present. The 70-second route may dominate. G07 and G08 remain open. No production, Unity checks, player sessions or recruiting took place.

### Scenario review

Checkpoints: G01 G02 G03 G04 G05 G06

| Checkpoint | Stages | Status | Independent reviewer | Evidence |
| --- | --- | --- | --- | --- |
| G01 | S01 S02 | Pass | playability_reviewer | H · S01–02. Stair help changes opportunity. Boarding and Alf’s gesture distinguish lives on return. |
| G02 | S03 S04 S05 | Pass | scenario_reviewer | I · S03–05. Checked testimony on different loading levels, stewards, child survivors and list omissions. Use fictional departures. |
| G03 | S06 S07 S08 | Pass | scenario_reviewer | J · S06–08. Loading stops after Alf, Ivy needs an arm, George needs relief. Each attempts to act independently. |
| G04 | S09 S10 S11 | Pass | playability_reviewer and scenario_reviewer | K · S09–11. X connects three spokes. Missed +180 call recoverable at L. Q departure required by +280. |
| G05 | S12 S13 S14 S15 | Pass | playability_reviewer and dialogue_writer | L–M · S12–15. Husband can come first. Muted recovery with no stair help reaches +70, +195, +275. |
| G06 | S16 S17 S18 | Pass | verification_engineer and playability_reviewer | N · S16–18. All eight sets across four starts. Late Ivy +211 preserves George +291. Late George +301 preserves both passengers. Stair controls 40 and 306. |

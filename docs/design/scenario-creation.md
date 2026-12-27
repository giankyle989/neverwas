# Creating a NEVERWAS scenario

**Whose decision might the player change after getting to know them?** Start with someone who has something to lose today. If the only reason to return is a faster route, revisit the relationship.

Use the [concept](./game-concept.md#3-design-pillars) for the player experience and the [prototype plan](../planning/prototype-plan.md#3-scenario-design) for the first chapter’s rules, cast, timing and scope. Later chapters can change those particulars. Keep the tests of human motivation, agency and consequences.

## Where to start

Copy sections 1–4 of the [worksheet](../templates/prototype-worksheet.md) into `docs/chapters/<chapter>.md`. Keep one working design. Put decisions, independent findings and links to the reviewed revision in the [task record](../engineering/development-guide.md#scenario-reviews). Keep solutions out of the build, raw participant notes in ignored `Local/` and anonymous round summaries separate from the chapter.

The lead uses [neverwas-scenario](../../.agents/skills/neverwas-scenario/SKILL.md) to select work. Give each specialist the same starting revision, one question, the relevant stage instructions and an expected output. Run independent work together. One writer integrates the chapter before reviewers challenge it. Record the assumption, evidence, result and remaining risk for each assigned stage. For a revision, [start at the earliest affected stage](#revising-a-scenario).

**First playable order.** Follow the [backlog](../planning/prototype-plan.md#5-build-backlog). In 0.1 compare pitches and choose the setting. In 0.2 sketch G04 with provisional roles from the plan. In 0.3 develop G03 and reconcile the sketch with the named cast. Repeat affected G04 checks before rehearsing. In 0.4 review G05 and G06 and estimate S19 costs before opening Unity. G07 spans production through candidate verification. G08 needs player evidence.

## Quality checkpoints

| Checkpoint | Stages | Review at | Independent check before handoff |
| --- | --- | --- | --- |
| G01 | S01 S02 | 0.1 · Concept | Compare two pitches. Explain what someone could do differently out of care even when they already know the quickest route. |
| G02 | S03 S04 S05 | 0.1 · Historical foundation | Remove the weakest historical premise behind each rescue. Check that an ordinary person still has the access, time and authority to act. |
| G03 | S06 S07 S08 | 0.3 · Narrative architecture | Explain each refusal and one relationship that matters without the player. Reconcile the named cast with the provisional day. |
| G04 | S09 S10 S11 | 0.2 · Living world | Miss a meeting, follow the spoken directions from both approaches and trace how separated people could coordinate. |
| G05 | S12 S13 S14 S15 | 0.4 · Interactive narrative | Reconstruct an intervention using only player-visible information after losing a source. Test a mistaken claim and an informed shortcut. |
| G06 | S16 S17 S18 | 0.4 · Consequences | Recalculate commitments on the same clue and route revision. Account for four predicted aftermaths, exact cutoffs and one late recovery. |
| G07 | S19 S20 | 7.3 · Production | Match the scoped work, measured routes and T01–T14 evidence to the frozen build. Resolve blockers before handing off the candidate. |
| G08 | S21 S22 | 8.4 · Validation | Challenge the recommendation against unaided choices, eligible counts, build differences and a competing explanation. |

Use **Unverified** for missing evidence and **Rework** for a demonstrated problem. Record where the check failed. Revise, then have someone independent repeat the failure and a nearby successful case. Mark **Pass** only when every stage in the group has supporting evidence for the reviewed revision. G08 can pass with a justified decision to revise or stop. Expansion depends on the [playtest criteria](../planning/prototype-plan.md#decide-what-to-change).

## Choose the human problem

### S01. Scenario ideation

Pitch at least two candidate days in worksheet §1. For each, describe an ordinary responsibility, a person at risk, a local warning and two interventions that solve different human problems. Note what cannot change. Flag a costly location, action or effect and a modest way to represent it. Shortlist the strongest two settings for research.

### S02. Experience and emotional direction

For each finalist, trace a detail from the opening through a refusal, the aftermath and a possible return. Predict what might change its meaning and which action would show that the player understood. Include a reason to accept an imperfect rescue. Treat the intended feeling as a hypothesis until someone plays.

## Ground the chapter in history

### S03. Historical research

Check both candidates against sources for event timing, local geography, access, institutions, technology and social roles. Link sources beside the claims they support. Record uncertainty and conflicting accounts. Distinguish documented events, invented relationships and speculative interventions.

### S04. Historical and ethical review

Challenge the assumption that each rescue depends on most. If removing it breaks the plan, change the intervention or choose another setting. Check whose perspective is missing, what someone there could reasonably conclude, and whether the portrayal blames victims for lacking hindsight. Record sensitive details to omit or review again before polish. Leave selection open if neither setting works.

### S05. Player identity and stakes

Choose a defensible setting. Establish who the player is, whose trust they inherit and where their authority ends. Give them a reason to stay and the freedom to leave immediately. Describe the decision after the disaster and what would be lost by trying again. Reject a premise that requires naming the event to act.

## Give people reasons to act

### S06. Narrative structure

Sketch the ordinary encounter, warning signs, escalating pressure, commitments and aftermath in §2. For each moment, identify what it changes, where the player could encounter it and what they could notice if they arrived late. Separate scheduled events from player-caused changes. Skip the opening and verify that a coherent day still unfolds.

### S07. Character development

Turn the roles into named people with habits, fears and obligations. Separate **belief**, **willingness** and **ability** for each refusal. Show the obstacle through behavior or speech. Give someone an act of care with no tactical reward. If a person could be replaced by an item dispenser without changing a decision, rewrite their routine.

### S08. Relationship mapping

Draw who relies on whom, what each owes and what happens if a promise is broken. Include an exchange between Q and R that takes place if the player walks away. Explain how helping one person changes another’s options. Check that the [two plans](../planning/prototype-plan.md#two-interventions-and-four-outcomes) still work independently. Reconcile the relationships with S09–S11.

## Map the day before intervention

### S09. Baseline timeline

Walk the day without the player. Place activities, meetings, movements and fates alongside changes in the environment. Distinguish local historical time from elapsed simulation time. For every movement identify its cause and the trace left behind. Repair any schedule that waits for a conversation to start the emergency.

### S10. NPC knowledge and routines

At each decision record what the person has witnessed or been told, when, and how they could interpret it. Trace the communication and travel needed for a changed plan. If R leaves the meeting before Q agrees to depart, how does R know where and when to join Q? Supply a credible signal or routine, then test it without the player witnessing the meeting. Retry restores each person’s initial knowledge.

### S11. Spatial design

Sketch the opening, meeting point, evidence source, shared resource and shortcut. Add the routines, sightlines, landmarks, spoken directions, restrictions and walking times. Trace the return after someone moves and try losing the shortcut. If a landmark is hidden from the approach, change the junction or direction and walk it again. Keep navigation possible without a map or markers.

## Design the interaction

### S12. Intervention design

For each plan, trace intent, action, current conditions, cost, response and visible consequence. State when the commitment becomes irreversible. P can believe a warning and stay until relieved. Q needs credible grounds, a ready resource and a request. Change one condition at a time. The world must support acting on a hunch or prior knowledge from a fresh profile.

### S13. Clue placement

Give each essential inference a perceptible source and an independent way to recover it. Record where and when each can be reached and what remains after a person moves. Give essential sounds a readable equivalent. Remove the first source and check the alternative with sound off.

### S14. Deduction mapping

From a newcomer’s perspective, connect observation → possible interpretations → action → response → next question. Mark discoveries that can happen in either order. Check the earliest discovery against the latest useful time in S18. Two missing people who can only be located through each other leave no starting point. Keep this map internal. Never turn an inferred link into a discovery requirement.

### S15. Dialogue and interaction design

Write exchanges for an early request, an unsupported warning, a refusal and a return after conditions change. Show what the listener doubts without spelling out the solution. Try walking away, cancelling, skipping text, speaking across a scheduled move and repeating the same request. Specify the response and cost in each case. Repeating a line alone cannot create trust.

## Rehearse before building

### S16. Outcome and aftermath design

In §3 compare neither rescue, A alone, B alone and both. Show who is present, why someone is missing, what the intervention cost and how a familiar detail has changed. An unchanged result offers retry. A changed result also offers explicit acceptance. Keep grades, rescue totals and internal route names out of the experience.

### S17. Edge cases and alternate solutions

Attempt a plausible mistake, a shortcut and an unexpected action. For each, record whether it works, why, what the player can tell and what remains possible. Reverse prerequisites, try each proof route, repeat a commitment and interrupt an action at the disaster. Check for unexplained refusals, duplicate charges, stale proof and accidental dependencies between rescues.

### S18. Timing and paper rehearsal

Use the [timing assumptions](../planning/prototype-plan.md#first-timing-pass). Rehearse all four outcomes at walking speed, including B then A uninterrupted, missed information and recovery from a late B to A. Test both the informed route on a blank profile and the complete path from a newcomer’s observations. Label paper results as predictions.

**Slack = cutoff − completion time.** Count travel, completed exchanges, physical tasks and waits once each. Exclude reading. At zero slack the action succeeds. One tick late it fails. Check each cutoff separately. If a fallback clue first appears at 05:45 and preparation still takes 60 seconds, even zero travel misses a 06:30 cutoff by 15 seconds. Revise availability, travel or the window and repeat the affected runs.

## Test the playable day

### S19. Production feasibility

Before building, list the people, locations, props, animations, cues, interactions, systems and tests each decision needs in §4. Estimate effort, assign owners and identify the cheapest way to test the largest risk. If a requirement exceeds scope, simplify presentation while preserving the decision. Reconcile estimates with actual effort and deferred work before candidate review.

### S20. Playable prototyping

Start with a paper exchange or rough encounter. In M1–M6 measure walks, close the personal loop first, then add routines, evidence and the coordinated rescue. Compare §3 predictions with a fresh profile and retry. Record the first divergence and fix it at its [source](../engineering/architecture.md). Keep developer rehearsals and any authorized early player pilots separate from M8 results.

At M7 link the exact build, clean profile procedure and [T01–T14 results](../planning/prototype-plan.md#6-verification). Verify the extracted candidate with all four results, muted audio, enlarged text, retry, acceptance and replay. Resolve blockers and repeat affected tests. A developer run establishes reachability. Understanding requires player observation.

## Decide from player behavior

### S21. Blind playtesting

Use §5 privately for each [blind session](../planning/prototype-plan.md#recruit-and-run). Record the first prediction, action, response and choice. Ask afterward whose concern mattered. Separate assisted progress, forced returns, voluntary retries and informed acceptance. Record a competing explanation for what happened.

### S22. Refinement and approval

Rank obstacles by how often they block an informed choice. Revise the largest shared obstacle, repeat affected build checks and observe fresh players on the revision. Compare delayed returns on the original build separately. In §6 report anonymous counts over eligible players by build, exceptions, effort and uncertainty. Mark insufficient evidence inconclusive. Use the [roadmap decision](../planning/roadmap.md#decide-after-playtesting) to proceed, revise, gather more evidence or reconsider the premise. Identify the smallest next test.

## Revising a scenario

Trace a change forward from its earliest assumption. Record what still holds, which evidence needs replacement, the failing case and one protected decision. Preserve earlier results with their revision. Keep affected claims open until reviewed again.

For example, moving Q’s meeting reopens S09–S11. Check whether R can still arrive, both clues remain reachable and B still leaves time for A. Revisit affected relationships, deductions and dialogue. Repeat S18 with A alone as a control. If a build exists, repeat affected production checks. If the change alters what a player could infer, retest that question before relying on earlier observations.

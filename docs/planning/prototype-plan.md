# NEVERWAS

> **Archive.** For current work use the [project roadmap](../planning/roadmap.md).

> Archived prototype. See the [current roadmap](./roadmap.md) for active work.
## First playable Unity prototype · Development plan

**Plan 1.0** · Based on [Game Concept v0.3](../design/game-concept.md) · [Phase 1 of the project roadmap](./previous-roadmap.md#phase-1--first-playable-unity-prototype)
**Deliverable** A private Windows build that a new player can start, investigate, finish, retry, and leave with a recorded outcome without a developer present.

**Question to answer**  
Does getting to know these people make the player want to live through the same day again?

Build the shortest complete version of that experience first. By the end of the ninth development day, aim to have one person whose fate can change, an aftermath that shows it, and a working reset. Spend the remaining time making two different plans possible, the people memorable, and the consequences understandable.

[Scope](#1-scope) · [Schedule](#2-schedule) · [Scenario design](#3-scenario-design) · [Unity architecture](#4-unity-architecture) · [Build backlog](#5-build-backlog) · [Verification](#6-verification) · [Playtests](#7-playtests) · [Delivery](#8-delivery)

Follow the [scenario creation procedure](../design/scenario-creation.md) and use the [prototype worksheet](../templates/prototype-worksheet.md) to record the chosen chapter, rehearse routes, and capture one playtest at a time.

## 1. Scope

### What the player gets

| Area | First playable target | How to recognize success |
| --- | --- | --- |
| Place | One historical setting, one interconnected blockout, four recognizable places, up to two small interiors | A stranger can return to a person using a spoken direction and a landmark. |
| Time | A 12-minute starting clock within the 10–15 minute active-play target | Reading speed never determines who survives. A familiar route saves time. |
| People | Three principal characters, one pre-existing personal bond, one obligation linking the other two | A player can explain why someone stays after believing a warning. |
| Investigation | A physical source, testimony, visible change over time, and a way to challenge a claim | A player can predict a consequence and act before a conversation suggests it. |
| Agency | Two independently viable interventions with different people, resources, and deadlines | Either works on a fresh profile. An informed player can combine them. |
| Consequences | Four observable variations, including the unchanged outcome | Players identify a changed routine, presence, or absence and connect it to an action. |
| Return | Voluntary restart, retry after the event, accept a changed result, replay safely | The day resets quickly. A previously accepted result survives a replay and relaunch. |

The cast size, clock, route structure, deadlines, and acceptance behavior below are starting hypotheses. Change them when the chosen setting or playtests provide a reason. Keep the concept’s first-person perspective, Unity 6 LTS with URP and C#, player-led deduction, and absence of a minimap or automatic journal.

### Limits that protect the experiment

- Use keyboard and mouse, text conversations, simple character forms, authored movement, a few sound cues, and one playable scene. Keep the first-person camera under player control during the aftermath.
- No clue notifications, solution prompts, objective tracker, map overlay, permanent knowledge unlocks, or forced first failure. Omit physical maps in this blockout so unaided navigation gets tested.
- Defer a second era, full campaign saves, mid-attempt saving, voice acting, cinematic disaster simulation, crowds, generic inventory, procedural dialogue, custom editors, and storefront integration.
- Keep the browser build separate. Reuse observations about pacing if available. Budget for a fresh Unity implementation.

## 2. Schedule

The estimate assumes one experienced Unity generalist coordinating design, implementation, and QA, with people available for two small rounds of external testing. A day means one focused person-day. Milestones follow their dependencies. Within each task, use the [parallel planning workflow](../engineering/development-guide.md#plan-before-dispatch). Keep the estimates until measured delivery time supports a change.

| ID | Deliverable | Days | Cumulative | Depends on |
| --- | --- | ---: | ---: | --- |
| M0 | Chapter brief and route rehearsal | 2 | 2 | Concept v0.3 |
| M1 | Walkable Windows build | 3 | 5 | M0 layout and interaction list |
| M2 | One complete rescue, aftermath, and reset | 4 | 9 | M1 |
| M3 | Navigable setting and three daily routines | 4 | 13 | M2 clock and reset |
| M4 | Personal intervention with real dialogue and trade-offs | 5 | 18 | M3 |
| M5 | Coordinated intervention and all four outcomes | 5 | 23 | M4 shared interactions |
| M6 | Standalone first playable with acceptance and replay | 4 | 27 | M5 |
| M7 | Verified build for blind testing | 3 | 30 | M6 |
| M8 | Two test rounds, a revision, and a decision | 5 | 35 | M7 and participants |

**Budget** 27 days to feature completion, 30 to a verified test build, 35 through evaluation. Reserve another 7 days for rework, for a planning ceiling of 42 working days, roughly 8–9 full-time weeks. Participant availability and the delayed return test can extend elapsed time. These are planning estimates, not measured velocity. Re-estimate after M2 and M5 using actual time spent.

**Critical dependency** A believable reason to change each person’s fate must exist before building their dialogue. A repeatable simulation and reset must exist before multiplying the number of possible outcomes. If the schedule slips, remove an interior, extra exchanges, bespoke animation, and decorative effects in that order. Preserve both plans, readable consequences, restart reliability, and blind testing.

## 3. Scenario design

### Choose the chapter in M0

[What we owe](../chapters/first-playable.md#1-chapter-choice--m0) uses a fictional riverside household during the Great Fire of London. [Task 0.1](../tasks/0.1.md) compared London and Halifax on five questions. Can an ordinary person plausibly influence the outcome? Can a newcomer infer the threat locally? Can the action fit within walking distance? Do the two interventions solve different human problems? Can the event be represented respectfully with modest means?

Select one setting after checking the timeline, local geography, roles, and available technology against reliable historical sources. Record sources and uncertainties in the worksheet. Mark invented people and altered circumstances explicitly. If a key intervention depends on a disputed fact, redesign that intervention or choose the other setting. Defer full historical review to the polished slice.

### Author the people before the errands

Use these role letters in design notes only. In the [working chapter](../chapters/first-playable.md#2-people-and-clues--m0m4), Kit is the player. P, Q and R are the sister, carter and neighbour.

| Person | Everyday behavior to establish | Obstacle to intervention | What the player can learn |
| --- | --- | --- | --- |
| P, someone close to the player | Expects help with an ordinary task and has a private concern | Believes the player but refuses to leave a duty unfinished | What would let them entrust that duty to someone else |
| Q, a coordinator | Has legitimate authority over a shared resource | Can act but doubts the warning and bears the cost of a false alarm | What they would accept as credible evidence |
| R, someone relying on Q | Carries out a routine that brings them into contact with Q | Wants to act but lacks access to the resource | When and where a coordinated departure is possible |

Write a short opening exchange the player can walk away from, a recognizable habit for each person, a natural conversation between Q and R, and a small act of care with no tactical reward. Echo one familiar detail in the aftermath. If a person exists only to hand over an item, revise their routine.

### Two interventions and four outcomes

**Personal plan A.** The player can offer to assume or discharge P’s duty and warn P in either order. P’s existing relationship supplies credibility. Once warned and relieved in time, P leaves. The player saves time on later attempts by going directly to the duty. This plan requires no permission from Q.

**Coordinated plan B.** The player can approach Q immediately. Q accepts current physical proof or a direct inspection of developing conditions. The player must also make the shared resource usable. Allow preparation before persuasion. When Q has credible grounds, the resource is ready, and the player has requested action, Q and R can depart together. This plan requires no help from P.

Both plans involve a consequential commitment. Give the player enough information to anticipate the cost. Allow a refusal to be revisited when circumstances change. Missing one opportunity must leave the other available if its own conditions still permit it. A wrong prediction costs time and gets a specific response. Repeatedly selecting the same line cannot create trust.

| Internal result | P | Q and R | Required aftermath evidence | Decision |
| --- | --- | --- | --- | --- |
| Neither completed | Absent | Absent | Interrupted routines and evidence of what kept people behind | Retry |
| A only | Present | Absent | P acknowledges the transferred duty. The shared resource shows what failed. | Retry or continue |
| B only | Absent | Present | Q and R act on their changed circumstances. P’s familiar routine is interrupted. | Retry or continue |
| Both completed | Present | Present | All three can be accounted for. A visible cost of the intervention remains. | Retry or continue |

Keep this table out of the player interface. The combined result tests mastery. Avoid a perfect-ending label or a prompt to find missing survivors. If one plan always dominates, adjust travel, lead time, or what people stand to lose before adding another route.

### First timing pass

Use elapsed simulation time. These values are tuning parameters, independent of the historical time shown in the world.

| Elapsed | Change | Reason to test it |
| --- | --- | --- |
| 00:00 | Start beside P. The player can leave immediately. | An informed player can bypass the introduction. |
| 02:00 | Q and R meet, then move to their next activities. | The player can witness their connection or discover it later. |
| 04:00 | A second sign of danger becomes observable. Q can verify it directly. | Late evidence provides an alternative to collecting proof again. |
| 06:30 | Last instant for committing B. Q and R need time to prepare. | A coordinated response rewards early action. |
| 09:30 | Last instant for committing A. | A player who missed B can still make a personal rescue. |
| 11:00 | Final unmistakable environmental warning | Give players time to see the effect of earlier decisions. |
| 12:00 | Resolve the event once, then enter the untimed aftermath. | All consequences use the same simulation state. |

Start with 10 seconds per completed exchange, 45 seconds to address P’s duty, 60 seconds to prepare the shared resource, and 30 seconds for Q’s inspection. Each special action replaces the standard exchange cost. Display long costs before commitment. Allow waiting in 30-second increments or until the next visible change, whichever comes first, without naming hidden events. Stop waiting at the catastrophe.

When a plan meets its conditions in time, reserve its required resources and commit the departure once. Show Q and R leave at 08:00 if B was committed, and P leave at 10:30 if A was committed. Use the intervening time for visible preparations. Under these initial rules, a committed departure cannot be undone. Explain that commitment before the player makes it.

Budget **travel + completed exchanges + physical commitments + deliberate waits** on paper and again in the build. Aim for each single plan to leave at least a minute before its own deadline on a rehearsed walk. Complete B followed by A on one uninterrupted fresh run. Also test a late arrival and both orders of each plan’s prerequisites. If timing fails, shorten traversal or move a deadline before removing a decision.

## 4. Unity architecture

### Project setup

The [project harness](../../README.md) establishes the repository before M0. Create the Unity project in M1. The local editor at `C:\Program Files\Unity\Hub\Editor\6000.3.30f1` has a 3D URP template and Windows standalone support. Use that installed editor for the first build. Record the actual editor and resolved package versions with the project.

Create `NeverwasPrototype/` at the repository root, alongside `docs/`. Use one Git repository at the workspace root so design and code can change together. Track Unity’s `Assets/` including metadata, `Packages/` including the lockfile, and `ProjectSettings/`. Ignore generated caches, user settings, logs, local test records, and build output. Use the template’s Input System, UI, URP, and Test Framework packages. Start with authored paths. Add navigation tools only if path complexity warrants them.

| Proposed path under Assets/Neverwas | Responsibility |
| --- | --- |
| `Scenes/Prototype.unity` | One authored scene with opening, connected district, and aftermath anchors |
| `Runtime/Simulation/` | Plain C# clock, state transitions, commands, schedules, and outcome evaluation |
| `Runtime/World/` | Scene entry point, first-person controller, interactables, actor views, sound, and lighting |
| `Runtime/UI/` | Interaction prompts, conversations, documents, pause, settings, and decision screen |
| `Runtime/Persistence/` | Local accepted result and settings, separate from the current day |
| `Content/` | Chapter definitions, actor routines, lines, interaction costs, and cue data |
| `Prefabs/` | Reusable actor, landmark, sound source, and interactable prefabs |
| `Tests/EditMode/` and `Tests/PlayMode/` | Rule tests and scene integration tests respectively |

### Keep the simulation small

Use a single scene entry point to construct the attempt and connect it to the views. Use immutable authoring data, a new state object per attempt, and a small set of commands. Avoid building a general narrative engine for three characters.

| Component | Owns | Test in isolation |
| --- | --- | --- |
| `ChapterDefinition` | Stable IDs, starting state, times, costs, routes, lines, and cues | No duplicate IDs, missing references, negative costs, or events after resolution |
| `AttemptState` | Elapsed ticks, completed events, actor state, proof location, duty, resource, requests, departures | A fresh instance equals the baseline after any previous attempt |
| `ScenarioClock` | One source of simulation time and ordered event advancement | Advancing in small steps and one large step gives the same state |
| `InteractionRules` | Observable preconditions, responses, action costs, and effects | A valid action works regardless of which sources the player has read |
| `OutcomeResolver` | Frozen consequences and reasons for each affected person | Four route combinations give the expected cast and decision choices |
| `AttemptController` | Start, pause, wait, resolve, retry, continue, and teardown | One active attempt and one terminal transition per run |
| `ProfileStore` | Versioned local record of accepted result and preferences | Retry never writes an outcome. Replay cannot replace an accepted result. |

**State flow**  
`Start → Active ⇄ Reading / Dialogue / Pause → Event → Aftermath → Decision`  
`Decision → Retry → Active` or `Decision → Continue → End card`  
`Pause → Confirm restart → Active`

Reading, dialogue, and pause return to the exact mode that opened them. The event can only occur through simulation advancement. Lock ordinary inputs during transitions. Keep the aftermath explorable without restarting the clock.

### Rules for timing, reset, and saves

1. Use integer simulation ticks and a single advance function for walking, idling, waiting, and committed actions. While active, accumulate elapsed time at a fixed rate. Let actor views interpolate between scheduled positions. Movement animation never decides whether a rescue succeeded.
2. Reading, choosing lines, pause, and loss of focus suspend automatic advancement. Commit one cost per completed exchange. Canceling or skipping presentation adds no extra cost. A choice that moves time past a deadline can fail even if started earlier.
3. Process events crossed by a time jump in order. At equal ticks, apply a finishing action, evaluate newly satisfied plans, close expired windows, then resolve the disaster. Finishing exactly at the cutoff counts. Reject duplicate commitments. At the event, stop remaining work and freeze the result.
4. Remember P’s warning and Q’s request for this attempt, including requests made before proof or preparation. Re-evaluate eligibility after each relevant change. Make a conditional refusal clear enough that the player knows the request still stands. Use the same rule for a direct approach and an out-of-order approach.
5. For the first implementation, reload the single scene on retry and create a new attempt from definitions. Clear subscriptions, queued callbacks, UI focus, player motion, consumed items, actor progress, sound loops, and lighting changes. Measure reset latency before building a faster reset path.
6. Store only preferences and the accepted result locally. Write the result only after explicit confirmation. A failed write keeps the player at the decision with a retry option. Replays are read-only for the accepted outcome. Provide a separate development-only profile for repeatable tests.

### First-person interaction and feedback

Start with WASD movement, mouse look, Shift to run, E to interact, Escape to back out or pause, and a clearly labeled wait control. Use a short camera ray with line-of-sight checks. Show a neutral verb and target only when reachable. Give interacting priority over movement while a panel is open. Restore pointer capture and input focus on close.

Use a small, consistent set of verbs for questions, warnings, requests, inspection, and offers of help. Separate subject selection from action where combining them would disclose a deduction. Make current possession of proof visible through the object or a contextual interaction. Give every essential sound a visual or subtitle equivalent. Provide adjustable text size, mouse sensitivity, and readable prompts from the first external build.

## 5. Build backlog

For each task, run `python tools/nw.py plan <id> --save`. Read or complete the [task specification and plan](../templates/task-record.md) in `docs/tasks/<id>.md` before dispatching independent work in parallel. Follow the [working agreement](../../AGENTS.md) even for small changes. Demonstrate each milestone exit in a standalone build from M1 onward. Record the build ID, observed result, and open defects in the same task file.

### M0 · Rehearse the day on paper · 2 days

- [x] **0.1** Compare pitches and emotional stakes. Select the setting and record evidence, inventions, identity, role limits, ordinary responsibility, historical concerns and the decision available at the end.
- [x] **0.2** Sketch the unchanged day and a loop with an opening place, shared meeting point, evidence source, resource and shortcut. Mark sightlines, walking times and how news reaches each person.
- [x] **0.3** Name the three people. Map relationships and story moments. Write a routine, belief, obligation, practical constraint, refusal and changed behavior for each. Reconcile the sketch.
- [x] **0.4** Trace clues, deductions and dialogue through unchanged, A, B and combined runs. Rehearse a missing source and a reasonable mistake, compare aftermaths and estimate production needs.

**Exit** The rehearsal accounts for why each person acts, which decisions affect them, and whether the timing works. Record any unverified premise before implementation.

### M1 · Walk the space · 3 days

- [x] **1.1** Create the project, verify tracked Unity files and ignore rules, save the prototype scene, and produce a Windows x64 smoke build immediately.
- [x] **1.2** Add a first-person character controller, gravity, collision, camera limits, input actions, pause, and cursor handling. Keep the camera steady.
- [x] **1.3** Block out the paper layout at human scale. Mark the four places with different silhouettes. Place a person, a readable object, and a usable prop.
- [x] **1.4** Implement focus, interaction range, occlusion, prompts, and input lock while reading. Measure walking and running times around both routes.

**Exit** Launch outside Unity, reach each place without getting stuck, interact with all three target types, and return to the start. The player cannot select a target through a wall.

### M2 · Close the loop early · 4 days

- [x] **2.1** Create the clock and attempt state. Add a development-only accelerated run, a manual step control, and a local event trace. Test time jumps and exact boundaries.
- [x] **2.2** Implement one placeholder warning and one action that relieves P’s duty. Evaluate in either order. Show P leave if both conditions hold in time.
- [x] **2.3** Resolve the disaster using a sound, lighting change, and short transition. Show P present or absent in the same place afterward. Add retry and voluntary restart.
- [x] **2.4** Run the baseline, rescue, and baseline again. Compare initial state, cues, and actor positions. Repeat at the full clock rate after accelerated testing.

**Exit** One person can be saved in a new build with no prior play. A failed attempt teaches something visible. Restarting after success produces the original day. Re-estimate the remaining work.

### M3 · Make the district learnable · 4 days

- [x] **3.1** Implement P, Q, and R with distinguishable silhouettes, names, activities, and short authored paths. Include the Q/R meeting and an alternate location after it.
- [x] **3.2** Add landmark-based directions, time cues, one shortcut, and a way to learn where a moved person went. Check corners, doors, and camera clearance.
- [x] **3.3** Place independent observations and repeatable testimony. Add a physical source the player can inspect or carry. Track its current location only once.
- [x] **3.4** Handle talking during a scheduled move, waiting through a meeting, and arriving late. Make the new location and changed circumstance apparent when dialogue closes.

**Exit** Follow each actor through a full day. Deliberately miss the meeting and recover its practical information elsewhere. No character walks through walls, duplicates, or remains interactable after leaving.

### M4 · Make the personal rescue believable · 5 days

- [x] **4.1** Replace the placeholder interaction with the opening relationship, optional daily task, and a reason to return. Make skipping the opening possible on first launch.
- [x] **4.2** Add questions, warnings, an offer to help, a mistaken claim, and a response that explains P’s refusal. Let the player perform the duty before discussing it.
- [x] **4.3** Implement exchange costs, confirmation of longer commitments, paused reading, text skipping, and safe cancellation. Give P a visible transition from staying to leaving.
- [x] **4.4** Add a quiet act of care and the aftermath detail that changes the meaning of a repeated line. Remove any dialogue option that states an unearned conclusion.

**Exit** A tester can explain what P believed, why P stayed, and what changed. Both action orders work without clue flags. The same decisions at different reading speeds have identical costs.

### M5 · Add the coordinated rescue · 5 days

- [x] **5.1** Give Q a credible reason for doubt. Implement physical proof and direct inspection as independent ways to establish belief. Make the check depend on the current world.
- [x] **5.2** Add the resource commitment, R’s dependency, the request to Q, the cutoff, and coordinated departure. Allow early preparation and late recovery while time remains.
- [x] **5.3** Implement four aftermath arrangements from frozen outcomes. Change presence, activity, resource state, and a spoken or environmental detail. Show what a late intervention missed.
- [ ] **5.4** Rehearse all four results on a clean profile. Verify the combined run is possible at walking speed. Compare time costs and check whether either route trivializes the other. Begin recruiting for M8.

**Exit** Both plans affect different people, work independently in either prerequisite order, and can coexist. The consequences are legible without a score. Re-estimate the verification and iteration budget.

### M6 · Finish the standalone experience · 4 days

- [x] **6.1** Add a start screen, concise controls, wait, pause, confirmed restart, quit, and an untimed aftermath decision. Explain exactly what retry and continue will retain.
- [x] **6.2** Persist an accepted outcome, display an end card, and permit a separate replay. Test first launch, relaunch, failed write, and read-only replay.
- [x] **6.3** Add adjustable text, contrast, sensitivity, and cue captions. Check keyboard focus, text wrapping, and the ability to read long content without advancing time.
- [x] **6.4** Replace ambiguous placeholder prompts, add restrained environmental sound and lighting, and remove development controls from the participant build.

**Exit** A player can complete the entire experience and relaunch it without editor tools or verbal instructions. Record the first feature-complete build.

### M7 · Verify and package · 3 days

- [ ] **7.1** Run the matrix in Section 6. Fix blockers and repeat affected tests after each fix.
- [ ] **7.2** Test a clean extracted build on the target PC. Record hardware, resolution, frame timing, reset duration, and any remaining issues.
- [ ] **7.3** Freeze the candidate, capture version and test results, prepare participant profiles, and book sessions including delayed returns.

**Exit** No known blocker, state leak, lost accepted result, or inaccessible critical information remains. The candidate can be tested without a developer.

### M8 · Observe, change, retest · 5 working days

- [ ] **8.1** Run the first round in Section 7. Separate navigation, comprehension, timing, motivation, and technical failures in the notes.
- [ ] **8.2** Rank failures by how often they block an informed choice. Revise the largest shared obstacle, then rerun affected technical tests.
- [ ] **8.3** Run fresh sessions on the revised build and delayed returns on the original build. Compare results by build ID.
- [ ] **8.4** Record a recommendation to proceed, revise, or reconsider the premise. Account for time spent and identify what would change the recommendation.

**Exit** The decision cites observed actions and participant explanations. Any remaining uncertainty has a specific follow-up test.

## 6. Verification

Write the rule tests alongside the features. Reserve M7 for running the complete suite and checking the standalone build. Keep development traces private and separate from the player interface.

| ID | Method | Exercise | Pass condition |
| --- | --- | --- | --- |
| T01 | Edit Mode | Validate the chapter definition and initial state | Every reference resolves. No proof, request, or departure carries over. |
| T02 | Edit Mode | Advance the same day using small ticks, a long wait, and a costly action | Identical ordered events and outcomes for equivalent commands. Each event fires once. |
| T03 | Edit Mode | Finish A and B one tick before, exactly at, and one tick after their own cutoffs | Before and equal succeed. After fails. The other plan is unaffected. |
| T04 | Edit Mode | Run neither, A, B, and both with all discovery history absent | Expected people and decisions match the four-row outcome matrix. |
| T05 | Edit Mode | Swap warning and duty, prepare before persuading, use each proof route, repeat requests | No sequence lock, duplicate resource, or second charge for an already completed commitment. |
| T06 | Edit Mode | Cross the disaster during a commitment, then submit another action | Resolve once. No effect from unfinished work or late input. |
| T07 | Play Mode | Read slowly, skip text, cancel, nest pause, switch window focus | No unplanned time advance or lost input focus. Each completed exchange costs once. |
| T08 | Play Mode | Start dialogue near a scheduled move, miss a meeting, and inspect a moved item | People and objects appear once in their correct locations. Old prompts disappear. |
| T09 | Play Mode | Restart during travel, while reading via pause, after a refusal, and from each aftermath | Starting state, positions, time, lighting, audio, cursor, and UI match a clean launch. |
| T10 | Standalone | Run ten consecutive retries alternating success and failure | No accumulating callbacks, cues, stale proof, duplicate actors, or increasing reset delay. |
| T11 | Standalone | Continue, relaunch, replay a different result, quit, and relaunch again | Only an eligible result can be accepted. The original accepted result remains intact. |
| T12 | Standalone | Simulate a failed save in a disposable test profile | No false confirmation or silent loss. The player can retry the write. |
| T13 | Standalone | Walk both routes with audio muted, large text, and no map | All essential cues, directions, and decisions remain accessible. |
| T14 | Standalone | Extract to a clean folder and launch without Unity running | Controls, all four results, restart, and quit work. No development skip or solution display is reachable. |

**Initial performance targets** Record the test PC before comparing builds. At 1920 × 1080, aim for a steady 60 fps during traversal and a return to player control within three seconds of restart. Measure frame times during the busiest movement and lighting change. Record the worst of ten restarts. Investigate long stalls and any repeated delay that discourages another attempt. These are prototype goals, not published hardware requirements.

**Block the test build** for a crash, soft lock, corrupted save, impossible route, wrong outcome, lost essential cue, or reset that changes the next attempt. Log cosmetic issues separately. A build that launches successfully still needs the fresh-profile route checks.

## 7. Playtests

### Recruit and run

Plan for four new players in round one and four different players in round two. Aim for a mix of familiarity with the event and first-person games. Invite two first-round players back after three to five days without a recap. Keep the original build for those returns. Schedule 45–60 minutes per new player and about 20 minutes per return.

1. Start a clean profile. Tell the player how to move, interact, pause, and stop. Give no history lesson, rescue objective, route, or explanation of the loop.
2. Observe without prompting through the first aftermath. Mark what the player tried before seeing an explicit suggestion, what they missed, and where a plausible action was unsupported.
3. Let them decide whether to retry, accept a changed result, or stop. For a forced return after an unchanged outcome, distinguish genuine interest from merely selecting the only progression button.
4. Observe the next attempt if they choose one. Record what changes in the opening minutes and whether they can explain the reason. Avoid interrupting timed play.
5. Ask the questions in the worksheet afterward. Record any facilitator help. Count a rescue reached with instructions separately from unaided progress.

Keep anonymous session notes locally. Use a build ID and participant code. Record active time separately from time spent reading. If a participant cannot proceed, note the point of failure before offering help. Ask before recording audio or video.

### Decide what to change

These are provisional decision rules for a small qualitative test. Use the second round to assess the revised build. Report raw counts, exceptions, and observations for each measure.

| Signal | Working threshold for the four fresh players in round two | First response if weak |
| --- | --- | --- |
| Independent reasoning | At least three explain a prediction using something they noticed before a line suggested the solution. | Remove revealing dialogue and strengthen observable cause and effect. |
| Usable agency | At least three try a self-directed action and understand the response, including a justified refusal. | Improve the response or support the missing plausible action. |
| Attachment | At least three describe a person’s concern and a choice it influenced. | Rewrite the everyday encounter and show more of its consequences. |
| Motivation to return | At least two voluntarily begin another attempt with a specific plan. Record informed acceptance separately. | Clarify the aftermath and shorten repeated setup. If players deliberately kept a rescue, investigate why before changing it. |
| Mastery | At least two returning players take a purposeful shortcut or change their approach and explain why. | Remove repeated prerequisites or give knowledge a stronger effect. |
| Decision clarity | Everyone offered a choice understands what retry and continue retain. | Revise the decision text and retest before expanding. |

If too few players see a choice or voluntarily retry, mark that signal inconclusive. Observe additional eligible players before drawing a conclusion. On delayed returns, check whether both players can relocate someone and recover an important fact unaided. Treat repeated confusion as a reason to revise landmarks or access to information.

**Proceed to one polished chapter** when the technical checks pass, the revised build shows the behaviors above, and no common obstacle requires facilitator guidance. **Revise the blockout** when players care but cannot express a reasonable plan, navigate, or understand the consequences. **Reconsider the central premise** if players understand the people and available choices across both rounds but consistently feel no reason to intervene or return.

## 8. Delivery

Package the work so another person can reproduce the test and understand the decision.

- [x] [Source snapshot](../tasks/7.2.md) with editor version, package lock, scene path, build instructions, and a clean profile procedure.
- [x] [Versioned Windows archive](../tasks/7.2.md) containing the complete build folder, a short controls sheet, and known issues. Keep solutions and developer tools out of the participant archive.
- [x] [Scenario worksheet](../chapters/first-playable.md) with sources, route timings, cutoff decisions, and all four observed aftermaths.
- [x] [Verification record](../chapters/first-playable.md#verify-the-candidate) listing T01–T14, build ID, test hardware, measured reset times, and outstanding defects.
- [ ] Anonymous playtest notes separated by build, a short summary of changes between rounds, and a decision with supporting observations.
- [ ] Actual effort by milestone and a revised estimate for the next step. Leave further eras uncommitted.

**First work session** Copy the worksheet, shortlist the two settings, and write the three people’s ordinary commitments. Before opening Unity, walk the unchanged day and both rescues on paper. A decision that cannot be explained on paper will be expensive to diagnose in a running scene.

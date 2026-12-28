# Phase 2 · One finished chapter

**Selected chapter · RMS Titanic, 14–15 April 1912.** [Where You Left Me](../chapters/titanic.md) is the working design. Local development is authorized in [separate milestone sessions](../tasks/titanic-sessions.md). Treat the [paper predictions](../tasks/phase-2-titanic.md) as hypotheses until tested. *What we owe* remains a gameplay prototype, with no cutscenes planned for it.

**Question for the slice** · Does seeing someone do something ordinary make a player remember them and choose differently on a return? Compare the reason for a decision with how the player describes the scene. Liking the film alone cannot answer that question.

**First playable target** · Guide Ada onto a boat. Watch the ship go down from the water. Find her with Alf on *Carpathia*. On a second run, start the same crossing one second later and find Alf reaching for you instead. The player can walk the room, hear what happened and read who lived and died before choosing what to keep.

**Intel Iris Xe performance** · Target sustained **60+ FPS** at every supported resolution, including 1280 × 720 and 1920 × 1080. Keep that minimum across future crowd studies and gameplay. Report frames over 16.67 ms alongside average FPS so dips remain visible.

## Production order

**Current handoff** · The user has chosen to start Titanic while the [Phase 1 Windows checks](../tasks/7.2.md) and [player decision](../tasks/8.4.md) remain open. Revisit assumptions about navigation, attachment and retry as that evidence arrives. Recruitment requires separate authorization. The [worksheet](../chapters/titanic.md) owns rules, sources, dialogue and timings. Keep the Phase 1 numbered backlog intact.

This order supersedes the earlier instruction to wait for Phase 1 in worksheet S20. Each delivery ends with something the team can play. Create focused [task records](../../AGENTS.md) as work starts. Keep the first failing comparison and an unchanged control with each fix.

| Delivery | Work that can start together | Evidence to move on |
| --- | --- | --- |
| **1 · Ada at the lamp** | Review the fiction and build the [first experiment](#first-experiment). | A guide action changes one fate. Watch and skip agree. Record cost, unclear cues and whether the gesture is worth retaining. |
| **2 · From the stair to the boat** | After 1, the historian and level designer verify both landings and the aft loading area against period plans. The writer settles what Ellis knows and the [rules behind retry](../design/game-concept.md#the-mystery-behind-the-loops). Engineering tests the two intervals. Block out the reviewed spaces, then join them to Ada’s crossing. | On a fresh Windows build, find Alf from either direction or relay at the turn. Miss the reunion and still save Ada by bringing the witness. Play through the sinking, explore, retry and reproduce the previous start. |
| **3 · Everyone accounted for** | After 2, add Ivy’s assistance, George’s doors and both ways to relieve him. In parallel, write the eight room variations and test storage against frozen examples. Integrate one rescue at a time. | Demonstrate the [full comparison](#rescue-checks), seven eligible results, the retry-only loss and recovery from a failed write. Record walking times and first divergence from paper. Resolve broken routes before finish work. |
| **4 · Finished chapter** | After 3, artists finish approved spaces, clothing, rigs, hands and props. Directors stage the five [sequences](#sequence-list). Sound and UI owners test attribution, readable captions and overlapping calls together. | Reopen each integrated revision and walk its affected routes. Verify contacts, framing, performance on named hardware, onboarding, pause, interruption, skip and return to play. Recheck an unaffected branch after each change. |
| **5 · Private Windows candidate** | After 4, QA freezes and extracts the package. Prepare the comparison and obtain authorization before contacting anyone. Begin player sessions only after technical verification. | Record [G07 and G08](../design/scenario-creation.md#quality-checkpoints) separately for Titanic. Deliver test evidence, remaining defects, measured costs and a recommendation to revise, gather evidence or scope Phase 3. |

## First experiment

**Budget · 4–7 person-days within delivery 1.** Use a short deck path between the entrance and the lamp, temporary figures, receiving hands, a view from the boat and a few chairs on the rescue ship. Use a test-only start with Ada already reunited downstairs. Keep Ivy and George lost in both versions so the decision changes too. Alf and Ellis always live. Leave disk saves, finished assets and the full stair out of this experiment.

1. **Agree on the comparison.** The chapter writer and historical reviewer distinguish the fictional deadline and composite loading party from documented history. Trace the full skip on paper. Brief the director on the hand warming in the opening and the two possible returns on *Carpathia*.
2. **Work in parallel.** The simulation engineer writes a failing test for receiving Ada at the deadline, then implements the 30-second guide and one resolution. The director and artist board and time the three gestures with temporary captions. The Unity integrator tests camera handoff and first input in a disposable scene. Follow the [cutscene stages](../engineering/cutscenes.md#production-stages) through rough spatial layout.
3. **Join action to consequence.** The integrator connects the interaction to the simulation and shows the correct greeting and account. QA varies only when the player starts the guide. Times below are seconds after 01:20. Use controlled inputs for exact boundaries and a separate ordinary walk to check readability.

| Start guiding | Arrival | What the player can verify |
| --- | --- | --- |
| +79 or +80 | +109 or +110 | The steward takes Ada’s arm. Alf warms Ada’s hands. The account confirms three survivors and names Ivy and George as dead. Retry and Continue are available. |
| +81 | +111 | The crossing finishes after the line moves on. Alf takes Ellis’s hands. Ada is also named among the dead. Only retry is available. |

Cancel before confirming for zero cost. On confirmation charge the crossing once, including movement. Watch, then skip from the same starting state with sound off. Look away during boarding. Check that the first input works, no skip confirms a choice, and both versions still allow exploration and a later account naming all five. Stop at decision availability. Use test resets only here.

**Decision after the experiment** · If watching changes a fate, fix clock ownership first. If the account is necessary to tell which person boarded, restage the handover and try again. If the gesture obscures control, play it during exploration. Record observations separately from assumptions about new players. Reprice delivery 2 before expanding the set.

## Unity development

Work inside `NeverwasPrototype/` under the [existing ownership rules](../engineering/architecture.md). The Unity integrator owns scenes, imports and builds. Run Unity sequentially. Add only what the next playable delivery needs.

| Current dependency | Proposed work and regression control |
| --- | --- |
| [Day](../../NeverwasPrototype/Assets/Neverwas/Runtime/Simulation/Day.cs) ends London at 720 seconds. | Give Titanic a separate pure C# attempt. One clock handles 00:20–00:28, the jump to 01:20, six playable minutes and later events. Resolve arrivals before tied departures. Freeze commitments once at +360, then resolve survival. Views consume the result even when skipped. Compare ticks, paid actions and long waits. |
| [AttemptController](../../NeverwasPrototype/Assets/Neverwas/Runtime/World/AttemptController.cs) creates the London district. [Walker](../../NeverwasPrototype/Assets/Neverwas/Runtime/World/Walker.cs) assumes 3.2 m/s. | Make a Titanic scene and adapter. Trial the existing movement, focus and first-frame safeguards. Measure the turn, child sightline, occlusion, stairs and escorted pace both ways. A ten-second leg at that speed covers 32 metres. Revise paper costs if measured geometry disagrees. Keep landmarks usable without a map, prior discovery or audio. |
| [ProfileStore](../../NeverwasPrototype/Assets/Neverwas/Runtime/Persistence/ProfileStore.cs) records a London result. [MakePlayer](../../NeverwasPrototype/Assets/Neverwas/Editor/MakePlayer.cs) selects the London scene. | Use a distinct versioned Titanic record and explicit build target with separate output. Only Continue writes the five fates, both stair results and escort and relief choices together. With disposable profiles, reopen both chapters and confirm the original London result and build still work. |

## Rescue checks

Use the [worksheet rehearsals](../chapters/titanic.md#3-route-rehearsal) as predictions. Adapt [T01–T14](./prototype-plan.md#6-verification) to this chapter. Record new results for the exact revision tested.

**Delivery 2** · From 00:20 test the signal, upstairs report and 45-second relay. Compare a reunion with no deck help against a missed reunion followed by a successful rescue. Early departure must still grant the full deck interval. Retry returns to the foot of the stair with both doors unanswered and every promise cleared.

**Delivery 3** · Cross reunion yes/no with early assistance for Ivy yes/no. For each of the four starts, independently choose the on-time or late action in each row below. Assert the identities in the room, the account and available decisions for all 32 combinations. Expect 28 eligible and four retry-only. Also run one second early at each boundary.

| Vary one person | Last successful start / first miss | Required completion |
| --- | --- | --- |
| Ada | +80 / +81 with reunion, +50 / +51 to fetch the witness and guide her otherwise | Received by +110 |
| Ivy | Begin crossing at +150 / +151, even if she arrived at +135 | Received by +210 |
| George | Collect the order and relief at +220 / +221 | Personally ordered aboard by +300 |

Use these times for deterministic tests. Walk the routes separately. Rescue all three on a first attempt without helping downstairs. Then help both downstairs and do nothing on deck. Compare personal escort with finishing both doors, and taking George’s post with finding relief. Interrupt a crossing and resume without paying twice. Check whether the 70-second combined stair route makes players ignore George. Investigate why before changing costs or access.

**Deliveries 3–5** · Fail a write on purpose. Keep the same account and decision, with no epilogue. Retry the write, relaunch, replay with opposite fates and reopen the original result. Verify all seven accepted letter variants. In the extracted candidate repeat ten alternating retries, muted and large-text walks, missed meetings, reversed orders, full skips and clean launch without Unity or test shortcuts. Compare the [cutscene handoffs](../engineering/cutscenes.md#review-in-the-player) against the worksheet’s S20 states.

**Player comparison** · Use fresh profiles. Observe unaided play with and without viewing, noting assistance and spoilers separately. Before naming the gesture, ask who survived, how they know, who they looked for and why they changed course or kept a result. Record skip points, time to regain control and confusion. If skipping hides a cause, restore the evidence in play and retest. Keep raw notes under ignored `Local/`.

## Effort and scope

Provisional person-days drawn from [S19](../chapters/titanic.md#4-build-record). The columns divide the same work by delivery. Calendar duration depends on staffing, reviews and player availability. No Titanic effort has been measured.

| Discipline | 1 · Ada | 2 · Stair | 3 · Rescues | 4 · Finish | 5 · Verify | Total |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Research and writing | 1 | 5–9 | 1–2 | 1–2 | 0 | 8–14 |
| Engineering | 1–2 | 10–17 | 9–15 | 3–6 | 1–2 | 24–42 |
| Environment | 0 | 5–9 | 3–5 | 12–22 | 0 | 20–36 |
| Character art | 0 | 2–4 | 2–4 | 15–29 | 0 | 19–37 |
| Direction and animation | 1–3 | 4–7 | 6–10 | 34–65 | 0 | 45–85 |
| Sound and captions | 0 | 1–2 | 2–3 | 7–13 | 0 | 10–18 |
| QA | 1 | 3–5 | 4–7 | 3–5 | 5–10 | 16–28 |
| **Total** | **4–7** | **30–53** | **27–46** | **75–142** | **6–12** | **142–260** |

At each delivery log actual effort, rework and reuse failures. Re-estimate if movement, input or save behavior needs rebuilding. Protect all three rescues, free exploration and clear named consequences. Share staging across outcomes, reuse crowd poses and show the sinking with a distant hull and lights before adding detail. Leave the rest of the ship, fluid simulation and campaign tooling outside the slice.

## Sequence list

The durations are initial editing experiments in screen time. Trim against the playable route, especially on repeat attempts. A scene can be a single shot. Essential information must remain available in the world.

| Moment | What the player sees | Trigger and return | First timing pass |
| --- | --- | --- | --- |
| Opening | Establish place, everyday work and a relationship. End looking toward a recognizable landmark. | Before first control, skippable immediately. Start the clock on control. Retry goes straight to the same playable start. | 45–90 s |
| Personal moment | One small gesture or reaction that makes a person's concern clear. | After a voluntary exchange. Charge the action once and return to the same interaction state. Keep walk-away greetings optional. | 5–15 s |
| Disaster | Show the sinking from Ellis’s boat. Read the committed embarkations. | After the simulation resolves the event once. Lead into the matching aftermath. | 20–40 s |
| Aftermath | Show a changed routine and its cost. Reuse the framing where it makes an absence legible. | Explore Carpathia without a timer. A later account names every survivor and death among the principals before the decision, including on a full skip. | 30–60 s |
| Epilogue | Show the later consequence of the choice the player kept. Separate fictional inference from documented history. | After successful explicit acceptance. Finish or skip to the chapter end. A failed save remains at the decision. | 45–90 s |

**Exit evidence** · A new player can complete the chapter independently. The team can demonstrate every outcome, an immediate retry and an unchanged recorded result after replay. Attach a review by build and revision, outstanding defects, and actual effort for research, writing, art, implementation and verification. For cutscenes separate shared setup, unique shots, performance and audio work, rework and tests per branch. Report what another variant would cost and which assumptions still need a second chapter to test.

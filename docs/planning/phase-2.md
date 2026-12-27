# Phase 2 · One finished chapter

**Planning only.** Start production after the [Phase 1 decision](./roadmap.md#decide-after-playtesting). The chapter choice stays open. *What we owe* remains a gameplay prototype, with no cutscenes planned for it.

**Question for the slice** · Does seeing someone do something ordinary make a player remember them and choose differently on a return? Compare the reason for a decision with how the player describes the scene. Liking the film alone cannot answer that question.

## Production order

1. **Choose the chapter.** Review player evidence, the [rules behind the loops](../design/game-concept.md#the-mystery-behind-the-loops), sources, invented details, access, deadlines and viable outcomes. The chapter writer and historical reviewer agree on what the player may see at each point. Identify the personal detail worth repeating and a route that still works if every scene is skipped.
2. **Prove one relationship cheaply.** The director and artist board its setup and two contrasting payoffs. Time a rough cut with captions and temporary poses. In parallel, test a single camera handoff in a disposable Unity scene. Integrate the same two versions into the blockout. Check what changed, what stayed fixed, and the first input after skipping. Revise framing or remove an interruption before commissioning finished assets.
3. **Build the chapter around the approved shots.** Arrange the five sequences below. Establish landmark views and first-person interactions alongside character rigs, clothing, prop contact, environments and lighting. The Unity integrator binds one revision at a time. Test the full route in rough form, including a failed intervention and a retry. Finish animation, expressions, sound, effects, captions and onboarding once timing and branch coverage hold.
4. **Verify the packaged slice.** Use the [cutscene checks](../engineering/cutscenes.md#review-in-the-player). Repeat fresh-save, alternate-order, missed-meeting, muted, reset, replay and unaided runs. Revisit any moment that hides a cause, reveals the solution, changes an opportunity or makes a player sit through repeated setup.
5. **Decide what to carry forward.** Compare unaided play with and without viewing, recording assistance and spoilers separately. Ask after play who mattered, what they wanted and why the player changed course or kept a result. Record skip points, time to regain control and signs of confusion. Revise and retest if play depends on watching. Use measured costs to scope Phase 3.

## Sequence list

The durations are initial editing experiments in screen time. Trim against the playable route, especially on repeat attempts. A scene can be a single shot. Essential information must remain available in the world.

| Moment | What the player sees | Trigger and return | First timing pass |
| --- | --- | --- | --- |
| Opening | Establish place, everyday work and a relationship. End looking toward a recognizable landmark. | Before first control, skippable immediately. Start the clock on control. Retry goes straight to the same playable start. | 45–90 s |
| Personal moment | One small gesture or reaction that makes a person's concern clear. | After a voluntary exchange. Charge the action once and return to the same interaction state. Keep walk-away greetings optional. | 5–15 s |
| Disaster | Show the event from a plausible position. Avoid showing unseen routes or assigning fates. | After the simulation resolves the event once. Lead into the matching aftermath. | 20–40 s |
| Aftermath | Show a changed routine and its cost. Reuse the framing where it makes an absence legible. | Read the frozen result. Yield to untimed first-person exploration before the decision. | 30–60 s |
| Epilogue | Show the later consequence of the choice the player kept. Separate fictional inference from documented history. | After successful explicit acceptance. Finish or skip to the chapter end. A failed save remains at the decision. | 45–90 s |

**First production task** · Once the Phase 2 chapter is selected, choose a relationship from its story. Use [the cutscene workflow](../engineering/cutscenes.md) to test how a familiar gesture changes across two outcomes. If players miss the difference, revise the staging before extending the scene.

**Exit evidence** · A new player can complete the chapter independently. The team can demonstrate every outcome, an immediate retry and an unchanged recorded result after replay. Attach a review by build and revision, outstanding defects, and actual effort for research, writing, art, implementation and verification. For cutscenes separate shared setup, unique shots, performance and audio work, rework and tests per branch. Report what another variant would cost and which assumptions still need a second chapter to test.

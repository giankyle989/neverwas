# Previous roadmap · archived

> **Archive.** For current work use the [project roadmap](../planning/roadmap.md).

London and Titanic retain their original verification notes. Use the [current roadmap](./roadmap.md) for new decisions.

## Phase 0 · Review the browser prototype and setup

Use the [Phase 0 record](../tasks/phase-0.md) to distinguish what the team observed from what the [concept](../design/game-concept.md) describes. Run the first two checks in parallel.

1. **Lead and playability reviewer.** From the same starting state, compare leaving a situation alone with intervening. Record the route, travel time, clock behavior during interaction, outcome and state after retry. If the build is unavailable, record the failed step and how to repeat it. Leave unobserved behavior open.
2. **Verification engineer.** Run `python tools/nw.py status`, preview the next task with `python tools/nw.py plan` and run the [repository checks and harness tests](../engineering/development-guide.md#verification-by-change). Confirm strict review rejects missing evidence in a disposable fixture.
3. **Project writer and lead.** Map open questions to the [backlog](./prototype-plan.md#5-build-backlog). Measure walking and interaction in 1.4, compare outcomes and retries in 2.4, and test navigation without a minimap or automatic journal in [T13](./prototype-plan.md#6-verification).

**Exit reached.** Setup and the [browser retest](../tasks/phase-0-retest.md) are recorded. The browser clock sometimes stalled after Start fresh. Compare fresh and restarted Unity attempts independently.

## Phase 1 · First playable Unity prototype

**Does getting to know these people make players want to live through the same day again?** Start with three people, two interventions, four aftermaths, and 10–15 minutes of active play per attempt. Treat these as hypotheses.

Follow the links to the numbered tasks. Effort is cumulative in focused person-days. Allow **35 days through evaluation plus 7 in reserve**. Participant availability can extend calendar time. Re-estimate after M2 and M5 using actual effort.

| Milestone and tasks | By day | What to build and demonstrate |
| --- | ---: | --- |
| [M0 · 0.1–0.4](./prototype-plan.md#m0--rehearse-the-day-on-paper--2-days) | 2 | Rehearse the day. Explain each person’s decisions and show that the routes fit the clock. |
| [M1 · 1.1–1.4](./prototype-plan.md#m1--walk-the-space--3-days) | 5 | Create `NeverwasPrototype/` at the repository root. In a Windows build, reach all four places, interact with a person, document, and prop, and return. Walls block interaction. |
| [M2 · 2.1–2.4](./prototype-plan.md#m2--close-the-loop-early--4-days) | 9 | Save one person on a fresh profile. Compare the aftermath with a failed rescue. Retry and reproduce the original day before adding more people. |
| [M3 · 3.1–3.4](./prototype-plan.md#m3--make-the-district-learnable--4-days) | 13 | Follow three daily routines using landmarks. Miss a meeting and recover its essential information elsewhere. |
| [M4 · 4.1–4.4](./prototype-plan.md#m4--make-the-personal-rescue-believable--5-days) | 18 | Show why someone believes a warning yet stays. Let the player take over their duty before or after warning them. Reading speed must leave the cost unchanged. |
| [M5 · 5.1–5.4](./prototype-plan.md#m5--add-the-coordinated-rescue--5-days) | 23 | Prove both plans work independently on a fresh profile and together at walking speed. Show all four outcomes without a score. Begin arranging playtests. |
| [M6 · 6.1–6.4](./prototype-plan.md#m6--finish-the-standalone-experience--4-days) | 27 | Finish unassisted, accept a changed result, relaunch, and replay without overwriting it. Record the feature-complete build. |
| [M7 · 7.1–7.3](./prototype-plan.md#m7--verify-and-package--3-days) | 30 | Run [T01–T14](./prototype-plan.md#6-verification). Resolve blockers, lost results, reset failures, and inaccessible cues. Freeze the tested package. |
| [M8 · 8.1–8.4](./prototype-plan.md#m8--observe-change-retest--5-working-days) | 35 | Run two blind rounds with a revision between them. Test delayed returns on the original build. Deliver the [evidence and recommendation](./prototype-plan.md#8-delivery). |

### Decide after playtesting

Use the [playtest criteria](./prototype-plan.md#decide-what-to-change) and record observations by build. A player who understands the trade-off and keeps an imperfect rescue has made a meaningful choice. Track that separately from voluntary retries.

- **Retain the working assumptions after testing** when technical checks pass and players independently reason, care about specific people, and use memory to change their approach.
- **Revise and retest** if people care but cannot navigate, act on a reasonable idea, or explain the result. Return to the affected milestone, repeat its checks, then retest with new players.
- **Gather more evidence** if too few players reached a decision or tried again to assess the behavior.
- **Reconsider the premise** if players understand their options across both rounds yet consistently feel no reason to intervene or return. Pause expansion and identify the next experiment.

## From one chapter to release and support

### Phase 2 · Finish one chapter

Use the [Phase 2 plan](./phase-2.md) and [production checklist](./phase-2-tasks.md). Test a familiar gesture across breakfast and evacuation before finishing performances. Verify a first-attempt safe crossing and a useful rescue after a late warning. Compare watching and skipping each sequence, then measure the cost of the chapter and its variants before scoping Phase 3.

### Phase 3 · Establish production costs and tools

Separate chapter definitions from attempt state using the [architecture guide](../engineering/architecture.md). Trial a second scenario with different obligations and deadlines. Automate route, reset, and acceptance checks. Prove that replaying an earlier chapter preserves the recorded campaign outcome. Estimate each proposed era and narrow the campaign to what the team can produce and verify.

### Phase 4 · Build the campaign

For each approved chapter, research the event, rehearse interventions, build a playable version, observe fresh players, and finish the chapter. Test transitions and save recovery as each chapter joins the campaign. Run from a new profile to the final decision with different accepted outcomes. Resolve missing consequences and progression blockers before freezing content.

### Phase 5 · Prepare the release

Confirm the distribution platform and supported hardware. Test complete runs, upgrades from earlier supported saves, controls, readability, performance, and recovery on clean machines. Prepare accurate store materials, credits, release notes, and a rollback procedure. Retest the exact package selected for release.

### Phase 6 · Launch and maintain

After release approval, publish the verified package and check a fresh install through the chosen distribution channel. Prioritize crashes, lost saves, and blocked progression. Reproduce each issue on the affected build, add a regression check, and verify the update against existing saves. Record remaining issues and decide whether further support work is needed.

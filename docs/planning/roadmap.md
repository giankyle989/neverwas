# NEVERWAS project roadmap

**Now · Phase 2, Before Midnight** · Start with [A01, the warning route](./phase-2-tasks.md#a--historical-foundation). Follow the [full chapter task list](./phase-2-tasks.md) using the [approved defaults](./phase-2-decisions.md). Collect alternatives in the debug menu throughout development for [one hands-on test at the end](./phase-2-tasks.md#final-hands-on-test). Benchmarking has ended. The five Titanic deliveries in `nw.py status` describe the earlier candidate. Phase 1 verification remains open.

**Phase 1, M7 · Verify the Windows prototype.** [What we owe](../chapters/first-playable.md#4-build-record--m6m8) is playable. The [technical matrix](../tasks/7.1.md) tracks the remaining release checks. Keep G07 open until the extracted candidate passes. [M8](../playtesting/sessions.md) needs authorized players and delayed returns.

[Pick up work](#pick-up-work) · [Project timeline](#project-timeline) · [Prototype milestones](#phase-1--first-playable-unity-prototype) · [After playtesting](#decide-after-playtesting) · [Production through support](#from-one-chapter-to-release-and-support)

## Pick up work

From the repository root, run `python tools/nw.py status` for context. Read the [project record](../project-record.md) and choose the relevant list. For new work prepare and verify the [task worktree](../engineering/workflow.md#task-worktrees) before running the matching save command there.

- **Before Midnight** · Take the next authorized ID from the [Phase 2 checklist](./phase-2-tasks.md). Use a descriptive brief, area and slug. For A01 use `python tools/nw.py plan --brief "Trace the Before Midnight warning route" --area scenario --scenario G02 --save bm-a01-warning`.
- **Phase 1** · Use `python tools/nw.py plan --save` for the first unfinished numbered prototype task.

Read the specification, plan and latest handoff in the saved record under `docs/tasks/`. Refine the assignments and checks before [dispatching the team](../../AGENTS.md).

**First milestone · M0 · Paper rehearsal**

[What we owe](../chapters/first-playable.md) is the working design. Keep it with the [scenario reviews](../design/scenario-creation.md#quality-checkpoints). G07 still requires a tested Unity candidate at 7.3. G08 depends on players at 8.4.

1. [0.1](../tasks/0.1.md) compared London and Halifax. The prototype uses a fictional tailor’s household in London on 2 September 1666.
2. [0.2](../tasks/0.2.md) and [0.3](../tasks/0.3.md) put Nell, Will and Joan on a four-place walking loop. The rail, hoist, shears and posts must work from both directions.
3. [0.4](../tasks/0.4.md) records the four outcomes and costs. Compare those predictions against the standalone walks in S20.

**Current delivery · M1–M6 implemented, M7 under review**

Run the Windows player with the [controls](../playtesting/controls.txt). Finish the [normal-speed comparison](../tasks/2.4.md) and [release checks](../tasks/7.2.md). The [two timed combined walks](../chapters/first-playable.md#g07--s20-playable-prototyping) used the split gate on return. Recheck the longer return without the gate. Keep [recruitment](../tasks/5.4.md) and [booking](../tasks/7.3.md) pending authorization. The [M8 decision](../tasks/8.4.md) depends on fresh observations and a revision comparison.

## Project timeline

Keep the [first playable schedule](./prototype-plan.md#2-schedule) separate from the [original Titanic estimate](./phase-2.md#effort-and-scope). Price the new proposal from its own rehearsed routes and cast. Later phases describe a proposed path. Chapter count, distribution platform, price, and launch date remain open.

| Phase | Deliverable | Evidence needed to move on |
| --- | --- | --- |
| [0 · Earlier prototype and setup](#phase-0--review-the-browser-prototype-and-setup) | Browser experiment and project harness | Verify setup and assign each unanswered gameplay question to a first playable check. |
| **1 · First playable** | A private Windows build of one historical day | Blind playtests show whether knowing someone changes what the player chooses to do. Use the [M8 decision](#decide-after-playtesting) to revisit the assumptions carried into Titanic. |
| [2 · Vertical slice](#phase-2--finish-one-chapter) | One finished chapter with in-engine cutscenes | New players can finish unaided, including when skipping scenes. The team can cost another chapter and its variants. |
| 3 · Production foundation | Reusable chapter systems and a scoped campaign | A second scenario can use those systems. The team has a costed chapter list and a tested way to carry outcomes forward. |
| 4 · Campaign production | A complete playable campaign | A fresh profile can reach the ending. Earlier choices have the intended consequences across chapters. |
| 5 · Release preparation | A tested release candidate | Clean installation, upgrades, saves, accessibility, and performance pass on the chosen target machines. |
| 6 · Launch and support | A verified public build and a maintenance process | Players can install, play, and update safely. The team can reproduce defects and recover from a bad update. |

## Phase 0 · Review the browser prototype and setup

Use the [Phase 0 record](../tasks/phase-0.md) to distinguish what the team observed from what the [concept](../design/game-concept.md#phase-0--existing-browser-prototype) describes. Run the first two checks in parallel.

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

## Hand off the next task

Run the [checks for the change](../engineering/development-guide.md#verification-by-change) and update the same task file with results and the next action. Record verified completion in the [Before Midnight task list](./phase-2-tasks.md) or the [Phase 1 numbered backlog](./prototype-plan.md#5-build-backlog) as appropriate. Link the saved record from the [project record](../project-record.md) at milestone decisions and when work is interrupted.

When a milestone changes, update the opening summary with the next deliverable. When a new phase is approved, link its task plan here. The current `status` and `plan` commands read the prototype backlog through M8.

# NEVERWAS roadmap

**Current prototype · [The Last Letter](../tasks/visual-foundation.md)**

A clerk waits behind a post office counter. A sealed letter sits between you. Send it or slide it back. Try again and watch where the clerk looks. The [post office](../../art/letter-office.md) and [clerk](../../art/letter-clerk.md) establish the [semi-realistic art standard](../design/art-bible.md#picture-and-space). One room lets us judge the character, light, materials and interface together before committing to a full chapter.

## Pick up work

Open `NeverwasPrototype/Assets/Neverwas/Scenes/LetterRoom.unity` and press Play. Use WASD to walk, mouse or arrows to look, 1 to dispatch the letter, 2 to return it, R to retry and Esc to pause or resume. This study never saves a campaign outcome.

Use `python tools/nw.py status` for the current record. Check [task ownership](../engineering/workflow.md#task-worktrees) before writing. See the [build instructions](../../README.md#play-the-prototype) for a private Windows build.

## Project timeline

| Stage | What changes | Evidence for moving on |
| --- | --- | --- |
| **Now · Visual prototype** | Verify how far we can simplify the clerk while preserving the semi-realistic look. | Review matched doorway, counter, choice and retry views. Confirm that the clerk’s gaze, seal and destination read in motion and on the target hardware. |
| Production foundation | Apply the approved approach to another character and location. | Measure art and runtime costs, rehearse a full historical decision, and test whether understanding someone changes the player's next choice. |
| Campaign | Build approved historical chapters and connect their consequences. | Finish from a fresh profile and verify that replay preserves accepted outcomes. |
| Release and support | Verify the package, launch and maintain it. | Check installation, upgrades, accessibility, performance, save recovery and rollback on supported machines. |

The prototype now includes the visual work previously scheduled as a separate vertical slice. The [London](./prototype-plan.md) and [Titanic](./phase-2-tasks.md) checklists and [previous roadmap](./previous-roadmap.md) are historical references. The two old implementations were removed. Use revision `223ae24` for their source and tests. The independent Passage benchmark has no role in this room. Unfinished tests remain unverified.

## Visual review

Use the [art bible](../design/art-bible.md) and [clerk mesh provenance](../../art/letter-clerk.md). Compare the same field of view and resolution across revisions.

- **From the doorway** check whether the face and sealed envelope draw attention before the shelves. Keep the cool window and warm brass lamp distinct.
- **At the counter** inspect the eyes, hands, collar and letter edge from both sides. Check for floating props, intersecting forms and text covering the choice.
- **After each action** follow the letter to the tray or the clerk. Retry must restore the original framing, gaze and letter. Repeat with keyboard input alone.

The creator selected semi-realism in [The Last Letter](../tasks/letter-realism.md). Record the camera distance, visual trade-offs and measured cost of each optimized version. A successful build alone cannot establish readability.

## Decide after playtesting

Use the [playtest criteria](./prototype-plan.md#decide-what-to-change) and record observations by build. A player who understands the trade-off and keeps an imperfect rescue has made a meaningful choice. Track that separately from voluntary retries.

- **Retain the working assumptions after testing** when technical checks pass and players independently reason, care about specific people, and use memory to change their approach.
- **Revise and retest** if people care but cannot navigate, act on a reasonable idea, or explain the result. Return to the affected milestone, repeat its checks, then retest with new players.
- **Gather more evidence** if too few players reached a decision or tried again to assess the behavior.
- **Reconsider the premise** if players understand their options across both rounds yet consistently feel no reason to intervene or return. Pause expansion and identify the next experiment.

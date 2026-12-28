# Cutscenes for a playable chapter

Start with the current chapter and its sequence inventory. For Before Midnight use the [BM01–03 storyboard beats](../chapters/before-midnight-art.md#cutscene-inventory-and-storyboard-beats). The [archived Phase 2 sequence list](../planning/phase-2.md#sequence-list) covers Where You Left Me. The useful unit of work is a transition from a known player state, through a performance, back to an equally clear state. Give each sequence a stable ID. Share shots when a change in cast or gesture is enough to tell the story.

## Production stages

Use [one brief](../templates/cutscene-brief.md) in the task record. For a revision, begin where an assumption changed. A caption retime may need another edit and playback check. A different survivor can affect every shot. Keep one unaffected comparison in either case.

| Stage | Work and owner | Evidence before moving on |
| --- | --- | --- |
| 1 · Intent | Director identifies the person, the question the player should carry away and why a cut helps. | A one-sentence pitch plus the playable alternative. Keep an encounter under player control if an interruption adds nothing. |
| 2 · Script and branches | Director marks actions, lines, silences, visible costs, entry facts, exclusions and return for each variant. | Match every branch to chapter evidence. Flag historical uncertainty, hidden knowledge and facts that can vary within one outcome. |
| 3 · Storyboard | Artist sketches the last playable view, decisive gesture, reaction and next playable view. | Numbered panels with eyelines, screen direction, blocking, reachable props, caption space and the reason for each cut. |
| 4 · Animatic | Artist times the panels with temporary dialogue or reading intervals and sound cues. Director trims the edit. | Watch the rough sequence muted and at speed. Time the return to control. Compare a changed and an unchanged beat before committing to performance work. |
| 5 · Spatial layout | Artist stages proxy bodies, camera, contact points and lighting in the agreed layout. Unity integrator tests the handoff with stand-ins. | Check sightlines, crossing the camera axis, scale, safe framing and the actual entry and exit pose. Demonstrate skip with the blockout. |
| 6 · Performance | Artist specifies body mechanics, contact, reaction, facial timing and prop continuity. Assigned asset owners supply the approved takes or keyframes. | Review weight transfer, hand contact, eye focus and reaction timing from the shot camera. Record take IDs and affected variants. |
| 7 · Engine assembly | Unity integrator binds each variant to current scene objects and the controller's playback and cleanup paths. | Reopen the saved scene. Trace watch, skip and interruption on matching inputs. Inspect gameplay immediately after the cut. |
| 8 · Finishing | Artist and director review the edit with final lighting, effects, sound mix, subtitles and captions. Integrator applies scene changes. | Check quiet cues, muted comprehension, cut timing, readable text and reduced camera movement on target displays. Recheck all variants using a changed shot. |
| 9 · Delivery | Independent reviewer compares the packaged player to the brief. Lead reconciles findings and records effort. | Attach build, revision, shots, paths tested, findings and untested cases. Separate observed player reactions from predicted ones. |

**Review points.** After 2, agree on what may change. After 4, decide if the moment reads. After 5, prove the transition before polishing. After 9, accept only demonstrated behavior. Stop at the requested deliverable and label the rest untested. For a timing proposal, list durations as estimates until there is a timed artifact.

## Research behind the order

These are project choices adapted from production examples. The studio pipelines differ in scale and tooling.

- [Avalanche Studios at GDC](https://media.gdcvault.com/gdc2019/presentations/Venisky_Brian_MaximizingAnimationAnd.pdf#page=64) put boards and timed editing ahead of capture and rig work. Spend an early review on timing while changes still cost a few panels.
- [Guerrilla's layout team](https://blog.playstation.com/2023/10/04/horizon-forbidden-west-complete-edition-arrives-oct-6-on-ps5-bringing-the-characters-to-life/) combined performance, dialogue and environment geometry to choose where to look. Try stand-ins in the actual space before deciding a close-up will work.
- [Supermassive's branching production](https://blog.playstation.com/?p=211589) shows how much material one playthrough can miss. Count unique shots once, track every branch that uses them and budget a separate verification pass for each path.
- [Unity's storytelling tools](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/feature-sets/gameplay-storytelling-feature) and [Timeline assets and instances](https://docs.unity3d.com/Packages/com.unity.timeline@1.8/manual/tl-overview.html) inform the proposed split between reusable editing and scene bindings. Check the saved instance as well as the edit.
- [Xbox caption guidance](https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-104-subtitles-captions) covers speech and meaningful sound. Its [pause criteria](https://learn.microsoft.com/en-us/gaming/game-publishing/concepts/metadata-accessibility) include cinematics. Apply player settings before the first frame and test interruption while a caption is active.

## Unity handoff

Timeline and Cinemachine are candidates for the Phase 2 trial. Neither is present in the 0.1.3 project manifest or lockfile. For implementation, the Unity integrator first checks compatible packages against the selected editor. Compare the smallest shot using the existing camera with a Timeline edit and Cinemachine cuts or blends if needed. Record versions, bindings, dependencies and measured transition cost before adopting the setup.

1. **Enter.** The [attempt controller](./architecture.md#trace-a-change-through-the-loop) resolves the action or event first. If the disaster occurred during an action, its consequences take priority. When it was prevented, skip shots and returns that require it. Read the current state and identify the shot variant. Record the intended return mode and viewpoint. Suppress gameplay input and hold the simulation clock while the sequence controls the view. Use presentation time for playback. Pause that too on pause or loss of focus.
2. **Present.** Bind cameras, actors, props, sound and captions to the correct scene instance. Give one owner control of each animated transform. Keep presentation callbacks free of simulation commands, clue flags and writes to the profile. On missing bindings, report the defect and return to the correct playable state without inventing a result.
3. **Leave once.** Natural completion, skip and playback failure share cleanup. Guard against a stop callback arriving after skip or retry. Release camera overrides, animation, transient effects, audio, captions, input locks and subscriptions. Reapply the authoritative pose and view for the destination. Consume the skip press through release. Return focus without advancing the day for loading time.
4. **Respect interruption.** Resume at the paused frame. Restart or quit cancels playback and discards the old return target. Retry starts a fresh day without an opening delay. The aftermath remains explorable. Only a successful confirmed save can start an epilogue. Skipping it cannot undo that save. Replay never replaces the kept result.

## Review in the player

Record the build, sequence revision, start state, commands, expected observation and actual result for each check. For an affected branch compare a full watch to a skip at first control, mid-gesture and the final frame. Compare simulation time at the handoff before further movement. Track real time to control separately.

| Probe | Pass condition |
| --- | --- |
| Fresh profile, skip all | Same opportunity to act immediately. Every critical fact has an accessible source outside the cut. No prior viewing required. |
| Exact deadline and one tick late | Same cost and eligibility as the corresponding run without playback. No second charge or repeated departure. |
| Every outcome and a partial action | Cast, positions, dialogue, visible costs and options agree with the frozen result. A missed departure leaves no fabricated reunion or certainty about a missing person. |
| Muted, enlarged captions, high contrast, low motion | A speaker and significant off-screen sound are identifiable. Text clears the gesture and controls. The player can avoid forced camera travel and regain orientation. |
| Pause, focus loss, missing binding and held skip | No lost time, stuck view, accidental selection, orphaned audio or doubled input. A missing binding still needs repair before delivery. |
| Retry during playback where allowed and after the scene | Original day restored, no stale callbacks, camera or carryover. Compare repeated starts and measure worst handoff delay on target hardware. |
| Cancel, failed write, acceptance, epilogue skip and replay | Cancel and failure keep the decision available without an epilogue. Relaunch shows only the successfully kept result, including after a different replay. |

## Worked example · The loose cuff

Paper exercise from [the London aftermath](../chapters/first-playable.md#g06--s16-outcome-and-aftermath-design). The question is whether an absent gesture is enough to make Kit miss Nell. At the workshop establish the gesture without requiring Kit to stay. At the inland gathering, hold the cart outcome fixed first. Do not tell the player what to do on the next run.

| Proposed shot | Time | Framing and performance | Variant and continuity |
| --- | --- | --- | --- |
| IN-10 | 0–2 s | From Kit's eye height, the smoke clears. The rail runs to the right. | Same horizon and rail for all four outcomes. Leave the lower edge free for captions. |
| IN-20 | 2–5 s | Kit lifts a loose sleeve into view. Hold for a hand to enter from the left. | Nell present, she folds it down and lets go. Absent, the cuff slips back. Keep the hand contact visible above captions. |
| IN-30 | 5–8 s | Kit lowers the arm. Hold on the rail and leave the camera at playable eye height. | With the cart, Joan hooks her stick on the rim and Will touches the empty bed. Without it, leave the place open. Give control back facing the rail. |

This is a short timing trial for the central gesture. Expand only if the performance needs it. A skip lands in the same untimed gathering with the correct people and props.

| Result from chapter | IN-20 | IN-30 | Fresh profile after exploration |
| --- | --- | --- | --- |
| Neither | Loose | Empty place | Retry |
| Nell alone | Folded | Empty place | Retry or continue |
| Will and Joan | Loose | Cart | Retry or continue |
| All three | Folded | Cart | Retry or continue |

**Counterexample.** Binding the shirts without warning Nell still leaves her absent. A view back to the workshop must show the sling by the box instead of loose shirts. Likewise an unsuccessful cart plan may already have moved the freight. Use resolved prop state whenever it enters frame. On replay preserve the original record and offer the replay exit instead of acceptance.

# Task opening-board

## Specification

**BM01 · r7 board 1** · Lead owns a stage 3 visual planning reference for the [opening](../chapters/before-midnight-art.md#cutscene-inventory-and-storyboard-beats). Keep the first-person 3D direction, existing [concepts](./opening-concepts.md), events, saves and Unity unchanged. Resolve confusion between the man walking and the man sitting.

**Intent and acceptance** · Without a voiceover see the waiter walk toward us, the guest turn, the glass tip onto the white skirt and the same chance return. Compare with going straight to Marta, which preserves the decision but loses the remembered cause. Reject a waiter who causes the spill himself, a seated server, any ice or hour reveal or a timer already running when control returns.

**Branches** · New Game at the menu enters a held memory. Watch the four shots or skip from any point to the same clean table. On missing binding restore that view. Pause or lost focus holds presentation. Release skip before acting. No time, evidence or outcome spent. Only the later live turn opens the choice. Menu inspection recovers the ship identity. Go on and confirmed retry use BM03 and bypass this memory. All comparisons are on paper.

## Plan

- One lead owns this record, the image and prompts under Local/opening-concepts. Two parallel read-only specialists. board_edit (cutscene_director) reviews editorial beats, timing and coverage. board_check (cutscene_reviewer) identifies a failure case and checks the finished page independently.
- Four skills. Lead uses neverwas-plan and imagegen, team uses neverwas-cutscene, reviewer uses neverwas-evidence. Six tools. Git and PowerShell for shared inspection, collaboration for lead dispatch, image_gen for lead sketches, view_image for inspections, nw.py for lead checks.
- Gather both reads, draw one page, inspect against the timing below and compare watch with skip. Reviewer inspects saved page including fixes. Lead integrates and runs project and whitespace checks.

| Panel | Proposed screen time | Shot, action and cue |
| --- | --- | --- |
| 1–2 | 0–1 and 1–2 s | BM01-10. From New Game to the seat. Tray advances on left, guest turns toward it. Contact. |
| 3 | 2–5 s | BM01-20. Closer on spill left onto skirt. Chair scrapes as she rises. |
| 4 | 5–7 s | BM01-30. Match rise to descending hull lights. Room cuts out. |
| 5 | 7–9 s | BM01-40. Cut to the headline for identity. |
| 6 | Control at 9 s or immediately on skip | Same seat and clean dress. Marta looks over the wire and speaks in play. Keep space for captions. |

## Evidence and handoff

**Delivery** · Lead and both specialists completed the paper pass. The director checked the split of BM01-10 and the reviewer isolated a false reading where the tray hits first. The selected built-in image_gen output is `Local/opening-concepts/BM01-storyboard-v2.png` with `storyboard-prompt.md`. Local copy matches the generated file by SHA-256. The first sheet remains beside it for comparison.

**Comparison** · Four shots, five memory drawings and one playable reference. At 1 s the tray advances well clear of the glass as the seated man turns. The independent review found that the glass had moved left between panels 1 and 2. The revised pair keeps its foot above the center of the plate through the tip. At 2–5 s the red mark reads on the skirt. The hull and headline withhold cause and hour. At 9 s on paper, or directly after skip, panel 6 gives the same actionable situation. Marta asks “Hello? Are you listening to me?” once in play. At 2.5 words per second the two-word headline needs 0.8 s within its proposed 2 s. No timer yet.

**Limits** · These are simple planning illustrations. Panel 6 reframes Marta and the glass slightly and hides the skirt below the table. Preserve the clean skirt and locked prop positions in layout. No timed media, animation, Unity integration, skip, retry, pause, save, caption or playtest evidence. A future layout should demonstrate the elbow arc and reachable glass.

**Recheck** · Independent visual review passed v2 for the tip and return. Project and Git whitespace checks passed.

# NEVERWAS · Main menu and first-person HUD

> **Archive.** For current work use the [project roadmap](../../planning/roadmap.md).

[Open the offline study](./index.html) · [Go straight to supper](./hud.html) · [Try three choices](./choices.html) · [Follow the chapter](../../chapters/before-midnight-flow.md)

**Offline study for Before Midnight, r4.** Open `index.html` in a desktop browser. Try the animated title and the controls at supper. The study is silent and runs independently of Unity, saves and the simulation. Text stands in for the memory shots and describes the effects of your actions. Returning to the table restores the same still for comparison.

## Try the screens

1. Use the arrows and Enter or click. Focus starts on **New Game** and skips **Continue** because the study has no save. Open **Settings** to switch **Menu motion** on or off, enlarge the text, change its background or toggle speech captions. Motion starts off if your system requests reduced motion. Try **Credits** and return. **Quit Game** asks for confirmation and leaves the browser open.
2. Select **New Game**. Advance each fragment with Enter or skip with Space. Esc pauses. Watch and skip meet at the same table. A held skip must never move the glass.
3. Use the arrows to change focus or click a person, the glass or the dinner menu, then press **E** or click the prompt. Try the woman, waiter and glass separately. Explore the remaining positions with the arrows to watch, go to the steward or look away. **C** toggles the last line when captions are on. **Esc** opens the pause menu or backs out of a detail.
4. Click the empty ceiling. The action clears while Marta’s line stays visible. Press **C** to clear the line too. Select the glass for an action on its own, then press **C** again to compare both together. Test **Settings** from pause and resume the same view. Ordinary exploration starts untimed.

5. [Start the countdown](./choices.html) or press **Q** at supper. You can also click the dark sleeve at lower left. Press **1**, **2** or **3** to act immediately, tap a row, or move with **↑ ↓** and confirm with **Enter**. **Q** hides or recalls the choices. **← →** moves on to other targets.
6. Highlight **Warn the woman** and let time run out. Wine stains her dress. Select **Try the moment again** and press **2** before the line runs out. This time she pulls her skirt clear. Use **Esc → Settings → Decision time** to change the pace.

## Title · The Vanishing Record

Blank sheets lift into a shaft of cold light on the right. Their edges dissolve into dust, then gather into paper again. Keep the ivory serif title and choices still in the shadow on the left. A short gold line beside the selected item makes focus visible even in monochrome. At supper a small ring marks the focused target.

Leave faces, figures and readable clues off the paper. Save the wine glass for the first memory. Show the title alone and ask which choice Enter will activate and what the viewer expects to see next. Repeat with motion off. Check that the brightest sheets stay clear of the choices and that the animation repeats without a visible jump.

| State | What appears |
| --- | --- |
| First launch | **Continue** (disabled), **New Game**, **Settings**, **Credits**, **Quit Game**. Keep the chapter, the ship, the outcome and the possibility of a return secret. |
| Before the first return | **Resume**, **Settings**, **Controls**, **Main menu** in pause. Offer an ordinary restart through session controls, with explicit warning about losing unsaved actions. Keep narrative explanations out of this control. Confirm leaving an active attempt. |
| Resumable session | Enable **Continue** only for a valid automatic recovery point. Restore any live decision with the remaining time intact. Recovery never accepts an outcome. **Resume** in pause returns to the current session. |
| Accepted chapter | Offer **Replay chapter** with a clear guarantee that replay preserves the recorded result. A failed save stays at the decision with a retry option. |

The first launch and pause views are in the study. Save-dependent screens, session restart and the exit warning for a live attempt are production notes. Apply existing input, sound and look settings in Unity. Keep caption options available before the first line.

## HUD · Let the player watch the table

Carry the title’s ivory serif and short gold selection line into play. Reserve the line for the focused action. A fine ring around a light point locates its target. Place it on the waiter’s tray, the woman’s sleeve, Marta’s folded paper or the object itself. Keep faces clear. The attention should stay on the approaching elbow and the woman beside you.

At rest the player sees the room. No permanent clock, objective strip or crosshair occupies the screen. A soft shadow appears under active text. On a touch layout the pause control remains available. Movement of the menu’s pages and dust ends at the title.

Both earlier scripts are in `NeverwasPrototype/Assets/Neverwas/Runtime/World/`. The existing `TitanicOverlay.cs` draws time and place at upper left, wait and pause keys at upper right, a center dot, a lower action plate and up to two reply plates. In `Menus.cs` the title and pause choices describe the day. Preserve their behavior while testing this proposal separately.

| Moment | What stays on screen | What clears |
| --- | --- | --- |
| Looking around | The room. Offer a steady center dot as an accessibility preference. | When nothing can be used, hide the target mark and prompt. |
| Looking at the glass | A small point on the wine and **E  Move the glass** at lower left. | Turning to the woman replaces it with **Warn the woman**. Once the elbow passes, remove stale actions immediately. |
| Marta speaking | Her name in spaced gold capitals above one centered ivory line. Speech stays readable when the player looks away. | Clear the earlier reply when the next one begins. Let players recall the line deliberately. Keep captions for relevant sounds, with direction when the source is off screen. |
| Reading the menu | A close, legible *R.M.S. Titanic · Sunday, 14 April 1912* and a way to put it down. Reading pauses the world. | Remove interaction and caption layers while reading. Return focus to the same object if it still exists. |
| Checking the time | Read a public clock or ask a crew member. Give a text equivalent on inspection. Make the time accessible on demand and keep it off the permanent HUD. | Put waiting and its time cost in one deliberate control. Keep the collision deadline unknown. |
| On deck | A visible raised palm, a second invitation, and attributed captions for the call. Focus selects one person. | Keep the two directions of travel visible. Omit route arrows, objective lists, population totals and success badges. |

The standard view uses the title serif in sentence case. **Solid** adds opaque backing and plain sans serif speech. **Large** increases type size independently. Stack prompts and captions on narrow screens. Respect reduced motion when revealing cues. Test extended speech, contrast against moving light, prompts on stairs and crowd legibility in engine. In the concept still, the window view, crockery, table spacing and costume are illustrative. The final sea outside must read as unusually calm.

### When several actions are possible at once

The diner starts to turn. If the player is watching the table and all three responses are within reach, replace the single **E** prompt with three short lines in the same corner.

| Key | Action | Where the ring moves |
| --- | --- | --- |
| **1** | Move the glass | The bowl of the glass |
| **2** | Warn the woman | Her sleeve |
| **3** | Stop the waiter | His tray |

Keep the numbers fixed as the player moves the gold selection mark. Only one ring appears. Marta can finish speaking while the player decides. Once a response is impossible, retire its key immediately. Never assign the same key to another action mid-decision.

### When the player waits

Use a countdown for a physical opportunity that is visibly slipping away. Give each such moment a specific outcome for doing nothing. At supper, the waiter keeps walking, the diner turns and the wine spills on the white dress. This is the **Watch** branch. A highlight alone commits nothing. In play the scene continues, the steward remains available and the spill has no bearing on whether the player can prevent the collision.

Show the seconds beside a fine gold line above the actions. As the line shortens, keep the prompts steady. On short screens move the timer above the scene to keep the target visible. Reduced motion keeps the line still while the seconds change. Looking away hides the choices and leaves the clock running. Pause, document inspection and a hidden browser tab preserve the time left. Keep dialogue reading and the final decision to accept a night untimed.

Try **8 seconds**, **16 seconds** or **Unlimited**. Changing the pace preserves the fraction remaining. Unlimited hides the timer and lets the player choose **Watch** deliberately. These are trial settings for the HUD. In play, show the time left before the elbow reaches the glass using the same clock as the action.

In the still, **Q** and the foreground sleeve stand in for the diner's turn. The result text and replay button help compare outcomes. Test the turn with a newcomer using large text and no sound. Check whether they have time to read all three choices, notice the approaching elbow and understand that they can walk away.

## Inspiration and checks

- Sucker Punch explains how [wind made direction visible in the environment](https://blog.playstation.com/2021/01/12/how-stunning-visual-effects-bring-ghost-of-tsushima-to-life/). Here the approaching waiter, moving paper and later the shortening wake tell the player what is changing. A player can interrupt the action.
- [Diegetic UI](https://hypercho.com/dictionary/games/diegetic-ui) suggests putting useful information in objects people in the scene could read. Test the menu and clock at normal distance, then offer a readable inspection and a spoken alternative.
- [Xbox guidance on captions](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/104) informed speaker identification, resizing and an opaque backing. Use the [contrast guidance](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/102) to check text against the brightest and darkest frames. Aim for at least 4.5 to 1 for ordinary text. A single mock cannot establish compliance across the game.

Ask a newcomer what they expect to happen as the waiter approaches. Repeat with sound muted and the memory skipped. Check whether they can leave without touching the glass. After the first return, ask what felt familiar. Avoid mentioning time travel in the question.

### Artwork

The [title backdrop](./record.png) adapts the supplied reference. [WebGL](./record.js) animates the paper and dust. The [art notes](./art-direction.md) cover the imagery, including the [supper still](./supper.png). The [stylesheet](./study.css) and [interaction code](./study.js) control layout and focus.

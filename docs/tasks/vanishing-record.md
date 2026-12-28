# Task vanishing-record

## Specification

**Goal** · Update NEVERWAS main menu to The Vanishing Record and deliver a looping animated preview

**Starting point and scope** · Replace the [thread design](./main-menu.md) in the [offline study](../design/interface/README.md) using the user's third image. Preserve the supper HUD, memory choices, first return secrecy and Unity. No save implementation or chapter changes.

**Expected behavior** · Ivory serif text, a gold line and blank papers in cold light. Paper lifts, dissolves and reforms without resetting at the loop boundary. Continue is disabled without a save. New Game, Settings, Credits and Quit Game work with mouse and keyboard. Provide a reduced motion state and a silent movie.

**Acceptance** · Inspect the movie and multiple frames across the seam. Exercise navigation, reduced motion, narrow and large layouts, skip into supper and return. Verify focus skips Continue. Check the reference to the menu in the plan and guide.

## Plan

**People and order** · 1 lead owns this record, docs/design/interface except README.md, project record, rendered movie and final checks. 2 specialists start together. The project_writer updates only docs/design/interface/README.md, docs/planning/phase-2.md and docs/chapters/before-midnight-flow.md for the chosen design. The verification_engineer prepares controls read-only then independently reviews the integrated preview and evidence. Lead integrates their findings and reruns affected checks.

**Skills and tools** · 3 skills. Lead uses neverwas-plan for scope and imagegen for the clean background. Reviewer uses neverwas-evidence to check the result. 11 tools. All use Git and PowerShell to inspect. Writers use apply_patch. Lead uses image_gen to adapt the reference, WebGL for motion, Python, Playwright, Edge and FFmpeg to render and test, nw.py for project checks. Lead and reviewer use view_image for frame inspection.

## Evidence and handoff

**Results** · One lead adapted the third reference into [record.png](../design/interface/record.png) with the built-in image generator and saved the [prompt](../design/interface/art-direction.md). [WebGL](../design/interface/record.js) renders curved sheets, torn edges and particles. The lead updated index.html, study.css, study.js and the project record. One project writer updated the [guide](../design/interface/README.md), [plan](../planning/phase-2.md) and [flow](../chapters/before-midnight-flow.md). The silent H.264 movie is in ignored Local/vanishing-record/The-Vanishing-Record.mp4. To reproduce the loop, capture the offline page at 1920 × 1080 after calling recordArt.frame(i / 30) for i from 0 through 479.

**Verification** · FFmpeg decoded all 480 frames at 30 fps. Edge played the 16-second movie across the boundary. The live render at 0 and 16 seconds matched exactly. The encoded transition fell within the normal range of changes. The lead checked ten viewport sizes at two text sizes, Settings, Credits, skip, pause, motion preferences and restored focus. The verification engineer independently confirmed the loop, manual and system motion freeze and matching supper captures after watch, click skip and held Space. The reviewer caught a focus loss when clicking disabled Continue. The lead reproduced and fixed it. Both rechecked pointer clicks followed by arrow and Enter input. The corrected opening frame matches the movie source. Project checks and git diff --check passed.

**Decisions and next action** · Blank pages keep names, future chapters and the return secret. Without WebGL2 the static backdrop remains. No sound, save data, Unity changes or participant testing. Check the particle effect, type and focus on target hardware when integrating.

# Task hud-choices

## Specification

**Goal** · Preview three simultaneous numbered actions at supper in the offline HUD

**Starting point and scope** · The [supper HUD](../design/interface/README.md) shows one action. Extend the offline study for the moment when the waiter, glass and woman are all in reach. Preserve the single prompt, caption controls, title, chapter rules and Unity.

**Expected behavior** · Show three short actions at lower left. 1 moves the glass, 2 warns the woman and 3 stops the waiter. Keep those bindings fixed across focus changes. Allow keyboard navigation and direct tap. A player can look away, watch or leave without acting. Show no countdown, outcome hints or permanent list.

**Acceptance** · Demonstrate the three different responses, focus, pause, large text, backing, narrow layouts and ordinary exploration. Digits outside the group and held keys must never trigger an action. Verify both paths into supper. Provide a direct link and capture the transition.

## Plan

**People** · 1 lead owns this record, docs/design/interface changes, captures, project record and integration. 2 read-only specialists start together. choices_access (accessibility_reviewer) checks readability, focus and small screens. choices_verify (verification_engineer) checks input isolation and regressions.

**Skills and tools** · 2 skills. Lead uses neverwas-plan for scope. Reviewers use neverwas-evidence to challenge the result. 9 tools. All inspect with Git and PowerShell and can use Python, Playwright and Edge to test. Lead and accessibility reviewer inspect captures via view_image. Lead edits with apply_patch, renders via FFmpeg and verifies with nw.py.

**Order** · Reviewers prepare controls while the lead builds the study. Both inspect the combined change and recheck affected fixes. Lead runs regression checks, inspects the diff and records evidence.

## Evidence and handoff

**Delivery** · One lead added [choices.html](../design/interface/choices.html), updated index.html, study.js, study.css, the [interface guide](../design/interface/README.md) and [project record](../project-record.md). Press Q at supper to compare the single prompt with the group. The silent 1920 × 1080 clip in Local/hud-choices/Three-choices.mp4 moves focus to the waiter and then the woman before selecting 2. FFmpeg read 360 frames over 12 seconds.

**Review** · Two independent reviewers tested the offline study. The verification engineer checked all nine combinations of focus and digit, repeated keys, 42 emulated taps, both memory paths and seven ordinary actions. The first control run already included the new JavaScript. The accessibility reviewer and lead reproduced the covered sleeve marker with Large and Solid at 568 × 320. Widening the first column on short screens resolved it. The reviewer checked 42 sizes, four style combinations and all three targets. The lead checked 30 sizes, inspected the stills and reran the title, memory, skip, settings, reading and ordinary HUD controls in Edge.

**Checks** · Large shaded text sampled on the still reached at least 5.72 to 1 for actions and 6.16 to 1 for the speaker including shadows. Large solid text sampled at least 10.7 to 1. The project check and git diff --check passed.

**Limits and next action** · The still holds the moment for comparison. In Unity test whether the diner's turn signals the opportunity clearly and whether players feel free to walk away. Real-time expiry, physical touch and player comprehension remain unverified.

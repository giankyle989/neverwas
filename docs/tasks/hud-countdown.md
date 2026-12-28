# Task hud-countdown

## Specification

**Goal** · Add a visible countdown and natural no-action fallback to the offline three-choice HUD

**Starting point and scope** · The [numbered choices](./hud-choices.md) stay open indefinitely. Revise the offline interface study and guide. Use the existing Watch outcome. Leave chapter logic, ordinary untimed prompts, dialogue, acceptance, title artwork and Unity unchanged.

**Expected behavior** · Trial an eight-second window with a shrinking gold line and visible seconds. Allow extra time or unlimited reading. Only an explicit action can change the spill. At zero the glass falls as remembered, even if an action is highlighted. Pause, reading and a hidden tab preserve remaining time. Looking away and refocusing cannot extend the window.

**Acceptance** · Verify each response, focus without input, expiry, late key rejection, fresh replay, pauses and all timing settings. Test caption legibility and reduced motion on narrow and broad layouts. Capture a silent countdown and fallback.

## Plan

**People** · 1 lead owns this record, docs/design/interface edits, project record, preview and final integration. 2 read-only specialists prepare independent checks in parallel. timer_access (accessibility_reviewer) checks legibility and timing controls. timer_verify (verification_engineer) checks deadline behavior and regressions.

**Skills and tools** · 2 skills. Lead uses neverwas-plan to scope. Reviewers use neverwas-evidence to challenge the handoff. 9 tools. Everyone uses PowerShell and Git to inspect, Python with Playwright and Edge to exercise the study. Lead and accessibility reviewer use view_image for visual review. Lead uses apply_patch for edits, FFmpeg to encode and nw.py to check.

**Order** · Lead implements while reviewers prepare tests. Both check the integrated result and recheck affected corrections. Lead verifies captures, inspects the diff and records evidence.

## Evidence and handoff

**Delivery** · The lead updated index.html, study.js, study.css, the [guide](../design/interface/README.md) and [record](../project-record.md). The [timed study](../design/interface/choices.html) supersedes the indefinite group. FFmpeg decoded 420 frames in the 14-second silent Local/hud-countdown/Countdown.mp4. The capture uses the browser clock to show all eight seconds and the Watch result with the waiter highlighted.

**Timing** · The verification engineer reproduced a still-active choice after 8,120 ms before the change. After integration, 30 checks and 12 deadline comparisons passed, including a real-time spill, focus changes, held keys, both memory paths, emulated taps, settings, replay and ordinary exploration. Hidden-tab checks used synthetic visibility events because headless Edge did not emit a switch. The lead verified all three digits at 7,999 ms, 8,000 ms and 8,001 ms with the browser test clock. Only the first time allowed intervention. The title and HUD regression run passed.

**Readability** · The accessibility reviewer found an obscured glass marker at 560 × 501 with Large and Solid, and lost keyboard focus after resume. The lead moved the timer above the scene in compact layouts and restored focus to the active row on resume. Independent retests passed across 83 sizes, four styles and three targets, including the failing case. The lead checked 35 sizes and inspected the countdown captures. Reduced motion kept the line still and seconds legible.

**Limits and next action** · One lead and two reviewers delivered the planned offline study. No Unity or chapter changes. The replay panel describes the spill over a still. Physical touch, assistive technology and comprehension are unverified. Try the eight-second default with the waiter moving before committing to it.

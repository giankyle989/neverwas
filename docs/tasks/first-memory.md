# Task first-memory

## Specification

**Goal** · Revise Before Midnight G01 for the memory, spill and hidden return, update the flow and design the main menu and HUD

**Starting point and scope** · [G01 r3](./phase-2-replan.md), [existing flow](./before-midnight-flow.md) and TitanicOverlay.cs. Document the player's chosen r4 concept. Supply original, inspectable menu and HUD designs and research alongside the chapter. Preserve the earlier candidate, alternative B, gameplay rules, backlog, saves and Unity files. No production milestone or cinematic implementation.

**Expected behavior** · One consciousness in different lives. Glimpse a dinner accident, sinking and headline. Wake to Marta, recognize the sequence and change it or let it happen. Link a dated menu to danger. Teach agency again if missed. Keep the return secret until experienced. No forced loss. A minority aboard survive unaided, the fictional party is lost, action at the boats can save dozens, timely action by the captain can avert impact.

**Acceptance** · Compare watch, prevent and skip on a first visit. A glass alone cannot earn acceptance. Preserve direct access to a steward, the same outcomes with late notice of timely action, rescue after late action, explicit acceptance and optional retry, including after death. Check title, settings, contextual interaction, caption and quiet states for spoilers, keyboard use, contrast and larger text. Render diagrams, check references, test the mock and independently review r4.

## Plan

**People** · 1 lead and 3 specialists. All start at the r3 working tree in D:/GameDev/neverwas. Narrative designer uses scenario-pitch read-only for S01, comparing the new opening with the existing alternate and testing the missed spill. Project writer uses scenario-emotion for S02 then integrates both into docs/chapters/phase-2-first.md as sole writer. Playability reviewer uses neverwas-evidence read-only to derive failure cases then test the integrated chapter, interfaces and flow. Lead uses neverwas-plan and neverwas-scenario to integrate and imagegen for original stills. Lead owns this record, docs/design/game-concept.md, docs/planning/phase-2.md, docs/chapters/before-midnight-flow.md, docs/project-record.md and docs/design/interface/ including prototype and notes.

**Skills and tools** · 7 skills including visualize for the lead's conversation flow. 13 tools. All use Git and PowerShell for inspection. Lead and writer use apply_patch for edits. Lead uses nw.py for checks, web search and Hypercho for interface references, image_gen for original art, Python, Playwright, Edge and Mermaid for prototype and diagram checks, render.py for the revised inline flow and view_image for visual review.

**Order** · Dispatch S01, S02 and independent counterexamples together. Lead researches references and designs screens in parallel. Reconcile story inputs before worksheet integration. Lead traces every route, checks drawings and interactions, inspects the integrated changes and runs nw.py check and check --scenario first-memory. Reviewer rechecks the shared revision after integration and any material fixes. Record evidence and limits.

## Evidence and handoff

**Results** · One lead and three specialists completed the planned work. The narrative designer compared the passenger and steward pitches. The project writer integrated the chosen opening and emotional test in the [r4 worksheet](../chapters/phase-2-first.md). The lead updated the [premise](../design/game-concept.md), [plan](../planning/phase-2.md), [flow](../chapters/before-midnight-flow.md), conversation comparison and [record](../project-record.md), and produced the [offline interface study](../design/interface/README.md). The built-in image generator supplied the two concept stills. The study records prompt provenance, original layout, reference links and proposed changes from TitanicOverlay.cs.

**Paper rehearsal** · Watching proves foreknowledge. Moving the glass or stopping the waiter prevents the accident. Warning the woman spares the dress while the cloth gets wet. An indifferent player can walk to the steward and use the spare menu and seating list or ignore both. The early watch request still works on a first visit. Delaying only notice of a timely order keeps the voyage safe. Delaying action preserves the evacuation and advance arrangements. Death still allows an account and acceptance of a changed rescue. The playability reviewer passed G01 on paper. A compulsory return after no effective intervention gives no evidence of voluntary attachment. Compare the honest goodbye with unchanged boarding and survival.

**Browser evidence** · Edge with Playwright rendered all three Mermaid diagrams. The inline flow passed five opening choices, both timely cases and all warning and rescue combinations after impact at 320 and 736 px. In the offline study, checked title, pause, preferences, reading, leave, memory, watch, skip held across handoff, quiet focus and restored focus. Checked prompt and caption bounds at two text sizes across ten viewports from 320 × 568 through 2560 × 1080. Reviewed the title and supper stills including a solid backing. Captures are in ignored Local/first-memory-review. These are static checks of design views.

**Corrections** · Moved the desktop prompt away from the glass. The reviewer found that clicking the dinner menu marker selected Marta. Reproduced at 1280 × 720, added a physical card and shared image coordinates. Clicking the keyboard marker then opened the menu at 1280 × 720, 1024 × 768, 2560 × 1080, 390 × 844 and 1920 × 1080. The reviewer independently passed the corrected handlers. Removed a link fragment the Markdown checker mistook for a missing heading. Reran nw.py check, check --scenario first-memory and git diff --check. Git reported line-ending warnings on existing changes.

**Decisions and next action** · The lead chose a windblown list as the second chance so it also works away from supper. The changed result uses explicit confirmation. The first unchanged night uses Go on before Marta speaks again. The study has no persistence, cinematic, gameplay or sound. No Unity, benchmark or human session ran. At G02 verify service, room access, the menus and watch relay. Check longer speech, moving contrast and independent discovery when playable. No further milestone started.

### Scenario review

Checkpoints: G01

| Checkpoint | Stages | Status | Independent reviewer | Evidence |
| --- | --- | --- | --- | --- |
| G01 | S01 S02 | Pass | playability_reviewer | r4 paper rehearsal and independent challenge above. S01 retains both pitches and the immediate warning. S02 tests the changed goodbye, a first success and an unchanged return. |

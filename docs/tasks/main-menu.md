# Task main-menu

## Specification

**Goal** · Revise the main menu artwork in the offline study to represent NEVERWAS across eras and reserve the glass for supper

**Starting point and scope** · The [r4 study](../design/interface/README.md) opens on the wine glass from the first memory. Change the proposed title artwork and its references only. Preserve the earlier image for comparison, the opening, all HUD interactions, Unity and the backlog.

**Expected behavior** · The user ruled out faces. Replace the portrait draft with a gold thread across landscapes from different eras. Keep all people, faces, the first tragedy and the return off the title. The first chapter begins after Begin.

**Acceptance** · Inspect desktop and narrow crops for readable choices, distinct eras and no people or supper imagery. Try Settings and Begin, skip to the original table and return to the new menu. Check for stale directions to start on a glass or portraits.

## Plan

**People and order** · 1 lead owns docs/design/interface, the title references in the phase 2 plan and chapter flow and this record. 1 independent verification_engineer prepares a counterexample in parallel then reviews the integrated files and captures read-only. Lead replaces the portrait draft, moves the unused draft to ignored local storage, runs checks and requests fresh review of the final composition.

**Skills and tools** · 3 skills. Lead uses neverwas-plan to scope and imagegen for new art. Reviewer uses neverwas-evidence to challenge the result. 9 tools. Both use Git, PowerShell and view_image for inspection. Lead uses apply_patch to edit, image_gen to generate, Python, Playwright and Edge to exercise the study and nw.py for project checks.

## Evidence and handoff

**Results** · One lead replaced the rejected portraits with [thread.png](../design/interface/thread.png), adjusted the title layout in study.css and updated the [interface notes](../design/interface/README.md), art prompts, [plan](../planning/phase-2.md) and [flow](../chapters/before-midnight-flow.md). The old glass image stays available for comparison. The portrait draft is outside the study. One independent verification_engineer checked the new painting and desktop and narrow captures for visible faces, figures, supper imagery and readable controls. Passed. The original supper image and interaction script retained their hashes.

**Checks** · The narrow cover crop would lose parts of the composition. Scaled the artwork above the menu in portrait and retested. Edge and Playwright passed ten viewport sizes from 320 × 568 through 2560 × 1080 at both text sizes. Settings retained the title art. Begin and Space opened the original glass prompt. Returning from pause restored the landscapes. Captures are in ignored Local/thread-review. Project checks, first-memory evidence validation and git diff --check passed.

**Decisions and next action** · The lead chose a gold thread and illustrative architecture to suggest continuity across eras. No chapters are promised by the imagery. This remains an offline proposal. No Unity or player session ran. Check how a new viewer interprets the thread before production.

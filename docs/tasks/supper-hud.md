# Task supper-hud

## Specification

**Goal** · Match the offline supper HUD to The Vanishing Record while keeping first person exploration minimal, immersive and legible

**Starting point and scope** · The [offline study](../design/interface/README.md) uses a heavy diamond, sans serif action and permanent lower fade at supper. Carry the title's ivory serif, warm gold line and dark blue shadow into the HUD. Preserve title artwork, controls, story, settings and Unity. No new chapter or cinematic.

**Expected behavior** · Keep the view clear when no interaction or speech is present. Show one small focus cue away from faces and a single action. Keep speaker and caption readable independent of focus. Preserve caption toggle, large text, solid backing, keyboard, touch, pause and document inspection. Provide an easy way to open the HUD and compare states.

**Acceptance** · Test speech alone, an action alone, both together, and neither. Empty space must not activate a target. Verify narrow and desktop layouts, enlarged and solid text, focus after reading and pause, and both memory paths. Compare screenshots and a short silent motion preview with the menu.

## Plan

**People and order** · 1 lead owns this task, docs/design/interface code, preview, project record and final checks. 2 independent specialists start together. The accessibility_reviewer challenges cue visibility and speech behavior read-only. The verification_engineer prepares regression cases read-only. Both review the integrated result after implementation and recheck corrections. Lead owns the interface guide and integrates findings.

**Skills and tools** · 2 skills. Lead uses neverwas-plan for scope, both reviewers use neverwas-evidence for independent checks. 9 tools. All use Git, PowerShell and view_image to inspect. Lead uses apply_patch to edit and nw.py to check the project. Python, Playwright and Edge exercise the browser study and FFmpeg encodes the preview.

## Evidence and handoff

**Results** · One lead updated index.html, study.css and study.js, added the [direct HUD preview](../design/interface/hud.html), and revised the [guide](../design/interface/README.md) and [record](../project-record.md). The title’s short gold line marks one ivory action. A small point locates its target away from faces. Speech remains when the player turns away. With no action or speech the shading disappears. The desktop view clears and the touch layout retains pause. FFmpeg decoded the 12-second silent Local/supper-hud/Supper-HUD.mp4 at 1920 × 1080, 30 fps. The room is a still and the HUD changes over it.

**Checks and corrections** · The lead exercised 17 sizes and both text scales, direct entry, memory, skip, click, reading and return. The accessibility reviewer and verification engineer independently reproduced empty-space clicks selecting the glass, looking away hiding speech, and E opening Pause after arrow navigation. Replaced full-height targets with bounded regions, separated captions from focus and restored keyboard navigation. Both reviewers checked the integrated result. Narrow controls, marker overlap and a clickable ultrawide margin were corrected and retested. The input review covered 110 marker clicks, 20 emulated touch actions and both memory paths. The accessibility review checked Large and Solid down to 320 × 400 and 568 × 320. Contrast spot checks passed on the still. After reproducing an extra Tab on resume, the lead focused the room on return and verified three consecutive Tab paths. The title, HUD and panel regression run passed.

**Final verification** · The verification engineer passed all 24 one-Tab return checks across six short layouts. The project check, first-memory evidence validation and git diff --check passed.

**Limits and next action** · Speech is held for deliberate comparison in the study. The video demonstrates transitions on an example schedule. Unity, physical touch devices, live dialogue timing and player comprehension remain untested. Check long lines against motion and changes in light during a playable encounter.

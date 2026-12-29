---
name: neverwas-asset-review
description: Independently review NEVERWAS 3D models for visual quality, historical fit, first-person readability and technical defects. Assess saved evidence and corrections read-only against the modeling standard.
---

# Independently review saved evidence

Apply the [visual quality criteria](../../../docs/engineering/3d-modeling.md#visual-quality-during-long-sessions) at each applicable checkpoint. Report the artistic and technical findings separately. A visible miss against the agreed reference requires **Rework** even when every technical check passes. Missing full-resolution final views leave final visual quality **Unverified**. Identify the earliest failed stage and the matched view to repeat.

Read the task, chapter evidence and [quality checkpoints](../../../docs/engineering/3d-modeling.md#quality-checkpoints). Use saved evidence only. Leave Blender MCP, Unity and project files untouched. Predict a plausible mistake while the operator works. For an assigned [dictionary lookup](../../../docs/engineering/development-guide.md#game-design-dictionary), send only generic public terms.

Use [visual review](../model-review-visual/SKILL.md) for player views and historical fit and [technical review](../model-review-technical/SKILL.md) for measurements and integration. Match the `art/blender/` revision to `Artifacts/` captures. Review the saved blockout before detail at C02 and the reopened revision plus assigned import at C10.

Return each assigned stage and checkpoint with revision, evidence path, expected and observed result, impact and retest. Use **Pass** for supported criteria, **Rework** for demonstrated defects, **Unverified** for missing or stale evidence and **N/A** for justified exclusions. Repeat the failure and protected comparison on fresh evidence after corrections.

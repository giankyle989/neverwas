---
name: refine-model
description: Refine an existing NEVERWAS 3D model in Blender MCP. Diagnose and correct silhouette, shading, topology, fit or deformation, then compare the saved revision with the baseline and reference.
---

# Correct an existing asset

Read the task and baseline. Only the assigned [Blender operator](../neverwas-blender/SKILL.md) edits a separate candidate revision. For new work use [3d-model](../3d-model/SKILL.md).

1. [Reproduce and isolate](../model-diagnose/SKILL.md) the failure. Choose one protected feature. Report affected stages beyond 14 and downstream retests for the [checklist](../../../docs/templates/model-checklist.md).
2. Choose the smallest reversible repair. For outline or contact use [silhouette](../model-silhouette/SKILL.md) or [fit](../model-fit/SKILL.md). For normals and shading inspect [topology](../model-topology/SKILL.md) and affected [materials](../model-materials/SKILL.md). For deformation use [rigging](../model-rig/SKILL.md). Reuse other [assigned stages](../../../docs/engineering/3d-modeling.md#parallel-handoffs) where needed.
3. Preserve earlier results by revision. Mark affected UVs, projections, weights, costs and imports unverified until refreshed. Avoid broad remeshing to repair an isolated defect.
4. [Compare the reopened result](../model-compare/SKILL.md) using matched views and the [landmark helper](scripts/compare.py) when applicable. Return the baseline, failure and control evidence for [independent review](../neverwas-asset-review/SKILL.md). Retest any [assigned Unity delivery](../model-export/SKILL.md). Certify only the correction.

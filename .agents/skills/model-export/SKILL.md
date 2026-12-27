---
name: model-export
description: Hand off a scoped NEVERWAS Blender export to Unity for C02 fit testing or stage 15 validation.
---

# 15 · Test the import against the source

Use the assigned early blockout or reopened source revision, parts list, scale and axes. Export only when assigned and the Unity project exists.

- The sole [verified Blender operator](../model-scene/SKILL.md) exports only named game objects to `NeverwasPrototype/Assets/Neverwas/Art/`. Exclude presentation objects and detailed source meshes. Provide units, axes, pivot, bounds, normals, materials, contacts, motion and any collision or level-of-detail variants.
- The `unity_integrator` alone owns import settings and scene wiring. Check paired `.meta`, scale against a one-metre cube, facing, pivot, contacts and actual camera visibility. For final delivery test reach, lighting seams, collision, moving parts, applicable transitions and measured performance.

Return source and build revisions, matching measurements and observed discrepancies. Identify whether the failure originates in source, export or import. Retest the corrected revision. Early fit evidence cannot certify later work. Leave assigned 15 and C10 unverified if Unity is unavailable.

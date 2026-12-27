---
name: model-uv
description: Prepare or correct texture UVs, density and lightmap layouts for an assigned NEVERWAS game mesh at 09, C07.
---

# 09 · Check mapping at target resolution

Use the stable C06 mesh, intended maps and target resolution. Advisers assess captures read-only. Only the [verified operator](../model-scene/SKILL.md) unwraps or repacks the mesh.

Place seams away from important views. Compare checker scale across adjacent parts, inspect distortion at bends and confirm padding at intended resolution. Separate accidental overlaps from documented repeats on tiling surfaces. For baked lighting check a separate, non-overlapping lightmap layout or request evidence from the assigned Unity import.

Return UV layout, checker views, density comparison and revision. Repack stretched islands or bleeding edges and invalidate dependent bakes. Leave missing import evidence unverified.

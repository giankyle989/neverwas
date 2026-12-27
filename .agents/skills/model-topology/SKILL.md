---
name: model-topology
description: Construct, validate or correct NEVERWAS game meshes, shading and edge flow at 08, C06.
---

# 08 · Validate the game mesh

Start from accepted forms, rough poses and the detailed source if used. Only the [verified operator](../model-scene/SKILL.md) changes the mesh. A technical adviser can inspect saved views and propose corrections.

Validate direct geometry or build a lighter mesh over the source. Place loops at bends identified in C04. Compare shaded and wireframe views for lost contours, unintended openings, duplicates, inverted faces and shading breaks. For faceting inside a smooth outline, inspect orientation, sharp edges and custom normals before adding geometry. Test selective smoothing against deliberate creases.

Return evaluated triangle count, matched views, deformation risks and mesh revision. Flag edits that invalidate UVs, triangulation, projections, weights, simplifications or exports. Repeat affected checks on the revised mesh.

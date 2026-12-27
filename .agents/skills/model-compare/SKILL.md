---
name: model-compare
description: Capture matched views of a reopened NEVERWAS source at 14, including exploded assemblies and landmark measurements for refinements.
---

# 14 · Compare the reopened source

The [verified operator](../model-scene/SKILL.md) reopens the assigned revision in isolation. Inspect evaluated geometry, normals, materials, bounds and pivot. Store captures and measurements under `Artifacts/` by revision. Match camera, projection, scale, crop, pose, frame, lighting and color management to targets and any baseline. Compare at actual display size. Label unmatched comparisons qualitative and recapture missing required views.

For a blockout use the dimensioned brief. For a finished assembly pair its render and breakdown with the corresponding targets. Move copies of evaluated parts only in an isolated presentation scene. Account for each ID once, verify attachment and separation directions and keep continuous forms intact. Exclude presentation objects from source and export.

For matched correction views the [landmark helper](../refine-model/scripts/compare.py) accepts one measured CSV per view.

```csv
name,reference_x,reference_y,before_x,before_y,after_x,after_y
```

Use pixels from the top left. Name the first two rows `origin` and `top`. Choose points outside the edit with `top` above `origin` in all three images. Add uniquely named points for the defect and protected feature. Supply a fresh output path from the repository root.

```powershell
python -I .agents/skills/refine-model/scripts/compare.py Artifacts/points.csv Artifacts/overlay.svg
```

The SVG shows measured points only. Change is after minus before in percent of vertical anchor distance. Negative means closer to the reference. Check physical dimensions separately because normalization hides uniform scale changes. Flag displaced controls.

Return source identity, views, measurement settings, remaining differences and import status to the lead and independent reviewer. A failed reopen leaves 14 unverified.

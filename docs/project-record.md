# Project record

Use the [roadmap](./planning/roadmap.md) for scope. Keep recent decisions and open questions here. Verify ownership before resuming any work.

## The Last Letter · Active

The [pinned Windows comparison](./tasks/letter-1080.md) measured 147.79 FPS on c23aa24 and 140.48 FPS on f96e926 with a GTX 1660 at 1080p. Keep c23aa24 as the performance reference. Investigate the regression before promoting the office changes. Windows did not expose Vega 11.

[Documentation handoff](./tasks/docs-active-docs.md) records the startup checks and scope of the cleanup.

## The Last Letter · Office rendering

[Office comparisons](./tasks/letter-cost.md) on task/letter-cost reduced the room to 101,624 triangles and 46 renderers. The matched Unity 6000.7 Play Mode views preserved the desk and clerk. Recheck in the pinned editor and inspect transitions in motion before release.

## Semi-realism and character budgets

The creator chose [semi-realism](./design/art-bible.md#picture-and-space) for NEVERWAS. The Last Letter on `task/letter-realism` now uses the [refined automatic clerk LODs](../art/letter-clerk.md#current-semi-realistic-clerk). The [15K revision](./tasks/letter-realism.md#near-switch-results) aligns both shoulders more closely with the 35K model. The highlight still changes at the 10K switch. Commit `addf264` preserves the original full-detail K/O reference. Earlier build and capture paths are local to the study.

## The Last Letter · Semi-realistic post office

[Office and clerk](./tasks/letter-realism.md) on task/letter-realism share the updated light and surface treatment. O retains the [full-body clerk](../art/blender/letter-realism/Clerk-K.blend) at 113,844 triangles and the [post office](../art/letter-office.md) at 130,108. The change adds no geometry. Compare VF07 or L against O in Artifacts/office.html. Play Builds/The-Last-Letter-Semi-Realism/Neverwas.exe locally. The independent visual review passed both letter routes and retry. Repeated parcels and small trim highlights remain visible. The stylized branch and prior players are intact.

## The Last Letter · Visual foundation

The [visual foundation](./tasks/visual-foundation.md) established the rigged clerk, post office, moving letter, HUD and retry. The creator approved the character workflow. Keep the full body in Blender and omit skin hidden by fixed clothing on export.

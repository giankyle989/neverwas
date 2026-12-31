# Task letter-cost

## Current state

**Status** · Verified in isolated Unity Play Mode
**Owner** · Lead on task/letter-cost in C:\GameDev\neverwas-letter-cost
**Revision** · c23aa24 from task/letter-realism
**Next** · Repeat on pinned Unity 6000.3.30f1 before release and inspect transitions in motion
**Limits** · Preserve original files, clerk, HUD, lights and simulation.

## Specification

Reduce PostOffice geometry, batches and OfficeSurfaces memory. Compare identical cameras near and far, verify contact meshes and LetterRoomTests. Reject missing props or changed shadows. Preserve original capture as control. Report unavailable measurements separately.

## Plan

One lead owns integration, records and Unity. Three specialists, four skills including neverwas-plan for lead. Five tools including Git and PowerShell for all, nw.py and Unity for lead and Python for measurements.
- technical_artist | model-optimize | Inspect static geometry costs and opportunities read only
- material_artist | neverwas-unity | Inspect atlas and shading risks read only
- verification_engineer | neverwas-evidence | Independently review integrated changes after checks

## Evidence and handoff

Original sources and c23aa24 remain intact in the letter-realism tree. The [office importer](../../NeverwasPrototype/Assets/Neverwas/Editor/OfficeImport.cs) bakes linear pigment into UV0 and UV1 per region and finish. It preserves the four contact pieces and discards away-facing triangles outside the entire eye box, retaining potential shadow casters including grazing angles. Revisit these bounds and direction if LetterRoom.Move, LetterArt.Build, the light or shadow shader changes. Seven imported meshes have additional Unity LODs. Standalone uses 1024 BC7 with the original mip settings. No simulation, light, clerk, HUD or package edits.

### Results

Unity 6000.7.1f1, URP 17.7, GTX 1660. The installed editor upgraded only the ignored Local/Game copy. The pinned editor and standalone build remain unverified. ProfilerRecorder totals include the whole editor frame and all passes. Render timings include camera.Render and one synchronized pixel read at 1280 × 720, 10 warmups then 40 observations per frozen pose, one run per variant. Use the timings as indicative only. The probe sits in Local/Game/Assets/Neverwas/Tests/PlayMode/LetterRoomTests.cs. Use Play Mode filters LetterRoomTests and ClerkLodTests. See Local/baseline.log and Local/trim.log, corresponding XML, Local/before and Local/comparison.png.

| View | Draw calls before → after | Submitted triangles | Median ms | P95 ms |
| --- | --- | --- | --- | --- |
| Entry | 564 → 324 | 446615 → 391552 | 10.55 → 9.03 | 19.72 → 10.07 |
| Desk | 438 → 261 | 400097 → 398071 | 9.05 → 6.59 | 10.06 → 7.76 |
| Side | 757 → 399 | 570201 → 502685 | 8.83 → 5.76 | 10.16 → 6.36 |

Office LOD0 fell from 130108 to 101624 triangles and 123 to 46 renderers. Profiler.GetRuntimeMemorySizeLong for OfficeSurfaces fell from 15136342 to 2840848 bytes. Mean absolute RGB channel differences at entry, desk and side were 0.52, 0.47 and 0.61 out of 255. Inspected the clerk, desk contact, letter, side window and ceiling. Compared extra caster removal against Local/first at those views plus the back corner. Mean channel difference stayed below 0.001 in each view. Continuous office transitions remain unverified.

The original same-frame clerk probe failed and was replaced with two settling frames. A lost batch reference, unreadable mesh writes and a cached failed import invalidated early variants. Retained logs under Local. CopySerialized into original subassets and a fresh import resolved these failures. Independent static reviews passed, including shadow direction. Checks passed for the baseline (4 room tests and probe) and final (4 room, 3 clerk LOD and probe). The regression test now checks baked batches, populated meshes and both UV channels. The harness check passed using Blender's bundled Python.

# Task passage-08

## Specification

Improve 150-guest URP reception performance on Intel Iris Xe while retaining recognizable faces, motion, contact, clothes, architecture, lighting and the same tour. Prioritize sustained 60+ at 1080p native, also test 720p native (90 FPS headroom goal) and upscaled Balanced (75 at 1080p). At every resolution count every frame above 16.67 ms. A high average with misses fails. Compare at fixed output and scale, expose CPU and GPU costs when available, label unsupported measurements. Evaluate lower runtime mesh tiers, distant motion updates, shading and shadows. Keep 03–07 paths, audio, collisions, chapter, assets and persisted settings intact. Deliver separate Windows player, controls and portable ZIP. Check start, reset, switching in a held close-up, interrupted benchmark recovery and matched views, compare timing CSV against raw samples. Only laptop runs establish Iris Xe results.

Baseline from [07](passage-07.md) D3D11 laptop CSVs 141813 and 141616. 720p Reference/Native/Balanced/Speed averaged 41.10/65.47/68.59/81.86 with 822/178/48/0 missed. 1080p averaged 23.96/37.74/47.53/70.35 with 480/755/951/19 missed. Only 720p Speed (about 853 × 480 internal) had no dips for 20 seconds. Recheck warm.

## Plan

**Ownership** · One lead coordinates, verifies, runs all Unity and player sessions, packages locally and writes records. Four specialists with fresh context. No existing 08 owner found in records or session lists. Desktop thread creation sees only an unrelated checkout. Use the fresh child fallback in D:/GameDev/neverwas. Verify Git root and assignment before editing. No other writers.

**Parallel work** · Under NeverwasPrototype/Assets/Neverwas, render08 owns Editor/MakePassage.cs, Passage/{Passage,Reception,ReceptionMenu,ReceptionRendering,ReceptionHall}.cs and gallery shader changes except Worsted. crowd08 owns Passage/{ReceptionDress,ReceptionMotion}.cs and Worsted.shader. profile08 owns Passage/{ReceptionBenchmark,ReceptionProbe}.cs and timing metrics. Each can add dedicated helpers with metadata. Then verify08 independently challenges integrated changes and owns only new Tests/PlayMode/ReceptionEfficiencyTests.cs and metadata. No changes to existing tests. Lead compares captures and measurements, requests corrections from owners, reruns affected checks and hands off at 08.

**Contract** · render08 provides MakePassage.BuildEfficiency, Builds/Passage-08/Passage.exe, NW_EFFICIENCY plus all 07 defines, previewEfficiency and instance bool efficiencyStudy (also performanceStudy), bool Optimized true for all 08, bool Efficient => efficiencyStudy && detailIndex!=0. Same four preset names, keys, scale policy and default. 08 Reference must match 07 Native, including crowd, hall, camera, shadows. 08 Native full resolution, Balanced and Speed scaled, same efficient meshes and motion. Temporarily enable PlayerSettings.enableFrameTimingStats for 08 build only and restore. crowd08 targets roughly 15k/3k/800/400 vertices using existing runtime reduction, preserve near expression and motion. profile08 uses efficiency-check and efficiency-portable, Artifacts/passage08 with same layout as 07, Passage-08-*.csv, comparable B run with CPU/GPU measurements where supported. Add optional G profiling for isolating major costs with a fixed route, document methods and restore controls. profile08 coordinate key with render08. No forced downgrade. No Blender work or new source models.

**Skills (4)** · neverwas-plan for lead planning, neverwas-unity for implementation and lead checks, neverwas-evidence for lead and independent review. **Tools (10)** · Git and PowerShell for inspection by all, Python for measurements and packaging, nw.py for plan and checks, Codex app and collaboration for fresh assignment, Unity Editor and Windows player for sequential verification, FFmpeg for matched comparisons and Node.js for interaction checks. Lead owns tool runs beyond inspection and scoped file edits.

## Evidence and handoff

**Delivery** · One lead and four fresh child sessions as assigned. No shared history, no chapter or source model changes, no successor. The 08 Windows ZIP contains 170 files and 63,388,601 bytes. SHA-256 is `4591e092ed2dc17e2adbeb3540cbcc437b7e944f28ce2a1ca7409dfbc59f58b0`. Extract it and run Passage.exe. See Controls.txt. The build entry is MakePassage.BuildEfficiency. Use the same Unity project sequentially. Evidence is local under Artifacts/passage08.

**Correction B** · A is exploratory because four integration files changed during compilation. F2 matched the 07 Native camera counts and sampled views. A shows false colour patches on the backs of middle-distance jackets, a broken close hairline and a darker, less reflective gallery. In parallel, crowd08 corrects the medium scan, hair and lapels within existing ownership, prioritizing fidelity over exact budget. render08 restores more reflected colour and fill in the hall. Preserve controls. verify08 owns test corrections if needed. Freeze inputs, rebuild and recheck before timed runs.

**Implementation** · Added ReceptionLighting.cs, GalleryLighting.hlsl and Resources/Gallery.shader with metadata. The gallery computes the contribution of 42 fixed point lights once on startup into three directional colour volumes and keeps six live spotlights. In the efficient modes the live shadow range falls from 10 to 6.5 m. The shoe contact remains. Standing passengers update at 15, 12 or 8 Hz outside the close tier, with each walking stride and close performance sampled every frame. Added ReceptionFrameCosts.cs and ReceptionEfficiencyTests.cs with metadata alongside the files in the plan.

**Distance experiment** · Presets F3–F5 retain all eight close expression channels. The entry distances below shorten on the return trip for the two distant tiers (6.75 and 12.5 m). Close persists until 3 m in view.

| Guest | 07 Native / F2 vertices | A vertices | B vertices | B triangles |
| --- | ---: | ---: | ---: | ---: |
| Close under 2.4 m | 30,609 | 16,612 | 25,966 | 32,655 |
| Middle | 5,614 | 3,246 | 5,327 | 5,344 |
| Far beyond 7.5 m | 1,760 | 841 | 841 | 2,064 |
| Remote beyond 14 m | 1,760 | 453 | 453 | 1,174 |

**Visual checks** · A early Play Mode passed 43/43. In B the hairline and jacket patches cleared with finer sampling above the chest and continuous middle-distance texture coordinates. Restored probe reflections and the last bloom iteration. Wide native SSIM against 07 Native rose from .859 to .926, face view from .858 to .910. F2 scored .993 or better for room, crowd, face and suit. Images differ with lighting, shadow softness and grain. Speed loses fine texture, Balanced shows some aliasing. Far faces, limbs and moving transitions need laptop inspection. The shadow atlas still halves resolution to fit six maps as in 07.

**Build B** · buildB.log succeeded. checkB.log covers the held switch, preset and density changes, walking, pause, mute, reset, collisions and cancelling B and G. compare.py checked 60 captures and matched active, near and camera counts to 07. Of 150 active passengers, the wide camera includes 128 bounds before occlusion (23 middle, 35 far, 70 remote). F2 to F3 reduces their vertices from 313,922 to 183,666 and triangles from 572,058 to 277,332. Project settings matched pre-build bytes. The gallery and six walkers among 144 standing guests still use one male passenger rig. This measures a reception, with no evacuation.

**Portable trials on Intel UHD 630, Direct3D 11** · One ordered 20-second route per row after two seconds of warm-up. The extracted ZIP completed B at 1080p, G at 1080p and B at 720p. F2 and F3 are native. F4 renders at 75% for 1080p and 85% at 720p. F5 uses 50% and two thirds. No preset held 60 on this GPU.

| Output | Preset | Average FPS | p95 ms | Worst ms | Over 16.67 ms | GPU mean ms |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| 1080p | Reference | 10.36 | 109.068 | 117.896 | 208/208 | 93.297 |
| 1080p | Native | 21.23 | 51.693 | 57.115 | 425/425 | 44.485 |
| 1080p | Balanced | 26.12 | 41.129 | 43.124 | 523/523 | 35.666 |
| 1080p | Speed | 37.32 | 28.815 | 30.934 | 747/747 | 24.209 |
| 720p | Reference | 19.74 | 56.916 | 59.063 | 395/395 | 47.353 |
| 720p | Native | 38.94 | 28.059 | 29.712 | 779/779 | 23.080 |
| 720p | Balanced | 41.77 | 26.053 | 27.195 | 836/836 | 21.275 |
| 720p | Speed | 51.67 | 21.332 | 23.414 | 1020/1034 | 16.701 |

**G diagnostics** · Native GPU time averaged 44.226 ms. Removing the crowd reduced it to 30.247 ms, disabling camera shadows alone to 34.552 ms, and disabling post-processing alone to 38.757 ms. These whole-route comparisons overlap. NoCrowd also changes ambience and updates. Shoe contacts remain in NoShadows. FrameTimingManager reports lag, so counters omit eight initial reports and ignore unavailable or duplicate samples. CPU time includes waits. The wall clock owns FPS and late counts.

**Verification** · verify.py matched each row in intel1080, intel720 and profile1080 to its interval and counter files, including p95, worst, late count, elapsed, FPS and all four timing means and sample counts. Inspected restored menus and matched viewer frames. Node verified all nine combinations, twelve crops and state restoration.

**Exit** · editB.xml passed 85/85 and playB.xml passed 43/43 with zero skips. Lead ran repository and whitespace checks. verify08 independently matched 25 source hashes, all build, archive and extracted files and all 12 raw sample sets, and inspected the B captures. Softer distant faces, darker eye sockets and duller brass remain. The independent check finished before the final Play Mode report, which the lead verified separately.

**Open** · The host has no Iris Xe. From the live menu on the target laptop use 7 then B, 8 then B and G at 1080p with constant power settings and focus. Collect both Passage-08 timestamped CSVs and the Profile CSV. Compare Native at each resolution, assess moving transitions against F2 and repeat warm before selecting settings. Physical keyboard, alternate export location and prolonged thermal performance remain unverified. Stop at 08.

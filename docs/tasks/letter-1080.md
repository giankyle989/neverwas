# Windows 1080p comparison
## Current state
**Owner** · Benchmark recorded on task/letter-1080. Verify the current assignment before resuming.
**Revision** · f96e926 against c23aa24
**Status** · Windows builds and GTX 1660 runs complete. Vega 11 unavailable.
**Next** · Profile the pinned standalone regression and retry Vega once Windows exposes it.
**Limits** · No project upgrades, firmware or driver changes
## Specification
Build both Windows players at 6000.3.30f1. Compare identical uncapped 1080p runs with nonblank captures, complete frame logs and GPU identity. Check near and far transitions. Reject wrong adapters or resolutions. Preserve original worktrees.
## Plan
One lead owns records, editor, builds and runs. Three specialists read only. Three skills including neverwas-plan for lead and five tools (Git, nw.py, PowerShell, Unity and player).
- unity_integrator | neverwas-unity | Audit benchmark flags and walkthrough coverage
- technical_artist | neverwas-evidence | Inspect LOD boundaries and visual risks
- verification_engineer | neverwas-evidence | Independently check final results
## Evidence and handoff

### Standalone results

The pinned editor 6000.3.30f1 (2fdaaa454674) was missing. Its official installer passed the release checksum and signature checks. The archive utility only unpacked the wrapper. The signed installer succeeded under Local/Pinned/6000.3.30f1. The original worktrees stayed untouched. Unity serialized settings in Local/Game and the source check also flagged line endings. Restored all differing tracked inputs from f96e926 in the isolated copy and verified hashes before building the second player.

MakePlayer.Build produced Local/Builds/dev-original and dev-optimized. Development players include the benchmark flags. See Local/original-build.log and Local/optimized-build.log. No source changes. The GTX 1660 used Direct3D 11, PC quality, scale 1, 1920 × 1080. Local/run.ps1 ran -vfBenchmark -vf1080 in ABBAAB order, with 120 warmups followed by 600 samples each time. The camera renders into a texture and synchronizes one pixel readback. The probe removes the normal 60 FPS cap. FPS is 1000 divided by mean elapsed milliseconds across 1800 frames per build. GPU-only timings were unavailable.

| Revision | FPS by run | Pooled FPS | Mean ms | P95 ms | P99 ms |
| --- | --- | --- | --- | --- | --- |
| c23aa24 | 148.23 / 147.41 / 147.73 | 147.79 | 6.767 | 7.126 | 7.542 |
| f96e926 | 140.67 / 138.96 / 141.84 | 140.48 | 7.118 | 7.702 | 8.303 |

All 3600 samples stayed below 16.67 ms. The optimized build lost 4.9% throughput and increased reported total allocations from about 85 to 96 MiB. This measure covers the whole development player and differs from the earlier atlas-only measurement. No cause isolated. Keep c23aa24 as the performance reference. Check Local/GTX1660/results.csv, each player.log, benchmark.png and frames.csv.

### Walkthrough and adapter

Both -lodWalk passes produced identical walk.csv paths. Compared all 270 pairs of 1600 × 900 frames, inspected the switch sequences and same-camera 1080p stills at 2.72 m and 3.63 m. Entry switches at frames 41 and 64, return at 212 and 237. The far hair highlight and slight face and shoulder changes remain in both versions. No obvious new prop disappearance on this path. Coverage excludes free exploration. Open Local/GTX1660/walkthrough.html, switches.png and motion.png for review.

Only the NVIDIA adapter was present in Windows display, PCI and driver inventories. Local/Try-Vega.cmd runs the PowerShell probe and requires a Vega 11 renderer before benchmarking and opening the optimized player. The unavailable-adapter rejection was verified. Hardware execution is pending. No firmware or driver changes.

Independent verification confirmed the eight successful player logs, pooled timing results, capture sizes and matched route. The repository check passed. No merge or publication.

---
name: neverwas-unity
description: Implement or fix NEVERWAS Unity behavior, scene wiring, model imports, retries or outcome persistence. Use after or during project creation.
---

# Build and verify a playable change

Identify the smallest observable change and its owner in [Architecture](../../../docs/engineering/architecture.md). Inspect the actual Unity project before assuming a planned assembly or scene exists. If the task includes M1 setup, create the project using the [development guide](../../../docs/engineering/development-guide.md). Keep pre-production work free of stub Unity assets.

- For a rule, write the smallest command sequence that distinguishes success from failure. Check a fresh state and a reset state. For time changes compare stepped and jumped time and both sides of the cutoff.
- For a view or interaction, trace player input through one command to a visible result. Check interrupted dialogue, repeated input, and disposal on reset. Move assets with their metadata. Avoid rewriting unrelated scene serialization.
- For persistence, use a disposable profile. Exercise cancel, failed write, replay, and relaunch without touching a real accepted result.
- Run relevant Edit Mode or Play Mode checks and verify player-facing changes in the build when available. Name the tested sequence, target, and remaining gaps. Never count a missing project or empty test suite as a pass.

## Verify an assigned model import

Follow the [modeling procedure](../../../docs/engineering/3d-modeling.md). The Unity integrator owns import settings and assigned scene changes. Leave [Blender MCP](../../../docs/engineering/development-guide.md#blender-mcp) to its operator.

- **04 · C02** When an early import is in scope and Unity exists, compare against a one-metre cube and player height. Check facing, pivot, reach and module joins before detail.
- **15 · C10** Match the imported revision and paired `.meta` to the reviewed source. Check dimensions, axes, normals, tangents, material slots and any lightmap UVs. Walk the actual approaches through applicable LOD transitions. Check clearance against collision through the full motion. For an animated model, replay the work pose and difficult transition from 12. Compare measured runtime costs with the brief.
- Give the lead the import settings, measurements, captures and unresolved discrepancies. Repeat affected checks after changes to the source, export or importer. An early test leaves final import verification open.

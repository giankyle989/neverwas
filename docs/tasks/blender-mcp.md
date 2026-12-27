# Connect Blender to the NEVERWAS workflow

## Specification

Enable a project-local Blender MCP connection that specialists use for 3D asset tasks. Keep the game dictionary and unrelated tasks working. Use the installed Blender 5.3 add-on on loopback. Preserve user scenes, preferences and external project files. No game asset production, Unity setup, asset downloads, or remote generation in this task.

Accept when a fresh project session can query a real scene through MCP, an asset plan assigns one Blender operator and independent review, and an unrelated plan needs no Blender. Verify how to handle missing connections, mismatched documents and stale proposals.

## Plan

One lead owns the MCP configuration, local connection test, developer instructions and records. Three specialists work in parallel.

- `project_writer` owns the Blender specialist and asset reviewer roles and their skills.
- `harness_engineer` owns asset staffing and regression coverage in `tools/planning.py` and `tools/test_nw.py`.
- `scope_reviewer` checks scope, task persistence and the integrated asset workflow read-only.

Three skills govern the work. The lead uses `neverwas-plan`, the writer uses `skill-creator`, and the reviewer uses `neverwas-evidence`. Eight tools support the checks. The team uses Git and PowerShell for files, the engineer and lead use `nw.py` and `unittest` for local validation, and the lead uses uvx, Codex, Blender and Blender MCP to verify a scene query.

Pin the server to a compatible protocol, allow the local workflow, then test against an isolated scene. Verify planner behavior, run checks and request independent review. Stop the disposable session after testing.

## Evidence and handoff

The lead registered `blender` in [project configuration](../../.codex/config.toml). The writer added `blender_specialist`, `asset_reviewer`, `neverwas-blender` and `neverwas-asset-review`. The engineer added `--area blender` and three regression tests. The reviewer flagged target identity and recovery after a disconnect. The [operator instructions](../engineering/development-guide.md#blender-mcp) now cover both.

- A fresh project session exposed the four Blender tools and all four dictionary tools. All eight skills were discovered and validated. The writer also used uv to run the offline skill validator.
- `get_addon_status` returned Blender 5.3.1, add-on 2.3, and matching protocol 19 for `mcp-for-blender@2.5.3`. The listener bound to loopback only. The normal startup profile did not enable the add-on, so the specialist launches it for the assigned session.
- `get_scene_info` measured a 2 m cube with six quads. `look` returned a two-view PNG. A read-only `execute_blender_code` query confirmed the isolated PID, empty file path, clean scene and three default objects. The lead closed only this disposable session.
- The repository check and 25 tests passed, including both asset team sizes, numbered overrides and ordinary plans without Blender. No gameplay asset, export or Unity import was attempted.

Independent review passed for the saved workflow, role assignments and recorded connection evidence. The reviewer did not reopen Blender.

Next · When the first model is requested, create its own task record with `--area blender`, document the asset specification and verify the target scene. Keep Unity import checks open until the Unity project exists.

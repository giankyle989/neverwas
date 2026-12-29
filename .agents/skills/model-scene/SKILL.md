---
name: model-scene
description: Verify the assigned NEVERWAS Blender MCP session, protect the working file and save or reopen an authorized revision. Sole Blender operator only.
---

# Protect the Blender session

Only the assigned `blender_specialist` uses [Blender MCP](../../../docs/engineering/development-guide.md#blender-mcp). Identify the authorized file, scene, collection and output paths from the task.

For Before Midnight VQ3–6 follow [isolated sessions](../../../docs/engineering/vq-parallel.md). Use only `nw.py vq` on the assigned number and lead UUID. Its `probe` calls status, scene info and the Blender identity query. Use scoped `look` and `exec` for the remaining steps, including after any reconnect. Never call the default tools on 9876. That session belongs to VQ2.

1. Call `get_addon_status` and `get_scene_info`. Check the process identity, `bpy.data.filepath`, `bpy.data.is_dirty`, scene and target collection with a read-only `execute_blender_code` query where needed. Compare resolved paths with the assignment. On connection failure, protocol mismatch, unexpected file, unidentified untitled session or unexplained unsaved changes, leave the session untouched. Report the mismatch and continue only with existing evidence.
2. Use a verified isolated session for new work. Use `look` for baseline and subsequent inspections. Restrict execution to local `bpy` operations on the named asset and assigned outputs. Recheck the target and dirty state before writes and after interruptions. Preserve unrelated objects and shared data. Avoid global resets, preference changes, external processes and downloads.
3. Save only assigned revisions under `art/blender/`. Preserve the baseline, first assembly and any detailed source. Store views by revision in `Artifacts/`. Reopen the delivered revision in a clean isolated session, verify identity again and repeat the critical view. Return the resolved file, revision, measurements and evidence paths. On a failed reopen keep the saved review unverified.

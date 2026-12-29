"""Run once in a factory Blender, before loading any requested .blend."""
import os
from pathlib import Path

import bpy


@bpy.app.handlers.persistent
def select_port(_unused):
    port = int(os.environ["NW_VQ_PORT"])
    if port not in range(9877, 9881):
        raise ValueError("Unassigned VQ port")
    try:
        for scene in bpy.data.scenes:
            if scene.library is not None:
                raise ValueError("Use local scenes in VQ editors.")
            scene.blendermcp_port = port
            scene.blendermcp_auto_start_server = True
    except Exception:
        # A failed load handler does not cancel the add-on's persistent timer.
        import blender_mcp
        blender_mcp._blendermcp_unregister_auto_start()
        raise


# The add-on defers startup until the UI is ready. Override saved scene ports
# before its load handler queues a restart, without saving any preferences.
select_port(None)
bpy.app.handlers.load_post.insert(0, select_port)
with (Path(os.environ["NW_VQ_TEMP"]) / "editor.pid").open("x") as stream:
    print(os.getpid(), file=stream)

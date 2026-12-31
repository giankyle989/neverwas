"""Export Clerk-K or the previous Clerk-J in an isolated Blender 5.3 process.

Run from the repository root, using a new output filename each time.

blender --background --factory-startup art/blender/letter-realism/Clerk-K.blend --python-exit-code 1 --python art/blender/letter-realism/export_clerk.py -- ClerkRig-K-rebuilt.fbx

The output goes under Local/Clerk. No source edits are saved. The ring
indices below belong to the shared J and K layout. Recheck mapping when refitting.
"""

import hashlib
import re
import sys
from pathlib import Path
from tempfile import TemporaryDirectory

import bpy
import numpy as np


DIRECTORY = Path(__file__).resolve().parent
ROOT = DIRECTORY.parents[2]
SOURCES = {
    DIRECTORY / "Clerk-J.blend": "37f825f797588b810aa75cb1a149cbd9d8e551a9015dc9511746b78732fb83b8",
    DIRECTORY / "Clerk-K.blend": "f77d0d6f119a17f7d92fa810ac16b1238e1bbbeb48453d502f779be3211556ff",
}


def destination():
    args = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    if len(args) != 1 or not re.fullmatch(r"ClerkRig-[A-Za-z0-9_-]+\.fbx", args[0]):
        raise ValueError("Supply one new filename such as ClerkRig-K-rebuilt.fbx")
    folder = ROOT / "Local" / "Clerk"
    path = folder / args[0]
    if folder.resolve() != folder or path.exists() or path.is_symlink():
        raise FileExistsError(f"Refusing a redirected directory or existing output {path}")
    folder.mkdir(parents=True, exist_ok=True)
    return path


def points(obj):
    return np.array([v.co[:] for v in obj.data.vertices])


def sweep_uv(points, resolution):
    """Metres along a lock and mean arc length around each cross section."""
    rings = points.reshape(-1, resolution, 3)
    centre_steps = np.diff(rings.mean(axis=1), axis=0)
    along = np.r_[0, np.cumsum(np.linalg.norm(centre_steps, axis=1))]
    widths = np.linalg.norm(rings - np.roll(rings, -1, axis=1), axis=2)
    across = np.r_[0, np.cumsum(widths.mean(axis=0))[:-1]]
    return np.column_stack((np.repeat(along, resolution), np.tile(across, len(rings))))


def write_channels(obj, desk_xy):
    mesh = obj.data
    rest = points(obj)
    indices = np.array([loop.vertex_index for loop in mesh.loops])
    # The shader reconstructs the rest position from two UV pairs.
    rest_xz = rest[:, [0, 2]]
    rest_y = np.column_stack((rest[:, 1], np.zeros(len(rest))))
    detail = np.zeros_like(rest_xz)
    if obj.name == "Body":
        detail = desk_xy
    elif obj.name in {"Nails", "HairWisps"}:
        # Nails store lateral and root-to-tip fractions. Wisps use metres.
        detail[indices] = np.array([v.uv[:] for v in mesh.uv_layers["Flow"].data])
    elif obj.name in {"FaceFringe", "FaceLocks"}:
        for start in range(0, len(rest), 540):
            detail[start:start + 540] = sweep_uv(rest[start:start + 540], 20)
    elif obj.name == "FaceHair":
        detail[:2880] = sweep_uv(rest[:2880], 96)
        for start in (2880, 3240):
            detail[start:start + 360] = sweep_uv(rest[start:start + 360], 12)

    while mesh.uv_layers:
        mesh.uv_layers.remove(mesh.uv_layers[0])
    for name, values in (("RestXZ", rest_xz), ("RestY", rest_y), ("Detail", detail)):
        if values.shape != (len(rest), 2) or not np.all(np.isfinite(values)):
            raise ValueError(f"Invalid {name} coordinates on {obj.name}")
        layer = mesh.uv_layers.new(name=name, do_init=False)
        layer.data.foreach_set("uv", np.asarray(values[indices], dtype=np.float32).ravel())
    mesh.uv_layers.active_index = 0
    mesh.uv_layers[0].active_render = True
    mesh.update()


def prepare(scene):
    body = scene.objects["Body"]
    scene.frame_set(1)
    bpy.context.view_layer.objects.active = body
    body.select_set(True)
    bpy.ops.object.modifier_apply(modifier="Covered by clothing")
    if len(body.data.vertices) != 10428:
        raise ValueError("Unexpected masked body topology")
    body.vertex_groups.remove(body.vertex_groups["VisibleSkin"])

    # Sample after masking so the evaluated and exported indices agree.
    scene.frame_set(31)
    depsgraph = bpy.context.evaluated_depsgraph_get()
    desk_xy = points(body.evaluated_get(depsgraph))[:, :2]
    scene.frame_set(1)
    for obj in scene.objects:
        if obj.type == "MESH":
            write_channels(obj, desk_xy)
        obj.select_set(True)
    if len(bpy.context.selected_objects) != 31:
        raise ValueError("Expected 30 meshes and one armature")


def main():
    scene = bpy.context.scene
    source = Path(bpy.data.filepath).resolve()
    if (not bpy.app.background or bpy.data.is_dirty or
            source not in SOURCES or
            hashlib.sha256(source.read_bytes()).hexdigest() != SOURCES[source]):
        raise RuntimeError("Open an unmodified Clerk-K.blend or Clerk-J.blend in background mode")
    if (scene.name != "PostalClerk" or len(scene.objects) != 31 or
            (scene.frame_start, scene.frame_end, scene.render.fps) != (1, 31, 30) or
            scene.unit_settings.scale_length != 1):
        raise RuntimeError("Unexpected clerk scene, animation or scale")
    path = destination()
    prepare(scene)
    # Reserve the final file exclusively only after Blender has finished.
    with TemporaryDirectory(dir=path.parent) as temp:
        staged = Path(temp) / path.name
        result = bpy.ops.export_scene.fbx(
            filepath=str(staged), use_selection=True, object_types={"ARMATURE", "MESH"},
            apply_scale_options="FBX_SCALE_UNITS", axis_forward="Z", axis_up="Y",
            add_leaf_bones=False, use_mesh_modifiers=False, mesh_smooth_type="OFF",
            bake_anim=True, bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False,
            bake_anim_simplify_factor=0.0, bake_anim_step=1.0, use_triangles=True,
            path_mode="STRIP",
        )
        if "FINISHED" not in result:
            raise RuntimeError("FBX export failed")
        payload = staged.read_bytes()
        with path.open("xb") as stream:
            stream.write(payload)
    print(path, hashlib.sha256(payload).hexdigest())


if __name__ == "__main__":
    main()

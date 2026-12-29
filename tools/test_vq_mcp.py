"""Regression cases for VQ routing and editor-side checks, without a live bridge."""
import io
import os
from contextlib import redirect_stdout
from pathlib import Path
import sys
import tempfile
from types import SimpleNamespace
import unittest
from unittest.mock import patch

import vq_mcp


class BridgeTests(unittest.TestCase):
    def setUp(self):
        self.root = Path(self.enterContext(tempfile.TemporaryDirectory())).resolve()
        self.slug = "bm-vq03-wave"
        self.art = self.root / "Artifacts" / self.slug
        self.art.mkdir(parents=True)
        self.script = self.art / "demo.py"
        self.script.write_text("reached = VQ_SOURCE, VQ_ARTIFACTS")
        self.args = SimpleNamespace(owner="test", vq_action="exec", scene="Scene", file=None,
                                    dirty=False, render=False, script=self.script)
        self.scene = SimpleNamespace(name="Scene")
        self.bpy = SimpleNamespace(
            types=SimpleNamespace(blendermcp_server=SimpleNamespace(port=9877)),
            data=SimpleNamespace(filepath="", is_dirty=False),
            context=SimpleNamespace(scene=self.scene, collection=None),
            app=SimpleNamespace(is_job_running=lambda _: False, version_string="fixture"))
        self.enterContext(patch.dict(os.environ, NW_VQ_SLUG=self.slug, NW_VQ_OWNER="test"))
        self.enterContext(patch.dict(sys.modules, bpy=self.bpy))
        self.enterContext(redirect_stdout(io.StringIO()))

    def code(self):
        return vq_mcp.request(self.root, self.args, self.slug, 9877, os.getpid())["code"]

    def test_default_and_other_connections_blocked(self):
        guard = vq_mcp.only_editor(("127.0.0.1", 9877))
        guard("socket.connect", (None, ("127.0.0.1", 9877)))
        for dest in [("localhost", 9876), ("127.0.0.1", 9876), ("127.0.0.1", 9878), ("::1", 9877)]:
            with self.subTest(dest=dest), self.assertRaises(PermissionError):
                guard("socket.connect", (None, dest))

    def test_script_cannot_be_submitted_for_wrong_port_or_tree(self):
        for port in [9876, 9878]:
            with self.assertRaises(ValueError):
                vq_mcp.request(self.root, self.args, self.slug, port, os.getpid())
        self.args.script = self.root / "other.py"
        self.args.script.write_text("print(1)")
        with self.assertRaisesRegex(ValueError, "inside"):
            self.code()

    def test_editor_rejects_changed_identity_before_body(self):
        code = self.code()
        called = {}
        exec(code, called)
        self.assertEqual(called["reached"], (self.root / "art/blender" / self.slug, self.art))
        for change in [patch.object(self.bpy.data, "is_dirty", True),
                       patch.object(self.bpy.data, "filepath", str(self.root / "wrong.blend")),
                       patch.object(self.bpy.types.blendermcp_server, "port", 9876),
                       patch.dict(os.environ, NW_VQ_OWNER="foreign"),
                       patch.dict(os.environ, NW_VQ_SLUG="bm-vq04-station"),
                       patch.object(self.scene, "name", "another scene"),
                       patch.object(self.bpy.app, "is_job_running", lambda _: True),
                       patch.object(os, "getpid", return_value=1)]:
            called = {}
            with change, self.assertRaises(RuntimeError):
                exec(code, called)
            self.assertNotIn("reached", called)

    def test_owned_saved_scene_and_expected_dirty_state(self):
        source = self.root / "art/blender" / self.slug / "r1.blend"
        source.parent.mkdir(parents=True)
        source.touch()
        self.args.file = source
        self.bpy.data.filepath = str(source)
        self.args.dirty = self.bpy.data.is_dirty = True
        exec(self.code(), {})
        self.args.vq_action = "close"
        with self.assertRaises(ValueError):
            self.code()

    def test_direct_render_requires_reservation_flag(self):
        self.script.write_text("bpy.ops.render.render(write_still=True)")
        with self.assertRaisesRegex(ValueError, "render-lock"):
            self.code()
        self.args.render = True
        self.assertIn("VQ_RENDER = True", self.code())


if __name__ == "__main__":
    unittest.main()

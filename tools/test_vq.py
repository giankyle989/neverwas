"""Exercise the VQ commands in a private checkout with simulated Blender processes."""
import argparse
from concurrent.futures import ThreadPoolExecutor
from contextlib import redirect_stdout
from hashlib import sha256
import io
import json
from pathlib import Path
import runpy
from tempfile import TemporaryDirectory
from threading import Barrier
from types import SimpleNamespace
import unittest
from unittest.mock import Mock, patch
from uuid import uuid4

import nw
import vq


class BootstrapTests(unittest.TestCase):
    def test_startup_and_reload_replace_saved_default_before_addon_runs(self):
        existing = object()
        handlers = SimpleNamespace(persistent=lambda callback: callback, load_post=[existing])
        scene = SimpleNamespace(library=None, blendermcp_port=9876)
        bpy = SimpleNamespace(app=SimpleNamespace(handlers=handlers), data=SimpleNamespace(scenes=[scene]))
        addon = Mock()
        self.enterContext(patch.dict("sys.modules", bpy=bpy, blender_mcp=addon))
        temp = self.enterContext(TemporaryDirectory())
        bootstrap = str(Path(vq.__file__).with_name("vq_boot.py"))
        with patch.dict("os.environ", NW_VQ_PORT="9876", NW_VQ_TEMP=temp):
            with self.assertRaises(ValueError):
                runpy.run_path(bootstrap)
        self.assertEqual([existing], handlers.load_post)
        with patch.dict("os.environ", NW_VQ_PORT="9879", NW_VQ_TEMP=temp):
            runpy.run_path(bootstrap)
            self.assertEqual(9879, scene.blendermcp_port)
            self.assertIs(existing, handlers.load_post[1])
            loaded = SimpleNamespace(library=None, blendermcp_port=9876)
            bpy.data.scenes = [loaded]
            handlers.load_post[0](None)
            self.assertEqual(9879, loaded.blendermcp_port)
            self.assertTrue(loaded.blendermcp_auto_start_server)
            addon._blendermcp_unregister_auto_start.assert_not_called()
            linked = SimpleNamespace(library=object(), blendermcp_port=9876)
            bpy.data.scenes = [linked]
            with self.assertRaisesRegex(ValueError, "local scenes"):
                handlers.load_post[0](None)
            addon._blendermcp_unregister_auto_start.assert_called_once()
            self.assertEqual(9876, linked.blendermcp_port)


class VisualQualityTests(unittest.TestCase):
    def setUp(self):
        self.root = Path(self.enterContext(TemporaryDirectory())).resolve()
        self.enterContext(patch.object(nw, "ROOT", self.root))
        # Exercise lease and editor logic here. Real Git routing is in test_vq_tree.
        self.enterContext(patch.object(vq.worktrees, "primary", return_value=self.root))
        self.enterContext(patch.object(vq.worktrees, "validate"))
        self.master = self.root / "art/blender/bm-supper-thumb/Marta-Saloon-Thumb-14.blend"
        self.master.parent.mkdir(parents=True)
        self.master.write_bytes(b"approved")
        self.enterContext(patch.object(vq, "APPROVED", sha256(b"approved").hexdigest()))
        self.local = self.root / "Local/vq"
        self.lease = self.local / "bm-vq03-wave.json"
        self.owner = str(uuid4())
        self.other = str(uuid4())
        self.ports = {9876: 222}
        self.processes = {222: "spill"}
        self.listener = self.enterContext(patch.object(vq, "listener", side_effect=self.ports.get))
        self.enterContext(patch.object(vq, "identity", side_effect=self.processes.get))
        self.launch = self.enterContext(patch.object(vq, "launch", side_effect=self.start))
        self.bridge = self.enterContext(patch("vq_mcp.run"))

    def start(self, root, slug, port, source, owner):
        self.assertEqual(self.root, root)
        self.assertNotIn(port, self.ports)
        pid = port + 100
        self.ports[port] = pid
        self.processes[pid] = slug
        return pid, slug

    def command(self, action, number=3, *options, owner=None):
        argv = ["nw.py", "vq", action, str(number)]
        if action != "status":
            argv.extend(("--owner", self.owner if owner is None else owner))
        with patch("sys.argv", argv + list(map(str, options))), redirect_stdout(io.StringIO()) as out:
            nw.main()
        return out.getvalue()

    def test_plan_requires_a_matching_claim(self):
        slug = "bm-vq03-wave"
        with self.assertRaises(ValueError):
            nw.check_plan_tree(slug, self.owner)
        self.command("claim")
        for owner in (self.other, None):
            with self.assertRaises(ValueError):
                nw.check_plan_tree(slug, owner)
        nw.check_plan_tree(slug, self.owner)
        lease = json.loads(self.lease.read_bytes())
        for field in ("pid", "start", "port", "pending"):
            bad = lease.copy()
            if field in ("pid", "start"):
                del bad[field]
            else:
                bad[field] = 9876 if field == "port" else True
            self.lease.write_text(json.dumps(bad))
            with self.subTest(field=field), self.assertRaises(ValueError):
                nw.check_plan_tree(slug, self.owner)

    def test_spill_is_status_only(self):
        status = self.command("status", 2)
        self.assertIn("bm-vq02-spill", status)
        self.assertIn("9876", status)
        for action in ("claim", "release", "launch", "verify", "render-lock", "render-unlock",
                       "probe", "look", "exec", "close"):
            with self.subTest(action=action), self.assertRaisesRegex(ValueError, "2|spill|9876"):
                self.command(action, 2)
        self.assertFalse(list(self.local.glob("*.json")))
        self.launch.assert_not_called()
        self.bridge.assert_not_called()

    def test_fixed_routes_have_independent_owners(self):
        for number, slug, port in ((3, "bm-vq03-wave", 9877), (4, "bm-vq04-station", 9878),
                                   (5, "bm-vq05-crossing", 9879), (6, "bm-vq06-departure", 9880)):
            with self.subTest(number=number):
                owner = str(uuid4())
                self.command("claim", number, owner=owner)
                self.command("launch", number, owner=owner)
                self.launch.assert_called_with(self.root, slug, port, None, owner)
                self.command("verify", number, owner=owner)
                lease = json.loads((self.local / f"{slug}.json").read_text())
                self.assertEqual((owner, port, self.ports[port]),
                                 (lease["owner"], lease["port"], lease["pid"]))
        self.assertEqual(5, len(self.ports))
        self.assertEqual(222, self.ports[9876])
        self.bridge.assert_not_called()

    def test_simultaneous_distinct_chats_can_all_claim(self):
        parser = argparse.ArgumentParser()
        vq.configure(parser.add_subparsers())
        ready = Barrier(4)

        def claim(number):
            owner = str(uuid4())
            args = parser.parse_args(["vq", "claim", str(number), "--owner", owner])
            ready.wait(timeout=5)
            vq.run(self.root, args)
            return owner

        with ThreadPoolExecutor(4) as pool, redirect_stdout(io.StringIO()):
            owners = list(pool.map(claim, range(3, 7)))
        actual = [json.loads(path.read_text())["owner"] for path in self.local.glob("bm-vq*.json")]
        self.assertCountEqual(owners, actual)

    def test_simultaneous_claim_has_one_winner(self):
        parser = argparse.ArgumentParser()
        vq.configure(parser.add_subparsers())
        ready = Barrier(2)

        def claim(owner):
            args = parser.parse_args(["vq", "claim", "3", "--owner", owner])
            ready.wait(timeout=5)
            try:
                vq.run(self.root, args)
            except (ValueError, FileExistsError):
                return None
            return owner

        with ThreadPoolExecutor(2) as pool, redirect_stdout(io.StringIO()):
            results = list(pool.map(claim, (self.owner, self.other)))
        self.assertCountEqual([None, json.loads(self.lease.read_text())["owner"]], results)

    def test_foreign_owner_cannot_act_or_release(self):
        with self.assertRaisesRegex(ValueError, "(?i)owner|uuid"):
            self.command("claim", owner="wave")
        self.command("claim")
        before = self.lease.read_bytes()
        with self.assertRaises(ValueError):
            self.command("claim", 4)
        for action in ("claim", "launch", "release", "render-lock", "verify", "probe", "look", "exec", "close"):
            with self.subTest(action=action), self.assertRaisesRegex(ValueError, "(?i)owner|claim|lease"):
                self.command(action, owner=self.other)
        self.assertEqual(before, self.lease.read_bytes())
        self.launch.assert_not_called()
        self.bridge.assert_not_called()
        self.command("release")
        self.command("claim", owner=self.other)
        self.assertEqual(self.other, json.loads(self.lease.read_text())["owner"])

    def test_render_reservation_survives_foreign_unlock_and_early_release(self):
        self.command("claim")
        self.command("claim", 4, owner=self.other)
        self.command("render-lock")
        lock = self.local / "render.json"
        before = lock.read_bytes()
        for action in ("render-lock", "render-unlock"):
            with self.subTest(action=action), self.assertRaises(ValueError):
                self.command(action, 4, owner=self.other)
        with self.assertRaisesRegex(ValueError, "(?i)render"):
            self.command("release")
        self.assertEqual(before, lock.read_bytes())
        self.command("render-unlock")
        self.command("render-lock", 4, owner=self.other)
        self.assertEqual(self.other, json.loads(lock.read_text())["owner"])

    def test_render_request_requires_this_lanes_lock_before_mcp(self):
        self.command("claim")
        self.command("launch")
        script = self.root / "Artifacts/bm-vq03-wave/check.py"
        script.parent.mkdir(parents=True, exist_ok=True)
        script.write_text("assert VQ_RENDER")
        options = ("--script", script, "--scene", "Factory", "--render")
        with self.assertRaisesRegex(ValueError, "(?i)render"):
            self.command("exec", 3, *options)
        self.bridge.assert_not_called()
        self.command("render-lock")
        self.command("exec", 3, *options)
        self.bridge.assert_called_once()
        root, args, slug, port, pid = self.bridge.call_args.args
        self.assertEqual((self.root, "bm-vq03-wave", 9877, self.ports[9877]), (root, slug, port, pid))
        self.assertEqual((self.owner, "Factory", True), (args.owner, args.scene, args.render))
        self.command("render-unlock")
        with self.assertRaisesRegex(ValueError, "(?i)render"):
            self.command("exec", 3, *options)
        self.bridge.assert_called_once()

    def test_only_existing_owned_blend_can_be_launched(self):
        self.command("claim")
        wave = self.root / "art/blender/bm-vq03-wave"
        wave.mkdir(parents=True, exist_ok=True)
        other = wave / "../bm-vq04-station/study.blend"
        sibling = wave.parent / "bm-vq03-wave-copy/study.blend"
        for file in (other, sibling, wave / "notes.py"):
            file.parent.mkdir(parents=True, exist_ok=True)
            file.touch()
        alias = wave / "master.blend"
        alias.hardlink_to(self.master)
        for file in (other, sibling, wave / "notes.py", wave / "missing.blend", self.master, alias):
            with self.subTest(file=file), self.assertRaises((ValueError, FileNotFoundError)):
                self.command("launch", 3, "--file", file)
        self.launch.assert_not_called()
        source = wave / "wave 1.blend"
        source.touch()
        self.command("launch", 3, "--file", source.relative_to(self.root))
        self.launch.assert_called_once_with(self.root, "bm-vq03-wave", 9877, source, self.owner)

    def test_uncertain_startup_prevents_duplicate_launch_or_release(self):
        self.command("claim")
        self.launch.side_effect = TimeoutError("unknown startup result")
        with self.assertRaises(TimeoutError):
            self.command("launch")
        for action in ("launch", "release", "probe"):
            with self.subTest(action=action), self.assertRaisesRegex(ValueError, "(?i)pending"):
                self.command(action)
        self.launch.assert_called_once()
        self.bridge.assert_not_called()

    def test_changed_master_blocks_claim_and_launch(self):
        self.command("claim")
        self.command("render-lock")
        self.master.write_bytes(b"changed")
        for action, number in (("claim", 4), ("launch", 3)):
            with self.subTest(action=action), self.assertRaisesRegex(ValueError, "(?i)master|approved|hash"):
                self.command(action, number, owner=self.other if number == 4 else self.owner)
        self.assertFalse((self.local / "bm-vq04-station.json").exists())
        self.launch.assert_not_called()
        self.command("render-unlock")
        self.command("release")
        self.assertFalse(self.lease.exists())

    def test_corrupt_lease_cannot_redirect_to_spill(self):
        self.command("claim")
        self.command("launch")
        lease = json.loads(self.lease.read_text())
        lease.update(port=9876, pid=222, start="spill")
        self.lease.write_text(json.dumps(lease))
        self.listener.reset_mock()
        with self.assertRaises(ValueError):
            self.command("probe")
        self.bridge.assert_not_called()
        self.assertNotIn(9876, [call.args[0] for call in self.listener.call_args_list])

    def test_port_taken_after_claim_never_falls_back(self):
        self.command("claim")
        self.ports[9877] = 777
        with self.assertRaisesRegex(ValueError, "9877|(?i:port|listener)"):
            self.command("launch")
        self.launch.assert_not_called()
        self.assertEqual({9877}, {call.args[0] for call in self.listener.call_args_list})

    def test_verify_checks_listener_and_creation_time_each_time(self):
        self.command("claim")
        self.command("launch")
        self.command("verify")
        pid = self.ports.pop(9877)
        with self.assertRaises(ValueError):
            self.command("release")
        for listener, stamp in ((None, "bm-vq03-wave"), (444, "bm-vq03-wave"),
                                (pid, "reused"), (pid, None)):
            self.ports[9877] = listener
            self.processes[pid] = stamp
            with self.subTest(listener=listener, stamp=stamp):
                with self.assertRaises(ValueError):
                    self.command("verify")
                with self.assertRaises(ValueError):
                    self.command("probe")
        self.bridge.assert_not_called()
        self.assertTrue(self.lease.exists())
        del self.ports[9877]
        self.command("release")
        self.assertFalse(self.lease.exists())

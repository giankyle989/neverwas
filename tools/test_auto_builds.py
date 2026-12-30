"""Adversarial fixtures for the opt-in build commands. No player or editor launches."""
from contextlib import redirect_stdout
from io import StringIO
import json
import os
import struct
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

import nw
from autonomy.builds import manifest


def report(*names, metadata='test-platform="EditMode" revision="r1"'):
    cases = "".join(f'<test-case result="Passed" fullname="{name}"/>' for name in names)
    return (f'<test-run result="Passed" total="{len(names)}" passed="{len(names)}" '
            f'{metadata}>{cases}</test-run>').encode()


class BuildTests(unittest.TestCase):
    def setUp(self):
        self.root = Path(self.enterContext(tempfile.TemporaryDirectory())).resolve()
        self.commit = "a" * 40
        self.changes = ""
        self.enterContext(patch("autonomy.builds._git", side_effect=self.git))
        self.folder = self.root / "Builds/demo-r1"
        self.exe = self.folder / "Neverwas.exe"
        self.data = self.folder / "Data/scene"
        self.data.parent.mkdir(parents=True)
        header = struct.pack("<2s58xI4sHH12xHHH", b"MZ", 64, b"PE\0\0", 0x8664, 1, 240, 2, 0x20b)
        self.exe.write_bytes(header.ljust(512, b"\0") + b"fixture.exe")
        self.data.write_bytes(b"fixture.data")
        self.edit = self.root / "Artifacts/r1-EditMode.xml"
        self.play = self.root / "Artifacts/r1-PlayMode.xml"
        self.edit.parent.mkdir()
        self.edit.write_bytes(report("Edit"))
        self.play.write_bytes(report("Play", metadata=""))
        self.path = self.root / "Local/autonomy/build-r1.json"

    def git(self, root, *args):
        self.assertEqual(self.root, root)
        if args[0] == "status":
            self.assertEqual("NeverwasPrototype", args[-1])
            return self.changes
        return str(root) if "--show-toplevel" in args else self.commit

    def record(self, digest=None):
        return manifest(self.root, "r1", self.folder.name, digest=digest)

    def cli(self, op, *args):
        with (patch.object(nw, "ROOT", self.root), redirect_stdout(StringIO()) as output,
              patch("sys.argv", ["nw", "autonomy", op, "r1", "--build", self.folder.name, *args])):
            nw.main()
        return json.loads(output.getvalue())

    def test_pinned_cli_replay_exposes_missing_metadata(self):
        result = self.cli("build-manifest")
        self.assertEqual("EditMode", result["reports"]["EditMode"]["platform"])
        self.assertIsNone(result["reports"]["PlayMode"]["revision"])
        self.assertEqual(result, self.cli("build-verify", "--digest", result["digest"]))
        self.assertEqual(2, result["file_count"])
        self.assertEqual(self.commit, result["commit"])
        for op in ("build-verify", "status"):
            with self.assertRaises(ValueError):
                self.cli(op)

    def test_same_size_and_timestamp_swaps_and_immutable_replay(self):
        initial = self.record()
        saved = self.path.read_bytes()
        for file, old, new in [(self.exe, b"fixture", b"changed"), (self.data, b"data", b"swap"),
                               (self.edit, b'"Edit"', b'"Test"'), (self.play, b"Play", b"Game")]:
            with self.subTest(file=file):
                content = file.read_bytes()
                stamp = file.stat().st_mtime_ns
                file.write_bytes(content.replace(old, new, 1))
                os.utime(file, ns=(stamp, stamp))
                with self.assertRaisesRegex(ValueError, "changed"):
                    self.record(initial["digest"])
                with self.assertRaisesRegex(ValueError, "manifest differs"):
                    self.record()
                self.assertEqual(saved, self.path.read_bytes())
                file.write_bytes(content)
                self.assertEqual(initial, self.record(initial["digest"]))

    def test_client_pin_source_and_record_all_required(self):
        digest = self.record()["digest"]
        with self.assertRaisesRegex(ValueError, "changed"):
            self.record("0" * 64)
        self.changes = " M NeverwasPrototype/Assets/test.cs"
        with self.assertRaisesRegex(ValueError, "uncommitted"):
            self.record(digest)
        self.changes = ""
        self.commit = "b" * 40
        with self.assertRaisesRegex(ValueError, "changed"):
            self.record(digest)
        self.commit = "a" * 40
        self.path.write_bytes(b"{}")
        with self.assertRaisesRegex(ValueError, "manifest differs"):
            self.record(digest)

    def test_invalid_and_duplicate_evidence_cannot_publish(self):
        for data in (report(), report(""), report("Edit", "Edit"), report("Other", "Play"),
                     report("Edit", metadata='testPlatform="PlayMode"'),
                     report("Edit", metadata='revision="r2"'), report("Edit", metadata='skipped="1"'),
                     report("Edit").replace(b"Passed", b"Failed"), b"<bad>"):
            self.edit.write_bytes(data)
            with self.subTest(data=data), self.assertRaises(ValueError):
                self.record()
            self.assertFalse(self.path.exists())

    def test_invalid_paths_or_empty_executable(self):
        for rev, build in (("../r1", "demo-r1"), ("r1", "demo-r2"), ("r1", "../demo-r1")):
            with self.assertRaises(ValueError):
                manifest(self.root, rev, build)
        for invalid in (b"plain text", self.exe.read_bytes().replace(b"PE", b"XX")):
            self.exe.write_bytes(invalid)
            with self.assertRaisesRegex(ValueError, "player header"):
                self.record()
        self.exe.write_bytes(b"")
        with self.assertRaisesRegex(ValueError, "empty"):
            self.record()

    def test_redirected_input_and_output(self):
        outside = self.root / "outside"
        outside.mkdir()
        for folder in (self.folder / "extra", self.root / "Local"):
            if os.name == "nt":
                import _winapi
                _winapi.CreateJunction(str(outside), str(folder))
            else:
                folder.symlink_to(outside, target_is_directory=True)
            with self.assertRaisesRegex(ValueError, "unsafe"):
                self.record()
            if os.name == "nt":
                folder.rmdir()
            else:
                folder.unlink()
            self.assertEqual([], list(outside.iterdir()))

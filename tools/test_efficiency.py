"""Exercise new commands in disposable roots with no live Unity, chat or profile access."""
from contextlib import redirect_stdout
from io import StringIO
from pathlib import Path
import os
import shutil
import struct
import tempfile
import unittest
from unittest.mock import patch
import zlib

import delivery
import metrics
import nw
import visual


def png(pixels):
    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))

    header = struct.pack(">IIBBBBB", len(pixels), 1, 8, 2, 0, 0, 0)
    return (b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", header)
            + chunk(b"IDAT", zlib.compress(b"\0" + b"".join(pixels))) + chunk(b"IEND", b""))


class WorkflowTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        for name in (nw.PLAN, "docs/planning/phase-2.md"):
            self.put(name, (nw.ROOT / name).read_text(encoding="utf-8"))

    def put(self, name, value):
        path = self.root / name
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(value, encoding="utf-8")
        return path

    def cli(self, *args):
        stream = StringIO()
        with patch.object(nw, "ROOT", self.root), patch("sys.argv", ["nw.py", *args]), redirect_stdout(stream):
            nw.main()
        return stream.getvalue().strip()

    def test_staffing_and_protected_work(self):
        args = ("plan", "--brief", "Correct spelling", "--area")
        self.assertIn("0 specialists", self.cli(*args, "docs", "--scope", "trivial"))
        draft = self.cli(*args, "harness", "--scope", "isolated")
        self.assertIn("1 independent reviewer", draft)
        self.assertIn("verification_engineer", draft)
        self.assertIn("3 parallel specialists", self.cli(*args, "harness"))
        for area in ("simulation", "scenario", "blender", "cutscene", "qa", "persistence"):
            with self.subTest(area=area), self.assertRaises(ValueError):
                self.cli(*args, area, "--scope", "isolated")
        with self.assertRaises(ValueError):
            self.cli("plan", "1.2", "--area", "docs", "--scope", "trivial")

    def test_status_without_false_completion(self):
        self.put("docs/tasks/titanic-m1.md", "## Evidence and handoff\nPending implementation.")
        self.put("docs/project-record.md", "## Letter room in progress\n[Current](./tasks/letter.md)")
        self.put("docs/tasks/letter.md", "## Current state\n**Status** · In progress")
        for cmd in ("status", "dashboard", "plan"):
            self.assertIn("Letter room", self.cli(cmd))
            self.assertNotIn("Ada at the lamp", self.cli(cmd))
            self.assertNotIn("numbered tasks complete", self.cli(cmd))
        status = self.cli("status", "--phase", "all")
        self.assertIn("numbered tasks complete", status)
        self.assertIn("Ada at the lamp | Started", status)
        self.assertNotIn("Evidence recorded", status)
        self.assertNotIn("Titanic", self.cli("status", "--phase", "1"))
        self.assertNotIn("numbered", self.cli("status", "--phase", "2"))
        self.assertFalse((self.root / "Local").exists())

    def fixture(self):
        self.put("Builds/Titanic-dev-m1c/Neverwas.exe", "fixture")
        for mode in ("EditMode", "PlayMode"):
            report = (f'<test-run result="Passed" total="1" passed="1">'
                      f'<test-case fullname="Titanic.{mode}" result="Passed"/></test-run>')
            self.put(f"Artifacts/m1c-{mode}.xml", report)
        self.put("docs/tasks/titanic-m1.md", "Private context\n## Evidence and handoff\n"
                 "m1c-EditMode.xml and m1c-PlayMode.xml\n**Limits** · Proxy poses\n"
                 "**Next** · Try a missed reunion.\n")

    def test_fresh_handoff_checks_and_duplicate(self):
        self.fixture()
        args = ("handoff", "1", "m1c", "--released", "--reviewed", "--no-successor")
        brief = self.cli(*args)
        self.assertIn("Lead Titanic M2", brief)
        self.assertIn("titanic-m2 task worktree", brief)
        self.assertNotIn("for every command", brief)
        self.assertIn("missed reunion", brief)
        self.assertNotIn("Private context", brief)
        self.assertFalse(delivery.record(self.root, 2).exists())
        with self.assertRaises(ValueError):
            self.cli(*args[:-1])
        with self.assertRaises(ValueError):
            self.cli("handoff", "5", "m5a", *args[3:])
        self.put("docs/tasks/titanic-m2.md", "Reserved")
        with self.assertRaisesRegex(ValueError, "already exists"):
            self.cli(*args)

    def test_stale_failed_or_locked_evidence(self):
        self.fixture()
        args = ("handoff", "1", "m1c", "--released", "--reviewed", "--no-successor")
        report = self.root / "Artifacts/m1c-EditMode.xml"
        os.utime(report, (2000000000, 2000000000))
        with self.assertRaisesRegex(ValueError, "changed after"):
            self.cli(*args)
        for bad in ('<test-run result="Failed"/>', '<test-run result="Passed" passed="1"/>',
                    report.read_text().replace("Titanic", "London"),
                    report.read_text().replace('total="1"', 'skipped="1" total="1"')):
            report.write_text(bad)
            with self.assertRaisesRegex(ValueError, "complete passing"):
                self.cli(*args)
        self.put("NeverwasPrototype/Temp/UnityLockfile", "")
        with self.assertRaisesRegex(ValueError, "open"):
            self.cli(*args)

    def test_handoff_rejects_revision_mix_and_blockers(self):
        self.fixture()
        args = ("handoff", "1", "m1c", "--released", "--reviewed", "--no-successor")
        with self.assertRaisesRegex(ValueError, "matching"):
            self.cli(*args, "--build", "Titanic-dev-m1ca")
        path = delivery.record(self.root, 1)
        original = path.read_text(encoding="utf-8")
        path.write_text(original + "**Delivery** · blocked\n", encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "blocked"):
            self.cli(*args)
        self.assertIn("Blocked", self.cli("status", "--phase", "2"))
        source = self.root / "Artifacts/m1c-EditMode.xml"
        self.put("Artifacts/m1c-PlayMode.xml", source.read_text())
        path.write_text(original, encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "separate"):
            self.cli(*args)

    def test_timing_usage_and_dashboard(self):
        self.cli("--track", "test-run", "status")
        with self.assertRaises(ValueError):
            self.cli("--track", "test-run", "task", "999.9")
        self.cli("usage", "test-run", "--tokens-in", "800", "--tokens-out", "102", "--usd", "0.02")
        self.cli("usage", "other", "--seconds", "8")
        rows = list(metrics.totals(self.root))
        self.assertEqual(rows[0][4:], ("-", "-", "-"))
        self.assertEqual(rows[1][1:3], ("2", "1"))
        self.assertEqual(rows[1][4:], ("800", "102", "0.0200"))
        self.assertIn("test-run", self.cli("dashboard"))
        page = Path(self.cli("dashboard", "--html")).read_text(encoding="utf-8")
        self.assertNotIn("Ada at the lamp", page)
        self.assertIn("test-run", page)
        self.assertNotIn("999.9", (self.root / "Local/harness/metrics.jsonl").read_text())
        for values in (("--usd", "nan"), ("--seconds", "-1"), ("--tokens-in", "2"), ()):
            with self.assertRaises(ValueError):
                self.cli("usage", "test-run", *values)

    def test_capture_threshold_and_missing_set(self):
        self.assertEqual(visual.different(b"\0\1\2\3", b"\0\1\2\4", 1), 0)
        self.assertEqual(visual.different(b"\0\1\2\3", b"\0\1\2\4", 0), 1)
        self.put("base/a.png", "invalid")
        self.put("new/b.png", "invalid")
        with self.assertRaisesRegex(ValueError, "Unmatched"):
            self.cli("visual", str(self.root / "base"), str(self.root / "new"))

    @unittest.skipUnless(shutil.which("powershell.exe"), "Windows PNG decoder")
    def test_png_visual_regression(self):
        a, b = self.root / "a.png", self.root / "b.png"
        black, white = b"\0\0\0", b"\xff\xff\xff"
        a.write_bytes(png([black, white]))
        b.write_bytes(a.read_bytes())
        args = ("visual", str(a), str(b))
        self.assertIn("0/2 pixels", self.cli(*args))
        b.write_bytes(png([black, b"\xff\xff\xfe"]))
        with self.assertRaisesRegex(ValueError, "threshold"):
            self.cli(*args)
        self.assertIn("1/2 pixels", self.cli(*args, "--max-percent", "50"))
        b.write_bytes(png([black, black]))
        with self.assertRaisesRegex(ValueError, "Blank"):
            self.cli(*args)

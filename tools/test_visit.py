import os
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch
import zipfile

import visit


class VisitTests(unittest.TestCase):
    def setUp(self):
        temp = TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        for file in ("docs/playtesting/sessions.md", "docs/templates/prototype-worksheet.md"):
            dest = self.root / file
            dest.parent.mkdir(parents=True)
            dest.write_bytes((visit.ROOT / file).read_bytes())
        self.archive = self.root / "Builds/NEVERWAS-0.1.2-win64.zip"
        self.archive.parent.mkdir()
        self.fixture("NEVERWAS_VISIT")

    def fixture(self, marker, version="0.1.2"):
        with zipfile.ZipFile(self.archive, "w") as player:
            player.writestr("Neverwas.exe", b"dummy")
            player.writestr("Readme.txt", "NEVERWAS / What we owe / " + version)
            player.writestr("Neverwas_Data/Managed/Neverwas.Runtime.dll", marker.encode("utf-16-le"))

    @patch("visit.subprocess.run")
    def test_visits_use_distinct_process_profiles_and_keep_notes(self, run):
        notes = visit.prepare(self.root, "0.1.2", False)
        self.assertIn("Who stands out", (notes / "A1-first.md").read_text(encoding="utf-8"))
        self.assertIn("../../../docs/planning/", (notes / "compare-fresh.md").read_text(encoding="utf-8"))
        before = os.getenv("NEVERWAS_VISIT")
        for slot in ("A1-first", "return-1"):
            visit.launch(self.root, "0.1.2", slot)
        first, second = [call.kwargs["env"]["NEVERWAS_VISIT"] for call in run.call_args_list]
        self.assertNotEqual(first, second)
        self.assertEqual(before, os.getenv("NEVERWAS_VISIT"))
        with self.assertRaises(FileExistsError):
            visit.launch(self.root, "0.1.2", "A1-first")
        (notes / "A1-first").rename(notes / "archived-extract")
        with self.assertRaises(FileExistsError):
            visit.launch(self.root, "0.1.2", "A1-first")
        self.assertEqual(first, (notes / "A1-first.profile").read_text())
        with self.assertRaises(FileExistsError):
            visit.prepare(self.root, "0.1.2", False)
        self.assertEqual(2, run.call_count)

    @patch("visit.subprocess.run")
    def test_qa_uses_fresh_profiles_outside_visit_slots(self, run):
        notes = visit.prepare(self.root, "0.1.2", False)
        before = set(notes.iterdir())
        for _ in range(2):
            visit.launch(self.root, "0.1.2", None)
        self.assertEqual(before, set(notes.iterdir()))
        first, second = run.call_args_list
        self.assertNotEqual(first.kwargs["cwd"], second.kwargs["cwd"])
        for call in (first, second):
            self.assertEqual("1", call.kwargs["env"]["NEVERWAS_TIMING"])
            self.assertTrue(call.kwargs["cwd"].is_relative_to(self.root / "Artifacts"))
            self.assertIn(call.kwargs["env"]["NEVERWAS_VISIT"], call.args[0][-1])
            self.assertIn("-logFile", call.args[0])
        with patch.dict(os.environ, {"NEVERWAS_TIMING": "1"}):
            visit.launch(self.root, "0.1.2", "A1-first")
        self.assertNotIn("NEVERWAS_TIMING", run.call_args.kwargs["env"])

    @patch("visit.subprocess.run")
    def test_refuse_wrong_build_or_cohort(self, run):
        self.fixture("NEVERWAS_VISIT", "0.1.3")
        with self.assertRaisesRegex(ValueError, "Version"):
            visit.prepare(self.root, "0.1.2", True)
        self.fixture("NEVERWAS_VISIT")
        visit.prepare(self.root, "0.1.2", True)
        with self.assertRaises(ValueError):
            visit.launch(self.root, "0.1.2", "return-2")
        self.fixture("old version")
        with self.assertRaisesRegex(ValueError, "changed"):
            visit.launch(self.root, "0.1.2", "B1-first")
        with self.assertRaisesRegex(ValueError, "isolation"):
            visit.prepare(self.root, "0.1.2", False)
        run.assert_not_called()

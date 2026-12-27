"""Exercise the refinement skill's command on disposable landmark measurements."""
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest
import xml.etree.ElementTree as ET


SCRIPT = Path(__file__).resolve().parents[1] / ".agents/skills/refine-model/scripts/compare.py"
# The same model fills 100, 200 and 400 pixels in three differently cropped views.
POINTS = """name,reference_x,reference_y,before_x,before_y,after_x,after_y
origin,100,100,200,240,300,500
top,100,0,200,40,300,100
hook & clasp,120,50,260,140,388,300
grip,90,70,180,180,260,360
"""


class LandmarkTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.source = Path(temp.name) / "front.csv"
        self.output = Path(temp.name) / "front.svg"

    def compare(self, points):
        self.source.write_text(points, encoding="utf-8")
        return subprocess.run([sys.executable, "-I", SCRIPT, self.source, self.output],
                              capture_output=True, text=True, timeout=10)

    def test_closer_hook_does_not_hide_displaced_grip(self):
        result = self.compare(POINTS)
        self.assertEqual(result.returncode, 0, result.stderr)
        measured = {}
        for line in result.stdout.splitlines():
            if line.endswith(("hook & clasp", "grip")):
                old, new, delta, name = line.split(maxsplit=3)
                measured[name] = (float(old), float(new), float(delta))
        self.assertEqual(measured, {"hook & clasp": (10, 2, -8), "grip": (0, 5, 5)})
        overlay = ET.parse(self.output)
        self.assertEqual({node.text for node in overlay.findall(".//{*}title")}, set(measured))

    def test_invalid_measurements_leave_no_overlay(self):
        for points in (POINTS.replace("300,100", "300,500"), POINTS.replace("388", "nan"),
                       POINTS.replace("grip", "hook & clasp")):
            with self.subTest(points=points):
                result = self.compare(points)
                self.assertNotEqual(result.returncode, 0)
                self.assertIn("error:", result.stderr)
                self.assertFalse(self.output.exists())

    def test_existing_overlay_is_preserved(self):
        self.output.write_bytes(b"earlier evidence")
        result = self.compare(POINTS)
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("error:", result.stderr)
        self.assertEqual(self.output.read_bytes(), b"earlier evidence")

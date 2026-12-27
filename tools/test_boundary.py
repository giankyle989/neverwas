"""Exercise the simulation assembly check without opening Unity."""
import json
from pathlib import Path
import tempfile
import unittest

from boundary import check_simulation


class SimulationBoundaryTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.project = Path(temp.name) / "Prototype"
        self.sim = self.project / "Assets/Neverwas/Runtime/Simulation"
        self.definition = self.sim / "Neverwas.Simulation.asmdef"

    def add_rules(self):
        (self.sim / "Rules").mkdir(parents=True)
        (self.sim / "Rules/Clock.cs").touch()
        self.definition.write_text(json.dumps({
            "name": "Neverwas.Simulation",
            "noEngineReferences": True,
            "references": [],
        }), encoding="utf-8-sig")

    def test_no_project_or_no_simulation_code(self):
        self.assertIn("SKIP", check_simulation(self.project))
        self.assertFalse(self.project.exists())
        self.sim.mkdir(parents=True)
        (self.sim / "Clock.cs.meta").touch()
        self.assertIn("SKIP", check_simulation(self.project))

    def test_pure_rules_and_unrelated_world_assembly(self):
        self.add_rules()
        (self.sim.parent / "Neverwas.Runtime.asmdef").touch()
        self.assertIn("PASS", check_simulation(self.project))

    def test_missing_or_malformed_definition(self):
        self.add_rules()
        self.definition.unlink()
        with self.assertRaisesRegex(ValueError, "Neverwas.Simulation.asmdef"):
            check_simulation(self.project)
        for raw in ("{", "[]", "{}"):
            self.definition.write_text(raw, encoding="utf-8")
            with self.subTest(raw=raw), self.assertRaises(ValueError):
                check_simulation(self.project)

    def test_disallowed_dependencies(self):
        self.add_rules()
        valid = json.loads(self.definition.read_text(encoding="utf-8-sig"))
        for field, value in (
            ("name", "Neverwas.UI"),
            ("noEngineReferences", False),
            ("noEngineReferences", 1),
            ("references", ["GUID:deadbeef"]),
            ("precompiledReferences", ["Plugin.dll"]),
            ("optionalUnityReferences", ["TestAssemblies"]),
        ):
            self.definition.write_text(json.dumps({**valid, field: value}), encoding="utf-8")
            with self.subTest(field=field, value=value), self.assertRaisesRegex(ValueError, field):
                check_simulation(self.project)

    def test_nested_assembly_escape(self):
        self.add_rules()
        for name in ("Extra.asmdef", "Rules/Extra.asmdef", "Rules/Extra.asmref"):
            other = self.sim / name
            other.touch()
            with self.subTest(name=name), self.assertRaisesRegex(ValueError, "Extra"):
                check_simulation(self.project)
            other.unlink()

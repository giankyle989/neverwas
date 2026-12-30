"""Read-only context, setup and handoff regression controls."""
from contextlib import redirect_stdout
from io import StringIO
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch

import briefing
import delivery
import nw
import planning


class BriefTests(unittest.TestCase):
    def setUp(self):
        self.root = Path(self.enterContext(TemporaryDirectory())).resolve()
        self.task = self.put("docs/tasks/example.md", """## Current state

**Status** · In progress
**Owner** · Harness
**Next** · Recheck the latest result
**Revision** · 42
**Limits** · Preserve the control

## Specification

**Goal** · Make a change
**Acceptance** · Notice missing data

## Plan

Wave 1 | New
  scope_reviewer | neverwas-evidence | Check scope
  project_writer | neverwas-plan | unrelated job
Wave 2 | Later
  scope_reviewer | neverwas-evidence | Check changes

## Evidence and handoff

**Next** · superseded action
""")
        self.put(".codex/agents/scope_reviewer.toml", "fixture")

    def put(self, name, text):
        path = self.root / name
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(text, encoding="utf-8")
        return path

    def cli(self, *args):
        with patch.object(nw, "ROOT", self.root), patch("sys.argv", ["nw", *args]), redirect_stdout(StringIO()) as output:
            nw.main()
        return output.getvalue()

    def test_one_job_without_history(self):
        brief = self.cli("context", "example", "--role", "scope_reviewer", "--wave", "2")
        for value in ("Check changes", "Preserve the control", "Notice missing data"):
            self.assertIn(value, brief)
        for value in ("unrelated job", "superseded action", "Check scope"):
            self.assertNotIn(value, brief)
        with self.assertRaisesRegex(ValueError, "one matching"):
            self.cli("context", "example", "--role", "scope_reviewer")
        with self.assertRaisesRegex(ValueError, "existing project role"):
            self.cli("context", "example", "--role", "../tools")
        self.assertFalse((self.root / "Local").exists())

    def test_safe_legacy_and_large_records(self):
        self.task.write_text("## Specification\nOld\n## Evidence and handoff\n**Next** · stale", encoding="utf-8")
        result = self.cli("context", "example")
        self.assertIn("Unconfirmed", result)
        self.assertNotIn("stale", result)
        self.task.write_text("## Current state\n**Next** · " + "x " * 3000, encoding="utf-8")
        result = self.cli("context", "example", "--budget", "100")
        self.assertLess(len(result.split()), 145)
        self.assertIn("WARNING", result)
        for key in ("../example", "x/y", "con", "0.1.md", "missing"):
            with self.assertRaises(ValueError):
                self.cli("context", key)
        with self.assertRaises(ValueError):
            self.cli("context", "example", "--budget", "1")
        for duplicate in ("\n## Current state\n", "\n**Next** · conflicting"):
            self.task.write_text("## Current state\n**Next** · first" + duplicate, encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "Conflicting"):
                self.cli("context", "example")

    def test_only_latest_active_heading(self):
        ref = "## Stage in progress\n[task](./tasks/example.md)"
        index = self.put("docs/project-record.md", ref)
        with redirect_stdout(StringIO()) as output:
            briefing.active(self.root)
        self.assertIn("Recheck the latest", output.getvalue())
        index.write_text("## Done\nFinal\n" + ref, encoding="utf-8")
        with redirect_stdout(StringIO()) as output:
            briefing.active(self.root)
        self.assertEqual(output.getvalue(), "")
        index.write_text("## No active task\n[old](./tasks/example.md)", encoding="utf-8")
        with redirect_stdout(StringIO()) as output:
            briefing.active(self.root)
        self.assertEqual(output.getvalue(), "")

    def test_duplicate_authoritative_sections_rejected(self):
        original = self.task.read_text(encoding="utf-8")
        for name in ("Plan", "Specification"):
            self.task.write_text(original + f"\n## {name}\nNewer information", encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "Conflicting"):
                self.cli("context", "example", "--role", "scope_reviewer", "--wave", "1")

    def test_trivial_record_and_resume(self):
        template = "docs/templates/task-trivial.md"
        self.put(template, (nw.ROOT / template).read_text(encoding="utf-8"))
        key = "wording"
        proposal = planning.draft("Fix spelling", area="docs", scope="trivial")
        planning.save_record(self.root, key, "Fix spelling", proposal, trivial=True)
        task = self.root / "docs/tasks/wording.md"
        before = task.read_bytes()
        self.assertLess(len(before.split()), 200)
        planning.save_record(self.root, key, "Other", proposal)
        self.assertEqual(task.read_bytes(), before)
        self.assertIn("Fix spelling", self.cli("context", key))

    def test_doctor_required_tool(self):
        with patch("worktrees.primary", return_value=self.root), patch("worktrees._git", return_value="git"), \
                patch("shutil.which", return_value=None):
            self.assertIn("not found", self.cli("doctor"))
            with self.assertRaisesRegex(ValueError, "uvx"):
                self.cli("doctor", "--require", "uvx")

    def test_heading_cache_reused_and_invalidated(self):
        target = self.put("docs/a.md", "# Title")
        doc = self.put("docs/b.md", "[a](a.md#title) [b](../docs/a.md#title)")
        cache = {}
        nw.local_links(doc, cache)
        self.assertEqual(len(cache), 1)
        target.write_text("# Different", encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "Missing heading"):
            nw.local_links(doc, {})

    def test_reformatted_duplicates_platform_and_revision(self):
        self.put("docs/planning/phase-2.md", (nw.ROOT / "docs/planning/phase-2.md").read_text(encoding="utf-8"))
        self.put("Builds/Titanic-dev-m1x/Neverwas.exe", "fixture")
        xml = ('<test-run result="Passed" total="1" passed="1" {}>'
               '<test-case fullname="Titanic.{}" result="Passed"/></test-run>')
        self.put("Artifacts/m1x-EditMode.xml", xml.format("", "Fixture"))
        for attrs, name, error in (("", "Fixture", "separate"), ('test-platform="EditMode"', "Other", "platform"),
                                   ('revision="m2a"', "Other", "revision"), ('test-platform="PlayMode"', "Other", None)):
            self.put("Artifacts/m1x-PlayMode.xml", xml.format(attrs, name) + "\n")
            self.put("docs/tasks/titanic-m1.md", "## Evidence and handoff\nm1x-EditMode.xml m1x-PlayMode.xml\n"
                     "**Next** · Start\n**Limits** · Test")
            def run():
                return delivery.handoff(self.root, 1, "m1x", reviewed=True, released=True, no_successor=True)
            if error:
                with self.assertRaisesRegex(ValueError, error):
                    run()
            else:
                self.assertIn("1 Play Mode", run())

    def test_repeated_casenames_keep_the_run_count(self):
        report = self.put("repeated.xml", '<test-run result="Passed" total="2" passed="2">'
                          + '<test-case fullname="Titanic.Repeated" result="Passed"/>' * 2 + '</test-run>')
        self.assertEqual(delivery._run(report, "PlayMode", "m1x")[0], 2)

    def test_incomplete_role_and_generated_isolated_assignment(self):
        original = self.task.read_text(encoding="utf-8").partition("## Plan")[0] + "## Plan\n"
        for row in ("scope_reviewer |", "scope_reviewer | task", "scope_reviewer |  | task"):
            self.task.write_text(original + row, encoding="utf-8")
            with self.assertRaisesRegex(ValueError, "Incomplete assignment"):
                self.cli("context", "example", "--role", "scope_reviewer")
        self.put(".codex/agents/verification_engineer.toml", "fixture")
        plan = planning.draft("Repair", area="harness", risk="low")
        self.task.write_text(original + plan, encoding="utf-8")
        brief = self.cli("context", "example", "--role", "verification_engineer")
        self.assertIn("neverwas-evidence | Challenge", brief)
        self.assertNotIn("harness_engineer", brief)

    def test_invalid_xml_returns_a_named_failure(self):
        report = self.put("partial.xml", "<test-run")
        with self.assertRaisesRegex(ValueError, "Invalid XML in partial.xml"):
            nw.check_results(report)

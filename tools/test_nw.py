"""Test the harness without opening a Unity project or changing project assets."""
import contextlib
import io
from pathlib import Path
import re
import tempfile
import unittest
from unittest.mock import patch

import modeling
import nw


def quality_record(delivery, passed, overrides=None, *, additional="none"):
    template = (nw.ROOT / "docs/templates/model-checklist.md").read_text(encoding="utf-8")
    template = template.replace("Delivery: [fill]", f"Delivery: {delivery}")
    template = template.replace("Additional stages: none", f"Additional stages: {additional}")
    overrides = overrides or {}

    def result(match):
        key = match[1]
        default = ("Pass", f"r2 capture {key}") if key in passed else ("N/A", "Outside assigned scope")
        status, evidence = overrides.get(key, default)
        return f"| {key} | {match[2]} | {status} | {evidence} |"

    return re.sub(r"^\| (C?\d\d) \| ([^|]+) \| Unverified \| \[fill\] \|$", result,
                  template, flags=re.M).replace("[fill]", "District sign, r2.")


BLOCKOUT = set("01 02 03 04 14 C01 C02 C10".split())
SOURCE = BLOCKOUT | set("05 06 08 11 13 C03 C04 C06 C08".split())


def reviewed_scenario(draft):
    review = "| Pass | playability_reviewer | Worksheet r2, route traces. |"
    return draft.replace("| Unverified | [fill] | [fill] |", review).replace("[fill]", "Verified in fixture.")


class ModelQualityTests(unittest.TestCase):
    def test_stage_and_checkpoint_order_in_drafts(self):
        template = (nw.ROOT / "docs/templates/model-checklist.md").read_text(encoding="utf-8")
        modeling.check_quality(template)
        for key in ("07", "C09"):
            rows = template.splitlines()
            i = next(i for i, line in enumerate(rows) if line.startswith(f"| {key} |"))
            pair = "\n".join(rows[i:i + 2])
            for replacement in (rows[i + 1], rows[i] + "\n" + pair, "\n".join(reversed(rows[i:i + 2]))):
                with self.subTest(key=key, replacement=replacement), self.assertRaises(ValueError):
                    modeling.check_quality(template.replace(pair, replacement))

    def test_delivery_scope_controls_minimum_passes(self):
        for delivery, passed, required in (
            ("blockout", BLOCKOUT, "C02"),
            ("source", SOURCE, "08"),
            ("unity", SOURCE | {"15"}, "15"),
        ):
            with self.subTest(delivery=delivery):
                modeling.check_quality(quality_record(delivery, passed), complete=True)
                with self.assertRaises(ValueError):
                    modeling.check_quality(quality_record(delivery, passed - {required}), complete=True)

    def test_refinement_requires_declared_and_verified_work_besides_review(self):
        passed = {"05", "14", "C03", "C10"}
        modeling.check_quality(quality_record("refinement", passed, additional="05"), complete=True)
        for declared, omitted in (("none", set()), ("14", set()), ("05", {"14"}), ("05", {"05", "C03"})):
            with self.subTest(declared=declared, omitted=omitted), self.assertRaises(ValueError):
                record = quality_record("refinement", passed - omitted, additional=declared)
                modeling.check_quality(record, complete=True)

    def test_imported_blockout_requires_declared_unity_stage_even_with_final_review(self):
        record = quality_record("blockout", BLOCKOUT | {"15"}, additional="15")
        modeling.check_quality(record, complete=True)
        with self.assertRaises(ValueError):
            modeling.check_quality(quality_record("blockout", BLOCKOUT, additional="15"), complete=True)

    def test_unfinished_or_unsubstantiated_quality_results_block_delivery(self):
        for key, status, evidence in (("04", "Pass", ""), ("C02", "Pass", "  "),
                                      ("C10", "Unverified", "Missing reviewer"),
                                      ("12", "Rework", "Lost grip"), ("12", "N/A", ""),
                                      ("12", "Skipped", "Static object")):
            with self.subTest(key=key, status=status), self.assertRaises(ValueError):
                record = quality_record("source", SOURCE, {key: (status, evidence)})
                modeling.check_quality(record, complete=True)

    def test_conditional_checks_are_decided_per_asset(self):
        wall = quality_record("source", SOURCE | {"09", "C07"}, additional="09")
        character = SOURCE | {"09", "10", "C07", "12", "C09"}
        rigged = quality_record("source", character, additional="09 10 12")
        modeling.check_quality(wall + "\n" + rigged, complete=True)
        for skipped in ({"10"}, {"12"}, {"C09"}, {"12", "C09"}):
            with self.subTest(skipped=skipped), self.assertRaises(ValueError):
                partial = quality_record("source", character - skipped, additional="09 10 12")
                modeling.check_quality(wall + "\n" + partial, complete=True)


class HarnessTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.project = self.root / nw.PROJECT
        self.plan = "\n".join(
            f"### M{i} · Milestone\n- [ ] **{i}.1** Action {i}\n**Exit** Proof {i}"
            for i in range(9)
        )

    def test_next_task_and_its_own_exit(self):
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            nw.report(self.plan.replace("[ ]", "[x]", 1))
        self.assertIn("Action 1", output.getvalue())
        self.assertIn("Proof 1", output.getvalue())
        self.assertNotIn("Proof 0", output.getvalue())

    def test_bad_backlog(self):
        for text in (self.plan.replace("**Exit** Proof 1", ""),
                     self.plan.replace("**3.1**", "**2.1**"),
                     self.plan + "\n- [ ] **8.1** Duplicate"):
            with self.subTest(text=text), self.assertRaises(ValueError):
                nw.backlog(text)

    def test_numbered_plans_cover_real_backlog(self):
        source = (nw.ROOT / nw.PLAN).read_text(encoding="utf-8")
        tasks, exits = nw.backlog(source)
        for key, (_, objective) in tasks.items():
            with self.subTest(key=key):
                draft = nw.planning.draft(objective, key=key, exit_check=exits[key.split(".")[0]])
                self.assertIn(objective, draft)
                self.assertIn("3 parallel specialists", draft)
                self.assertIn("neverwas-plan", draft)

    def test_small_task_keeps_independent_review(self):
        draft = nw.planning.draft("Correct one heading", area="docs", small=True)
        self.assertIn("2 parallel specialists", draft)
        self.assertIn("project_writer", draft)
        self.assertIn("verification_engineer", draft)
        self.assertNotIn("Unity Editor", draft)

    def test_cutscene_plan_keeps_independent_review_at_both_sizes(self):
        records = self.prepare_planner()
        args = ("plan", "--brief", "Block the reunion", "--area", "cutscene")
        small = self.run_cli(*args, "--small")
        self.assertFalse(records.exists())
        self.run_cli(*args, "--save", "reunion")
        full = (records / "reunion.md").read_text(encoding="utf-8")
        owners = ["cutscene_director", "cutscene_reviewer", "cinematic_artist"]
        for draft, count in ((small, 2), (full, 3)):
            self.assertEqual(re.findall(r"^  (\w+) \|", draft, re.M), owners[:count])
            self.assertIn("$neverwas-cutscene ", draft)
            self.assertNotIn("Unity Editor", draft)
            self.assertNotIn("Blender MCP", draft)

    def test_cutscene_skill_and_specialists_are_required(self):
        agents = {p.stem for p in (nw.ROOT / ".codex/agents").glob("*.toml")}
        skills = {p.parent.name for p in (nw.ROOT / ".agents/skills").glob("*/SKILL.md")}
        check = nw.planning.check_profiles
        tasks = nw.planning.PROBES
        check(tasks, agents, skills)
        for name in ("cutscene_director", "cutscene_reviewer", "cinematic_artist"):
            with self.subTest(missing=name), self.assertRaisesRegex(ValueError, "cutscene"):
                check(tasks, agents - {name}, skills)
        with self.assertRaisesRegex(ValueError, "neverwas-cutscene"):
            check(tasks, agents, skills - {"neverwas-cutscene"})

    def run_cli(self, *args):
        output = io.StringIO()
        # Non-Git fixtures test record contents. test_worktrees exercises the real save guard.
        with patch.object(nw, "ROOT", self.root), patch("sys.argv", ["nw.py", *args]), \
                patch.object(nw, "check_plan_tree", return_value=None), contextlib.redirect_stdout(output):
            nw.main()
        return output.getvalue()

    def prepare_planner(self):
        # Start without working copies, even if the real project has a saved 0.1 record.
        plan = self.root / nw.PLAN
        plan.parent.mkdir(parents=True)
        plan.write_text(self.plan.replace("[ ]", "[x]", 1), encoding="utf-8")
        templates = Path("docs/templates")
        (self.root / templates).mkdir(parents=True)
        for name in ("task-record.md", "model-checklist.md"):
            (self.root / templates / name).write_bytes((nw.ROOT / templates / name).read_bytes())
        return self.root / "docs/tasks"

    def test_numbered_preview_and_save(self):
        records = self.prepare_planner()
        self.assertIn("Action 1", self.run_cli("plan", "1.1"))
        with self.assertRaisesRegex(ValueError, "archived task ID"):
            self.run_cli("plan", "--save")
        self.assertFalse(records.exists())
        for args, key, index in ((("1.1",), "1.1", 1), (("0.1",), "0.1", 0)):
            with self.subTest(key=key):
                output = self.run_cli("plan", *args, "--save")
                self.assertIn(f"Saved docs/tasks/{key}.md", output)
                record = (records / f"{key}.md").read_text(encoding="utf-8")
                self.assertIn(key, record)
                self.assertIn(f"Action {index}", record)
                self.assertIn(f"Proof {index}", record)
                self.assertNotRegex(record, r"\{\{(key|objective|draft)\}\}")
        self.assert_resume_preserves_edits(records / "1.1.md", "plan", "1.1", "--save")

    def test_small_brief_preview_save_and_resume(self):
        records = self.prepare_planner()
        args = ("plan", "--brief", "Fix one link", "--area", "docs", "--small")
        self.assertIn("2 parallel specialists", self.run_cli(*args))
        self.assertFalse(records.exists())
        self.assertIn("Saved docs/tasks/fix-link.md", self.run_cli(*args, "--save", "fix-link"))
        path = records / "fix-link.md"
        record = path.read_text(encoding="utf-8")
        for field in ("fix-link", "Fix one link", "2 parallel specialists", "verification_engineer"):
            self.assertIn(field, record)
        self.assertNotRegex(record, r"\{\{(key|objective|draft)\}\}")
        self.assert_resume_preserves_edits(path, *args, "--save", "fix-link")

    def assert_resume_preserves_edits(self, path, *args):
        edited = path.read_bytes() + b"\nManual evidence.\n"
        path.write_bytes(edited)
        modified = path.stat().st_mtime_ns
        self.assertIn(f"Resume docs/tasks/{path.name}", self.run_cli(*args))
        self.assertEqual(path.read_bytes(), edited)
        self.assertEqual(path.stat().st_mtime_ns, modified)

    def test_invalid_save_targets_do_not_write_records(self):
        records = self.prepare_planner()
        brief = ("--brief", "Fix one link", "--area", "docs", "--save")
        invalid = [brief, ("0.1", "--save", "override"), ("99.9", "--save")]
        for slug in ("../escape", r"..\escape", "a/b", "0.1", "Fix", "two words", "a_b",
                     "a--b", "a-", "con", "prn", "nul", "aux", "com1", "lpt9"):
            invalid.append((*brief, slug))
        for args in invalid:
            with self.subTest(args=args), self.assertRaises(ValueError):
                self.run_cli("plan", *args)
        self.assertFalse(records.exists())
        self.assertFalse((self.root / "docs/escape.md").exists())

    def test_check_requires_nonempty_task_sections(self):
        self.prepare_check()
        path = self.root / "docs/tasks/fix-link.md"
        path.parent.mkdir(parents=True, exist_ok=True)
        headings = ("Specification", "Plan", "Evidence and handoff")
        for heading in headings:
            for bad in ("", f"## {heading}\n  \n"):
                with self.subTest(heading=heading, bad=bad):
                    path.write_text("\n".join(
                        bad if title == heading else f"## {title}\nContent."
                        for title in headings
                    ), encoding="utf-8")
                    with self.assertRaisesRegex(ValueError, "fix-link"):
                        self.run_cli("check")
        path.unlink()
        nested = path.parent / "notes" / "scratch.md"
        nested.parent.mkdir(exist_ok=True)
        nested.write_text("Working notes.", encoding="utf-8")
        self.run_cli("check")

    def test_completed_item_requires_its_own_finished_record(self):
        self.prepare_check()
        path = self.root / "docs/tasks/0.2.md"
        plan = self.root / nw.PLAN
        text = plan.read_text(encoding="utf-8").replace("- [ ] **0.2**", "- [x] **0.2**")
        plan.write_text(text, encoding="utf-8")
        with self.assertRaisesRegex(ValueError, r"0\.2"):
            self.run_cli("check")
        self.run_cli("plan", "0.2", "--save")
        draft = path.read_text(encoding="utf-8")
        self.assertIn("[fill]", draft)
        with self.assertRaisesRegex(ValueError, r"0\.2"):
            self.run_cli("check")
        reviewed = reviewed_scenario(draft)
        for invalid in (reviewed.partition("### Scenario review")[0],
                        reviewed.replace("| Pass |", "| Rework |"),
                        reviewed.replace("G04", "G01").replace("S09 S10 S11", "S01 S02")):
            path.write_text(invalid, encoding="utf-8")
            with self.assertRaisesRegex(ValueError, r"0\.2"):
                self.run_cli("check")
        path.write_text(reviewed, encoding="utf-8")
        self.run_cli("check")

    def test_scenario_checkpoints_follow_numbered_tasks(self):
        records = self.prepare_planner()
        (self.root / nw.PLAN).write_bytes((nw.ROOT / nw.PLAN).read_bytes())
        expected = {
            "0.1": {"G01": "S01 S02", "G02": "S03 S04 S05"},
            "0.2": {"G04": "S09 S10 S11"},
            "0.3": {"G03": "S06 S07 S08"},
            "0.4": {"G05": "S12 S13 S14 S15", "G06": "S16 S17 S18"},
            "7.3": {"G07": "S19 S20"},
            "8.4": {"G08": "S21 S22"},
        }
        for task, groups in expected.items():
            with self.subTest(task=task):
                preview = self.run_cli("plan", task)
                self.assertIn("docs/design/scenario-creation.md", preview)
                path = records / f"{task}.md"
                self.assertFalse(path.exists())
                self.run_cli("plan", task, "--save")
                evidence = path.read_text(encoding="utf-8").partition("## Evidence and handoff")[2]
                self.assertEqual(evidence.count("### Scenario review"), 1)
                self.assertEqual(re.findall(r"^\| (G\d+) \|", evidence, re.M), list(groups))
                for gate, stages in groups.items():
                    for name in (gate, *stages.split()):
                        self.assertIn(name, preview)
                    self.assertIn(f"| {gate} | {stages} | Unverified | [fill] | [fill] |", evidence)
        london = (records / "0.4.md").read_text(encoding="utf-8")
        self.assertIn("B then A", london)
        self.assertIn("four outcomes", london)
        self.run_cli("plan", "2.1", "--save")
        self.assertNotIn("### Scenario review", (records / "2.1.md").read_text(encoding="utf-8"))

    def test_scenario_brief_scope_and_resume(self):
        records = self.prepare_planner()
        for area, options, expected in (
            ("scenario", (), ["G01", "G02", "G03", "G04", "G05", "G06"]),
            ("layout", (), ["G04"]),
            ("rehearsal", (), ["G06"]),
            ("scenario", ("--scenario", "G04", "--scenario", "G03"), ["G03", "G04"]),
            ("scenario", ("--scenario", "G08", "--scenario", "G07"), ["G07", "G08"]),
        ):
            with self.subTest(area=area, options=options):
                slug = f"revised-{expected[0].lower()}" if options else area
                args = ("plan", "--brief", "Review chapter", "--area", area, "--small", *options, "--save", slug)
                self.run_cli(*args)
                path = records / f"{slug}.md"
                record = path.read_text(encoding="utf-8")
                self.assertEqual(re.findall(r"^\| (G\d+) \|", record, re.M), expected)
                self.assert_resume_preserves_edits(path, *args)

    def test_prevention_and_mitigation_follow_scenario_scope(self):
        records = self.prepare_planner()
        brief = ("plan", "--brief", "Review a chapter", "--area")
        for slug, options in (("chapter", ()), ("rehearsal", ("--scenario", "G06"))):
            with self.subTest(slug=slug):
                args = (*brief, "scenario", *options)
                preview = self.run_cli(*args)
                self.run_cli(*args, "--save", slug)
                saved = (records / f"{slug}.md").read_text(encoding="utf-8")
                self.assertIn(preview.strip(), saved)
                self.assertRegex(preview, r"(?im)^Design \| .*prevention.*mitigation")
                self.assertRegex(preview, r"(?i)scenario-outcomes \| S16 .*unaided.*partial.*fullest")
                self.assertRegex(preview, r"(?i)scenario-rehearsal \| S17 .*fallback")
                self.assertRegex(preview, r"(?i)scenario-rehearsal \| S18 .*timely action.*delayed reply.*late action")
                self.assertNotRegex(preview, r"(?i)B then A|four visible aftermaths")
        self.assertNotRegex(self.run_cli(*brief, "docs"), r"(?i)prevention|mitigation")

    def test_numbered_review_cannot_drop_a_checkpoint_from_both_declaration_and_table(self):
        self.prepare_check()
        path = self.root / "docs/tasks/0.4.md"
        self.run_cli("plan", "0.4", "--save")
        complete = reviewed_scenario(path.read_text(encoding="utf-8"))
        path.write_text(complete, encoding="utf-8")
        self.run_cli("check", "--scenario", "0.4")
        row = next(line for line in complete.splitlines() if line.startswith("| G06 |"))
        for damaged in (complete.replace(row, row.replace("Pass", "Unverified")),
                        complete.replace("Checkpoints: G05 G06", "Checkpoints: G05").replace(row, "")):
            path.write_text(damaged, encoding="utf-8")
            with self.assertRaisesRegex(ValueError, r"0\.4"):
                self.run_cli("check", "--scenario", "0.4")

    def test_pipeline_waves_bound_capacity_and_count_distinct_skills(self):
        self.prepare_planner()
        for options in (("--area", "scenario"),
                        ("--area", "blender", "--model", "create", "--delivery", "unity"),
                        ("--area", "blender", "--model", "refine", "--stage", "05", "--stage", "08")):
            for flags, capacity in (((), 3), (("--small",), 2)):
                with self.subTest(scope=options, capacity=capacity):
                    preview = self.run_cli("plan", "--brief", "Test", *options, *flags)
                    waves = re.split(r"^Wave \d+ \|", preview, flags=re.M)[1:]
                    self.assertTrue(waves)
                    skills = re.findall(r"\$([a-z0-9-]+) ", preview)
                    self.assertIn(f"Skills ({len(set(skills))})", preview)
                    self.assertEqual(len(skills), len(set(skills)))
                    for index, wave in enumerate(waves):
                        section, handoff, _ = wave.partition("Handoff |")
                        self.assertTrue(handoff)
                        jobs = re.findall(r"^  (\w+) \| ([^|]+) \| (.+)$", section, re.M)
                        self.assertGreaterEqual(len(jobs), 1 if flags else 2)
                        if index == 0:
                            self.assertEqual(len(jobs), capacity)
                        self.assertLessEqual(len(jobs), capacity)
                        self.assertEqual(len({role for role, _, _ in jobs}), len(jobs))
                        for _, assigned, _ in jobs:
                            self.assertTrue(set(assigned.split(", ")).issubset(skills))

    def test_scenario_skills_cover_all_design_work_before_build_and_playtests(self):
        self.prepare_planner()
        brief = ("plan", "--brief", "Design a chapter", "--area", "scenario")
        paper = self.run_cli(*brief)
        self.assertRegex(paper, r"(?i)scenario-pitch \| S01 .*prevention.*mitigation")
        self.assertRegex(paper, r"(?i)scenario-intervention \| S12 .*direct action.*persuasion")
        for skill in ("pitch", "emotion", "research", "authenticity", "structure", "character",
                      "relationships", "timeline", "layout", "intervention", "clues", "deduction",
                      "dialogue", "outcomes", "rehearsal", "feasibility"):
            self.assertIn(f"$scenario-{skill} ", paper)
        self.assertNotIn("Unity Editor", paper)
        self.assertNotIn("Windows player", paper)
        self.assertLess(paper.index("level_designer | scenario-clues"),
                        paper.index("narrative_designer | scenario-deduction"))
        self.assertLess(paper.index("narrative_designer | scenario-deduction"),
                        paper.index("verification_engineer | scenario-rehearsal"))
        build = self.run_cli(*brief, "--scenario", "G07")
        self.assertIn("unity_integrator |", build)
        self.assertIn("$neverwas-unity ", build)
        study = self.run_cli(*brief, "--scenario", "G08")
        self.assertIn("$neverwas-playtest ", study)
        self.assertNotIn("Unity Editor", study)
        self.assertNotIn("$scenario-research ", study)

    def test_scenario_revisions_assign_specialists_for_each_checkpoint(self):
        self.prepare_planner()
        brief = ("plan", "--brief", "Move the meeting and rehearse recovery", "--area", "scenario")
        for gate, role in (("G04", "level_designer"), ("G06", "verification_engineer")):
            with self.subTest(gate=gate):
                draft = self.run_cli(*brief, "--scenario", gate)
                self.assertIn(f"  {role} |", draft)
                self.assertIn("  playability_reviewer |", draft)
                self.assertNotIn("web research", draft)
        small = self.run_cli(*brief, "--scenario", "G06", "--scenario", "G04", "--small")
        self.assertIn("2 parallel specialists", small)
        self.assertNotIn("web research", small)
        self.assertNotIn("scenario-research", small)
        self.assertNotIn("scenario-pitch", small)
        self.assertIn("level_designer | scenario-layout", small)
        self.assertIn("verification_engineer | scenario-rehearsal", small)
        self.assertIn("playability_reviewer |", small)
        self.assertLess(small.index("level_designer |"), small.index("verification_engineer |"))

    def test_invalid_scenario_requests_create_no_record(self):
        records = self.prepare_planner()
        brief = ("--brief", "Revise duty", "--area")
        invalid = (
            ("0.1", "--scenario", "G02", "--save"),
            (*brief, "docs", "--scenario", "G01", "--save", "notes"),
            (*brief, "layout", "--scenario", "G03", "--save", "wrong-area"),
            (*brief, "scenario", "--scenario", "G09", "--save", "unknown"),
            (*brief, "scenario", "--scenario", "G01", "--scenario", "G01", "--save", "duplicate"),
        )
        for args in invalid:
            with self.subTest(args=args), self.assertRaisesRegex(ValueError, "scenario"):
                self.run_cli("plan", *args)
        self.assertFalse(records.exists())

    def test_strict_scenario_check_requires_review_of_each_selected_group(self):
        self.prepare_check()
        self.run_cli("plan", "--brief", "Explain `### Scenario review`", "--area", "docs", "--save", "explain-review")
        self.run_cli("plan", "--brief", "Revise duty", "--area", "scenario",
                     "--scenario", "G03", "--scenario", "G04", "--save", "review-duty")
        path = self.root / "docs/tasks/review-duty.md"
        draft = path.read_text(encoding="utf-8")
        self.run_cli("check")
        for slug in ("unknown-task", "explain-review", "review-duty"):
            with self.subTest(slug=slug), self.assertRaisesRegex(ValueError, slug):
                self.run_cli("check", "--scenario", slug)
        reviewed = reviewed_scenario(draft)
        path.write_text(reviewed, encoding="utf-8")
        self.run_cli("check", "--scenario", "review-duty")
        row = next(line for line in reviewed.splitlines() if line.startswith("| G04 |"))
        for change in ("Unverified", "Rework"):
            path.write_text(reviewed.replace(row, row.replace("Pass", change)), encoding="utf-8")
            self.run_cli("check")
            with self.assertRaisesRegex(ValueError, "review-duty"):
                self.run_cli("check", "--scenario", "review-duty")
        for bad in ("", row + "\n" + row, row.replace("S09 S10 S11", "S06 S07 S08"),
                    row.replace("playability_reviewer", " "), row.replace("Worksheet r2, route traces.", ""),
                    row.replace("Pass", "N/A")):
            with self.subTest(row=bad):
                path.write_text(reviewed.replace(row, bad), encoding="utf-8")
                with self.assertRaisesRegex(ValueError, "review-duty"):
                    self.run_cli("check", "--scenario", "review-duty")
        path.write_text(reviewed.partition("### Scenario review")[0], encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "review-duty"):
            self.run_cli("check", "--scenario", "review-duty")

    def test_scenario_procedure_rejects_missing_stages_and_crossed_groups(self):
        self.prepare_check()
        path = self.root / "docs/design/scenario-creation.md"
        original = path.read_text(encoding="utf-8")
        self.run_cli("check")
        for before, after in (("### S21.", "### S22."), ("| G02 | S03 S04 S05 |", "| G02 | S07 S08 |")):
            with self.subTest(before=before):
                self.assertIn(before, original)
                path.write_text(original.replace(before, after, 1), encoding="utf-8")
                with self.assertRaises(ValueError):
                    self.run_cli("check")

    def test_scenario_worksheet_cannot_assign_player_observations_to_build_review(self):
        self.prepare_check()
        sheet = self.root / nw.SHEET
        original = sheet.read_text(encoding="utf-8")
        sheet.write_text(original.replace("G08 · S21", "G07 · S21"), encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "worksheet"):
            self.run_cli("check")
        sheet.write_text(original, encoding="utf-8")
        self.run_cli("check")

    def test_dictionary_is_scoped_to_relevant_plans(self):
        for small, owner in ((False, "level_designer"), (True, "unity_integrator")):
            draft = nw.planning.draft("Landmarks", key="3.2", small=small)
            self.assertIn("Tools (5)", draft)
            self.assertIn(f"Hypercho MCP ({owner}", draft)
            self.assertIn("leading-lines", draft)
        for key in ("1.1", "2.1", "6.2"):
            self.assertNotIn("Hypercho", nw.planning.draft("Unrelated", key=key))

    def test_blender_plan_keeps_one_operator_and_independent_review(self):
        records = self.prepare_planner()
        args = ("plan", "--brief", "Model a landmark", "--area", "blender", "--small")
        preview = self.run_cli(*args)
        self.assertIn("1 lead + 2 parallel specialists", preview)
        self.assertIn("asset_reviewer |", preview)
        self.assertNotIn("unity_integrator", preview)
        self.assertIn("Skills (4)", preview)
        for skill in ("plan", "blender", "asset-review", "evidence"):
            self.assertIn(f"$neverwas-{skill} ", preview)
        self.assertIn("Tools (3)", preview)
        self.assertEqual(preview.count("Blender MCP"), 1)
        self.assertIn("Blender MCP (blender_specialist", preview)
        self.assertNotIn("Hypercho", preview)
        self.run_cli(*args, "--save", "landmark")
        self.assertIn(preview.strip(), (records / "landmark.md").read_text(encoding="utf-8"))

    def test_blender_override_preserves_numbered_task_and_assigns_dictionary(self):
        records = self.prepare_planner()
        (self.root / nw.PLAN).write_bytes((nw.ROOT / nw.PLAN).read_bytes())
        self.run_cli("plan", "1.3", "--area", "blender", "--save")
        record = (records / "1.3.md").read_text(encoding="utf-8")
        self.assertIn("1 lead + 3 parallel specialists", record)
        for owner in ("blender_specialist", "asset_reviewer", "unity_integrator"):
            self.assertIn(f"{owner} |", record)
        self.assertIn(nw.planning.PROBES["1.3"][1], record)
        self.assertIn("Milestone exit |", record)
        for draft in (record, self.run_cli("plan", "1.3", "--area", "blender", "--small")):
            self.assertIn("Tools (4)", draft)
            self.assertIn("Hypercho MCP (asset_reviewer looks up leading-lines", draft)
            self.assertNotIn("level_designer", draft)

    def test_plain_blender_inspection_preserves_layout_and_exclusive_operator(self):
        records = self.prepare_planner()
        (self.root / nw.PLAN).write_bytes((nw.ROOT / nw.PLAN).read_bytes())
        self.run_cli("plan", "0.2", "--area", "blender", "--save")
        record = (records / "0.2.md").read_text(encoding="utf-8")
        self.assertIn("| G04 | S09 S10 S11 |", record)
        self.assertIn("level_designer | scenario-layout", record)
        self.assertIn("Blender MCP (blender_specialist", record)
        self.assertNotIn("### Model quality", record)
        self.assertNotIn("Unity Editor", record)
        jobs = re.findall(r"^  (\w+) \| ([^|\n]+) \| .+$", record, re.M)
        for skill, expected in (("neverwas-blender", "blender_specialist"),
                                ("neverwas-asset-review", "asset_reviewer")):
            self.assertEqual({role for role, skills in jobs if skill in skills.split(", ")}, {expected})

    def test_small_override_never_assigns_a_specialist_twice_in_one_wave(self):
        self.prepare_planner()
        (self.root / nw.PLAN).write_bytes((nw.ROOT / nw.PLAN).read_bytes())
        for area in ("docs", "harness", "qa", "blender", "cutscene"):
            with self.subTest(area=area):
                draft = self.run_cli("plan", "0.2", "--area", area, "--small")
                waves = re.split(r"^Wave \d+ \|", draft, flags=re.M)[1:]
                self.assertTrue(waves)
                for wave in waves:
                    owners = re.findall(r"^  (\w+) \|", wave.partition("Handoff |")[0], re.M)
                    self.assertIn(len(owners), (1, 2))
                    self.assertEqual(len(set(owners)), len(owners))

    def test_model_plans_select_one_workflow_for_the_existing_operator(self):
        records = self.prepare_planner()
        for mode, skill, other, key in (("create", "3d-model", "refine-model", "1.1"),
                                        ("refine", "refine-model", "3d-model", "2.1")):
            with self.subTest(mode=mode):
                options = ("--area", "blender", "--model", mode)
                brief = self.run_cli("plan", "--brief", "District sign", "--small", *options)
                self.run_cli("plan", key, *options, "--save")
                numbered = (records / f"{key}.md").read_text(encoding="utf-8")
                self.assertIn(nw.planning.PROBES[key][1], numbered)
                for result in (brief, numbered):
                    self.assertIn("$model-scene ", result)
                    self.assertIn("$model-review-visual ", result)
                    for name in ("neverwas-plan", "neverwas-blender", skill,
                                 "neverwas-asset-review", "neverwas-evidence"):
                        self.assertEqual(result.count(f"${name} "), 1)
                    self.assertNotIn(f"${other}", result)
                    self.assertIn("Blender MCP (blender_specialist", result)
                    self.assertIn("asset_reviewer |", result)

    def test_model_without_blender_does_not_save(self):
        records = self.prepare_planner()
        for args in (("1.1", "--model", "create", "--save"),
                     ("--brief", "Edit text", "--area", "docs", "--model", "refine", "--save", "edit")):
            with self.subTest(args=args), self.assertRaisesRegex(ValueError, "blender"):
                self.run_cli("plan", *args)
        self.assertFalse(records.exists())

    def test_model_workflows_expose_stages_checkpoints_and_specialist_options(self):
        records = self.prepare_planner()
        stages = {f"{i:02}" for i in range(1, 16)}
        checkpoints = {f"C{i:02}" for i in range(1, 11)}
        roles = {"art_director", "reference_researcher", "material_artist", "technical_artist"}
        for mode in ("create", "refine"):
            with self.subTest(mode=mode):
                extra = ("--stage", "01", "--stage", "02", "--stage", "11") if mode == "refine" else ()
                args = ("plan", "--brief", "District sign", "--area", "blender", "--model", mode, *extra)
                preview = self.run_cli(*args)
                self.run_cli(*args, "--save", mode)
                saved = (records / f"{mode}.md").read_text(encoding="utf-8")
                for text in (preview, saved):
                    missing = (stages | checkpoints | roles) - set(re.findall(r"\w+", text))
                    self.assertFalse(missing)
                    self.assertIn("Visible misses require Rework", text)
                    self.assertIn("versioned source and resume point", text)
                    self.assertIn("1 lead + 3 parallel specialists", text)
        generic = self.run_cli("plan", "--brief", "Inspect scene", "--area", "blender")
        self.assertFalse((checkpoints | roles).intersection(re.findall(r"\w+", generic)))

    def test_model_roles_are_required_by_harness(self):
        self.prepare_check()
        self.run_cli("check")
        for name in ("art_director", "reference_researcher", "material_artist", "technical_artist"):
            with self.subTest(name=name):
                path = self.root / ".codex/agents" / f"{name}.toml"
                content = path.read_bytes()
                path.unlink()
                with self.assertRaises(ValueError):
                    self.run_cli("check")
                path.write_bytes(content)

    def test_check_requires_scenario_agents_and_focused_pipeline_skills(self):
        self.prepare_check()
        self.run_cli("check")
        for name in ("historical_researcher", "systems_designer", "narrative_designer",
                     "dialogue_writer", "production_planner", "scenario-deduction",
                     "model-silhouette", "model-review-technical"):
            with self.subTest(missing=name):
                path = (self.root / ".agents/skills" / name / "SKILL.md" if "-" in name
                        else self.root / ".codex/agents" / f"{name}.toml")
                content = path.read_bytes()
                path.unlink()
                with self.assertRaisesRegex(ValueError, name):
                    self.run_cli("check")
                path.write_bytes(content)
        self.run_cli("check")

    def test_model_blockout_skips_surface_work_and_source_has_review_before_detail(self):
        self.prepare_planner()
        args = ("plan", "--brief", "Build a prop", "--area", "blender", "--model", "create")
        blockout = self.run_cli(*args, "--delivery", "blockout")
        for module in ("scene", "blockout", "compare", "review-visual"):
            self.assertIn(f"$model-{module} ", blockout)
        for module in ("forms", "topology", "materials", "uv", "bake", "detail", "rig", "export"):
            self.assertNotIn(f"$model-{module} ", blockout)
        self.assertNotIn("unity_integrator", blockout)
        source = self.run_cli(*args)
        self.assertEqual(source.count("Blender MCP"), 1)
        self.assertIn("Blender MCP (blender_specialist", source)
        review = re.search(r"^Handoff \| .*asset_reviewer.*C02.*$", source, re.M)
        self.assertIsNotNone(review)
        self.assertLess(review.start(), source.index("model-forms", source.index("Wave 1 |")))
        self.assertRegex(source, r"Handoff \| .*asset_reviewer.*reopened.*14")
        self.assertNotIn("$model-rig ", source)
        self.assertNotIn("unity_integrator", source)
        imported = self.run_cli(*args, "--delivery", "blockout", "--stage", "15")
        self.assertIn("unity_integrator |", imported)
        self.assertIn("$model-export ", imported)
        self.assertIn("Unity Editor", imported)

    def test_model_diagnosis_then_scoped_correction_with_downstream_review(self):
        records = self.prepare_planner()
        brief = ("plan", "--brief", "Repair weighted sleeve", "--area", "blender", "--model", "refine")
        diagnostic = self.run_cli(*brief)
        self.assertIn("Diagnosis only", diagnostic)
        self.assertIn("$model-diagnose ", diagnostic)
        self.assertNotIn("$model-rig ", diagnostic)
        self.assertNotIn("reference_researcher", diagnostic)
        revised = (*brief, "--stage", "12", "--stage", "08", "--stage", "05")
        self.run_cli(*revised, "--save", "sleeve")
        path = records / "sleeve.md"
        record = path.read_text(encoding="utf-8")
        self.assertIn("Delivery: refinement", record)
        self.assertIn("Additional stages: 05 08 12", record)
        for skill in ("diagnose", "forms", "topology", "rig", "compare"):
            self.assertIn(f"$model-{skill} ", record)
        self.assertNotIn("$model-bake ", record)
        self.assertNotIn("unity_integrator", record)
        self.assert_resume_preserves_edits(path, *brief, "--stage", "11", "--save", "sleeve")

    def test_invalid_model_assignments_fail_before_writing(self):
        records = self.prepare_planner()
        args = ("plan", "--brief", "Prop", "--area", "blender")
        for options in (("--delivery", "source"), ("--stage", "05"),
                        ("--model", "create", "--delivery", "refinement"),
                        ("--model", "refine", "--delivery", "unity"),
                        ("--model", "refine", "--stage", "14"),
                        ("--model", "refine", "--stage", "16"),
                        ("--model", "create", "--stage", "09", "--stage", "09")):
            with self.subTest(options=options), self.assertRaises(ValueError):
                self.run_cli(*args, *options, "--save", "bad-model")
        self.assertFalse(records.exists())

    def test_model_procedure_must_match_checklist(self):
        self.prepare_check()
        path = self.root / "docs/engineering/3d-modeling.md"
        original = path.read_text(encoding="utf-8")
        self.run_cli("check")
        for identifier in ("### 09.", "| C03 |"):
            with self.subTest(identifier=identifier):
                path.write_text(original.replace(identifier, "Dropped", 1), encoding="utf-8")
                with self.assertRaises(ValueError):
                    self.run_cli("check")

    def test_model_checklist_is_saved_once_with_evidence(self):
        records = self.prepare_planner()
        checklist = (self.root / "docs/templates/model-checklist.md").read_text(encoding="utf-8").strip()
        self.assertTrue(checklist.startswith("### Model quality"))
        for key, args in (("sign", ("--brief", "District sign", "--model", "create", "--save", "sign")),
                          ("1.1", ("1.1", "--model", "refine", "--save"))):
            with self.subTest(key=key):
                command = ("plan", "--area", "blender", *args)
                self.run_cli(*command)
                path = records / f"{key}.md"
                record = path.read_text(encoding="utf-8")
                self.assertEqual(record.count("### Model quality"), 1)
                delivery = "source" if key == "sign" else "refinement"
                expected = checklist.replace("Delivery: [fill]", f"Delivery: {delivery}")
                self.assertIn(expected, record.partition("## Evidence and handoff")[2])
                self.assert_resume_preserves_edits(path, *command)

    def test_model_check_rejects_missing_and_incomplete_brief_but_accepts_blockout(self):
        self.prepare_check()
        self.run_cli("plan", "--brief", "Sign", "--area", "blender", "--model", "create", "--delivery", "blockout",
                     "--save", "sign-test")
        path = self.root / "docs/tasks/sign-test.md"
        self.run_cli("check")
        with self.assertRaises(ValueError):
            self.run_cli("check", "--model", "sign-test")
        task = path.read_text(encoding="utf-8").partition("### Model quality")[0]
        task = task.replace("[fill]", "Fixture evidence.")
        path.write_text(task, encoding="utf-8")
        with self.assertRaises(ValueError):
            self.run_cli("check", "--model", "sign-test")
        path.write_text(task + quality_record("blockout", BLOCKOUT), encoding="utf-8")
        self.run_cli("check", "--model", "sign-test")

    def test_numbered_model_requires_unity_evidence_before_completion(self):
        self.prepare_check()
        path = self.root / "docs/tasks/0.2.md"
        self.run_cli("plan", "0.2", "--area", "blender", "--model", "create", "--delivery", "unity", "--save")
        text = path.read_text(encoding="utf-8").partition("### Model quality")[0]
        self.assertIn("| G04 | S09 S10 S11 |", text)
        task = reviewed_scenario(text)
        plan = self.root / nw.PLAN
        plan.write_text(plan.read_text(encoding="utf-8").replace("- [ ] **0.2**", "- [x] **0.2**"),
                        encoding="utf-8")
        path.write_text(task + quality_record("unity", SOURCE), encoding="utf-8")
        with self.assertRaises(ValueError):
            self.run_cli("check")
        path.write_text(task + quality_record("unity", SOURCE | {"15"}), encoding="utf-8")
        self.run_cli("check")
        self.run_cli("check", "--model", "0.2")
        self.run_cli("check", "--scenario", "0.2")

    def test_unrelated_and_existing_records_do_not_acquire_a_checklist(self):
        records = self.prepare_planner()
        self.run_cli("plan", "1.1", "--area", "blender", "--save")
        self.run_cli("plan", "2.1", "--save")
        for key in ("1.1", "2.1"):
            path = records / f"{key}.md"
            self.assertNotIn("### Model quality", path.read_text(encoding="utf-8"))
            self.assert_resume_preserves_edits(path, "plan", key, "--area", "blender",
                                              "--model", "refine", "--save")

    def test_blockout_and_unrelated_plans_need_no_blender(self):
        for key in ("1.3", "2.1"):
            draft = nw.planning.draft("Normal work", key=key)
            self.assertNotIn("blender", draft.lower())
            self.assertNotIn("asset_reviewer", draft)

    def test_plans_match_the_domain(self):
        design = nw.planning.draft("Compare settings", key="0.1")
        clock = nw.planning.draft("Advance time", key="2.1")
        self.assertIn("scenario_reviewer", design)
        self.assertIn("historical sources", design)
        self.assertNotIn("Unity Editor", design)
        self.assertIn("simulation_engineer", clock)
        self.assertIn("T02", clock)
        self.assertNotIn("historical sources", clock)
        save = nw.planning.draft("Persist the outcome", key="6.2")
        self.assertIn("unity_integrator", save)
        self.assertIn("neverwas-unity", save)
        self.assertIn("T12", save)
        for key in ("7.1", "8.2"):
            self.assertIn("layer owner", nw.planning.draft("Repair", key=key))

    def test_bad_anchor_and_missing_file(self):
        doc = self.root / "notes.md"
        for target in ("#other-heading", "missing.md"):
            doc.write_text(f"# Start\n[Go]({target})", encoding="utf-8")
            with self.assertRaises(ValueError):
                nw.local_links(doc)

    def test_check_reloads_linked_headings_after_edit(self):
        self.prepare_check()
        target = self.root / "docs/topic.md"
        target.write_text("# Old heading", encoding="utf-8")
        index = self.root / "docs/index.md"
        index.write_text("[Read](topic.md#old-heading)", encoding="utf-8")
        self.run_cli("check")
        target.write_text("# New heading", encoding="utf-8")
        with self.assertRaisesRegex(ValueError, r"Missing heading in index\.md: topic\.md#old-heading"):
            self.run_cli("check")
        index.write_text("[Read](topic.md#new-heading)", encoding="utf-8")
        self.run_cli("check")

    def test_source_links_and_task_records(self):
        # Check real destinations and existing records once, independently of fixture edits.
        docs = [*nw.ROOT.glob("*.md"), *(nw.ROOT / "docs").rglob("*.md"),
                *(nw.ROOT / ".agents/skills").glob("*/SKILL.md")]
        cache = {}
        for doc in docs:
            nw.local_links(doc, cache)
        tasks, _ = nw.backlog((nw.ROOT / nw.PLAN).read_text(encoding="utf-8"))
        nw.planning.check_records(nw.ROOT, tasks)

    def test_template_links_survive_working_copies(self):
        self.prepare_link_targets()
        for source, target in (
            ("docs/templates/task-record.md", "docs/tasks/0.1.md"),
            ("docs/templates/model-checklist.md", "docs/tasks/district-sign.md"),
            (nw.SHEET, "docs/chapters/rehearsal.md"),
        ):
            with self.subTest(template=source):
                doc = self.root / target
                doc.parent.mkdir(parents=True, exist_ok=True)
                doc.write_bytes((nw.ROOT / source).read_bytes())
                nw.local_links(doc)
        (self.root / "docs/project-record.md").unlink()
        with self.assertRaisesRegex(ValueError, "project-record"):
            nw.local_links(self.root / "docs/tasks/0.1.md")

    def test_missing_unity_is_not_a_pass(self):
        with self.assertRaisesRegex(ValueError, "unavailable"):
            nw.unity(self.root, "edit")

    def prepare_link_targets(self):
        # Keep the real headings for copied templates, without pulling in unrelated chapters,
        # work in progress, assets or the Unity project through their outgoing links.
        for name in (nw.PLAN, "docs/project-record.md", "docs/engineering/3d-modeling.md",
                     "docs/design/scenario-creation.md"):
            self.copy_without_links(nw.ROOT / name)

    def copy_without_links(self, source):
        text = source.read_text(encoding="utf-8")
        if source == nw.ROOT / nw.PLAN:
            text = re.sub(r"^- \[[xX]\]", "- [ ]", text, flags=re.M)
        path = self.root / source.relative_to(nw.ROOT)
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(re.sub(r"\[([^\]\n]+)\]\([^\n)]+\)", r"\1", text), encoding="utf-8")

    def prepare_check(self):
        self.prepare_link_targets()
        (self.root / "docs/templates").mkdir()
        for name in (nw.SHEET, "docs/templates/task-record.md", "docs/templates/model-checklist.md"):
            (self.root / name).write_bytes((nw.ROOT / name).read_bytes())
        # Profiles are mutable in deletion tests. Give each check its own copies.
        (self.root / ".codex/agents").mkdir(parents=True)
        for agent in (nw.ROOT / ".codex/agents").glob("*.toml"):
            (self.root / ".codex/agents" / agent.name).write_bytes(agent.read_bytes())
        for skill in (nw.ROOT / ".agents/skills").glob("*/SKILL.md"):
            self.copy_without_links(skill)

    def test_asset_pairs_in_both_directions(self):
        self.prepare_check()
        for name in ("ProjectSettings/ProjectVersion.txt", "Packages/manifest.json",
                     "Assets/Neverwas.meta", "Assets/Neverwas/Scenes.meta",
                     "Assets/Neverwas/Scenes/LetterRoom.unity"):
            path = self.project / name
            path.parent.mkdir(parents=True, exist_ok=True)
            path.touch()
        with contextlib.redirect_stdout(io.StringIO()):
            with self.assertRaisesRegex(ValueError, "metadata"):
                nw.validate(self.root)
            path.with_suffix(".unity.meta").touch()
            nw.validate(self.root)
            path.unlink()
            with self.assertRaisesRegex(ValueError, "Missing asset|scene is missing"):
                nw.validate(self.root)

    def test_incomplete_results_fail(self):
        xml = self.root / "result.xml"
        for attrs in ('result="Failed" passed="4"', 'result="Passed" passed="0"',
                      'result="Passed" passed="1" skipped="1"',
                      'result="Passed" passed="1" inconclusive="1"'):
            xml.write_text(f"<test-run {attrs}/>", encoding="utf-8")
            with self.assertRaises(ValueError):
                nw.check_results(xml)

    def test_editor_invocation_and_fresh_output(self):
        version = self.project / "ProjectSettings/ProjectVersion.txt"
        version.parent.mkdir(parents=True)
        version.write_text("m_EditorVersion: 6000.3.30f1", encoding="utf-8")
        executable = self.root / "Fake Editor.exe"
        executable.touch()
        paths = set()

        def simulate(args, check):
            self.assertTrue(check)
            self.assertEqual(args[0], str(executable))
            self.assertIn("-runTests", args)
            self.assertEqual(args[args.index("-testPlatform") + 1], mode + "mode")
            path = Path(args[args.index("-testResults") + 1])
            self.assertFalse(path.exists())
            paths.add(path)
            path.write_text('<test-run result="Passed" passed="2"/>', encoding="utf-8")

        with patch.dict(nw.os.environ, UNITY_EDITOR=str(executable)), \
                patch.object(nw.subprocess, "run", side_effect=simulate), \
                contextlib.redirect_stdout(io.StringIO()):
            for mode in ("edit", "play", "edit"):
                nw.unity(self.root, mode)
            self.assertEqual(len(paths), 3)
            (self.project / "Temp").mkdir()
            (self.project / "Temp/UnityLockfile").touch()
            with self.assertRaisesRegex(ValueError, "open"):
                nw.unity(self.root, "edit")

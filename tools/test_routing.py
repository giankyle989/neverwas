"""Offline planning controls. No specialists are dispatched or task records modified."""
import re
import unittest

import modeling
import planning
import scenario
import workflows


class RoutingTests(unittest.TestCase):
    def test_split_keeps_jobs_inputs_and_final_handoffs_in_order(self):
        variants = (
            list(workflows.chapter_waves(tuple(scenario.GROUPS))),
            list(workflows.model_waves("create", set(modeling.STAGES))),
            list(workflows.model_waves("refine", set(modeling.STAGES), "fit")),
            [planning.override_wave(area) for area in planning.TEAMS],
        )
        for original in variants:
            for small, limit in ((True, None), (True, 3), (False, 2), (False, 1)):
                scheduled = iter(workflows.schedule(original, small, limit))
                width = 1 if limit == 1 else 2
                for wave in original:
                    for start in range(0, len(wave.jobs), width):
                        actual = next(scheduled)
                        self.assertEqual(actual.inputs, wave.inputs)
                        self.assertEqual(actual.jobs, wave.jobs[start:start + width])
                        if start + width >= len(wave.jobs):
                            self.assertEqual(actual.handoff, wave.handoff)
                        else:
                            self.assertIn("same input revision", actual.handoff)
                self.assertIsNone(next(scheduled, None))

    def test_split_previews_keep_design_and_delivery_gates(self):
        for area, mode, count, gates in (
                ("scenario", None, 25, ("merge provisional", "S14 inference", "before G05 passes")),
                ("blender", "create", 18, ("must pass C02", "execute in order 05", "reopened evidence"))):
            for flags in ({}, {"small": True}, {"concurrency": 1}):
                proposal = planning.draft("Test", area=area, model=mode, **flags)
                self.assertEqual(len(re.findall(r"^  \w+ \|", proposal, re.M)), count)
                self.assertIn(f"{count} assignments", proposal)
                offsets = [proposal.index(gate) for gate in gates]
                self.assertEqual(offsets, sorted(offsets))
                self.assertIn("unchanged control", proposal)
        unity = planning.draft("Test", area="blender", model="create", delivery="unity", concurrency=1)
        self.assertLess(unity.index("reopened evidence"), unity.index("export only"))
        self.assertLess(unity.index("export only"), unity.index("checks stage 15 before C10"))

    def test_override_assigns_relevant_skills_to_each_role(self):
        jobs = {job.owner: job.skills for job in planning.override_wave("simulation").jobs}
        self.assertEqual(jobs["unity_integrator"], ("neverwas-unity",))
        self.assertEqual(jobs["simulation_engineer"], ("neverwas-determinism",))
        self.assertIn("neverwas-evidence", jobs["verification_engineer"])
        self.assertNotIn("neverwas-unity", jobs["verification_engineer"])
        for area, team in planning.TEAMS.items():
            with self.subTest(area=area):
                jobs = planning.override_wave(area).jobs
                self.assertEqual(tuple(job.owner for job in jobs), team.owners)
                assigned = {skill for job in jobs for skill in job.skills}
                self.assertTrue({f"neverwas-{skill}" for skill in team.skills} <= assigned)

    def test_refinement_only_loads_diagnosed_skills(self):
        special = {"model-fit", "model-silhouette"}
        for stages in (("05",), ("06",), ("05", "06", "08")):
            for diagnosis, expected in ((None, set()), ("fit", {"model-fit"}),
                                        ("silhouette", {"model-silhouette"}), ("both", special)):
                plan = planning.draft("Repair", area="blender", model="refine", extras=stages,
                                      diagnosis=diagnosis, small=True)
                self.assertEqual({s for s in special if "$" + s in plan}, expected)
                self.assertIn("$model-forms ", plan)
                self.assertIn("$model-diagnose ", plan)
                self.assertIn("reopened evidence", plan)
        for mode, stages in ((None, ()), ("create", ("05",)), ("refine", ("08",)), ("refine", ())):
            with self.assertRaisesRegex(ValueError, "--diagnosis"):
                planning.draft("Invalid", area="blender", model=mode, extras=stages, diagnosis="fit")

    def test_risk_staffing_and_concurrency_are_independent(self):
        for area in planning.ORDINARY:
            for risk, count in (("low", 1), ("medium", 2), ("high", 3)):
                full = planning.draft("Test", area=area, risk=risk)
                limited = planning.draft("Test", area=area, risk=risk, concurrency=1)
                self.assertIn(f"Effort | {risk}", limited)
                roles = re.findall(r"^  (\w+) \|", limited, re.M)
                self.assertEqual(len(roles), count)
                self.assertEqual(roles, re.findall(r"^  (\w+) \|", full, re.M))
                if count == 1:
                    self.assertIn("1 independent reviewer", limited)
                else:
                    self.assertEqual(limited.count("Same input revision"), count)

    def test_reject_risk_overrides_on_protected_tasks(self):
        for area in set(planning.TEAMS) - planning.ORDINARY:
            with self.subTest(area=area), self.assertRaisesRegex(ValueError, "--risk"):
                planning.draft("Test", area=area, risk="low")
        for kwargs in ({"key": "1.2"}, {"scope": "trivial"}, {"small": True}):
            with self.assertRaisesRegex(ValueError, "--risk"):
                planning.draft("Test", area="docs", risk="medium", **kwargs)
        for limit in (0, 4):
            with self.assertRaisesRegex(ValueError, "--concurrency"):
                planning.draft("Test", area="docs", concurrency=limit)
        numbered = planning.draft("Test", key="2.1", concurrency=1)
        for owner in planning.TEAMS["simulation"].owners:
            self.assertIn(f"  {owner} |", numbered)
        self.assertIn(planning.PROBES["2.1"][1], numbered)

"""Draft, save and check task records without dispatching agents."""
from dataclasses import dataclass
import re

import modeling
import scenario
import workflows


@dataclass(frozen=True)
class Team:
    owners: tuple[str, ...]
    skills: tuple[str, ...] = ()
    tools: tuple[str, ...] = ()


ROLES = {
    "project_writer": "Draft the assigned document or lines. Trace each claim to its evidence.",
    "scenario_reviewer": "Check historical assumptions and feasible alternatives, read only.",
    "cutscene_director": "Own the editorial brief, branch coverage and final cut decisions.",
    "cutscene_reviewer": "Challenge skip and retry paths, then check the integrated evidence independently (read only).",
    "cinematic_artist": "Plan shots and blocking, then time the animatic against the assigned revision.",
    "playability_reviewer": "Trace a plausible player mistake and recovery, read only.",
    "level_designer": "Own the layout brief, sightlines, travel times and missed-source recovery.",
    "blender_specialist": "Verify the active file and unsaved changes. Own the assigned model, views and scoped exports.",
    "asset_reviewer": "Check scale, silhouette and player-facing cues from supplied evidence, read only.",
    "simulation_engineer": "Own rule changes in Runtime/Simulation. Supply a command trace.",
    "unity_integrator": "Own the assigned Unity adapter files. List wiring needed by the lead.",
    "accessibility_reviewer": "Challenge focus, reading speed and cue equivalence, read only.",
    "verification_engineer": "Prepare independent controls, own assigned tests and recheck the result.",
    "harness_engineer": "Own assigned tool code. Compare valid and invalid inputs.",
    "scope_reviewer": "Check the combined change against intent and boundaries, read only.",
}
SKILLS = {
    "plan": "lead coordinates and integrates",
    "scenario": "content team rehearses choices",
    "cutscene": "cutscene team plans, stages and reviews each branch",
    "blender": "blender_specialist checks the scene and prepares the asset",
    "asset-review": "asset_reviewer checks the result against the brief",
    "unity": "implementation owners trace behavior",
    "playtest": "QA compares runs",
    "evidence": "reviewer challenges proof",
    "determinism": "rules team compares execution traces",
}
MODEL_SKILLS = {
    "create": ("3d-model", "blender_specialist builds from the design and checks the saved assembly"),
    "refine": ("refine-model", "blender_specialist fixes a measured defect and compares matched views"),
}
EDITOR = "Unity Editor (exclusive operator)"
PLAYER = "Windows player (lead smoke test)"
TEAMS = {
    "docs": Team(("project_writer", "verification_engineer", "scope_reviewer")),
    "harness": Team(("harness_engineer", "verification_engineer", "scope_reviewer"),
                    ("evidence",), ("unittest (verifier runs fixtures)",)),
    "scenario": Team(("project_writer", "scenario_reviewer", "playability_reviewer"),
                     ("scenario",), ("web research (review historical sources)",)),
    "cutscene": Team(("cutscene_director", "cutscene_reviewer", "cinematic_artist"), ("cutscene",)),
    "layout": Team(("level_designer", "playability_reviewer", "scenario_reviewer"), ("scenario",)),
    "blender": Team(("blender_specialist", "asset_reviewer", "unity_integrator"),
                    ("blender", "asset-review"), ("Blender MCP (blender_specialist is the sole operator)",)),
    "rehearsal": Team(("project_writer", "verification_engineer", "playability_reviewer"),
                      ("scenario", "evidence")),
    "world": Team(("unity_integrator", "verification_engineer", "level_designer"),
                  ("unity", "evidence"), (EDITOR, PLAYER)),
    "simulation": Team(("simulation_engineer", "verification_engineer", "unity_integrator"),
                       ("unity", "determinism", "evidence"), (EDITOR, PLAYER)),
    "dialogue": Team(("unity_integrator", "playability_reviewer", "project_writer"),
                     ("unity", "scenario"), (EDITOR, PLAYER)),
    "access": Team(("unity_integrator", "accessibility_reviewer", "verification_engineer"),
                  ("unity", "evidence"), (EDITOR, PLAYER)),
    "persistence": Team(("unity_integrator", "verification_engineer", "playability_reviewer"),
                        ("unity", "evidence"), (EDITOR, PLAYER)),
    "qa": Team(("verification_engineer", "playability_reviewer", "scope_reviewer"),
               ("playtest", "evidence"), (EDITOR, PLAYER)),
    "study": Team(("project_writer", "playability_reviewer", "verification_engineer"),
                  ("playtest", "evidence"), (PLAYER,)),
}

RISKS = ("low", "medium", "high")
ORDINARY = {"docs", "harness", "world", "access", "dialogue"}
DIAGNOSES = workflows.DIAGNOSES

# Keep each override brief focused. Review and coordination stay with their owners.
ROLE_SKILLS = {
    "blender_specialist": ("blender",),
    "asset_reviewer": ("asset-review",),
    "simulation_engineer": ("determinism",),
    "unity_integrator": ("unity",),
    "verification_engineer": ("evidence", "determinism", "playtest"),
    "playability_reviewer": ("playtest",),
    "project_writer": ("scenario", "playtest"),
    "scenario_reviewer": ("scenario",),
    "level_designer": ("scenario",),
    "cutscene_director": ("cutscene",),
    "cinematic_artist": ("cutscene",),
    "cutscene_reviewer": ("cutscene",),
}


# Extra proof to try beyond the task description. The plan owns scope and status.
PROBES = {
    "0.1": ("scenario", "Compare two settings. Identify one fact that could invalidate each rescue."),
    "0.2": ("layout", "Walk both ways on paper. Remove the shortcut and check reachability."),
    "0.3": ("scenario", "Explain each refusal even when the warning is believed."),
    "0.4": ("rehearsal", "Compute slack for all four outcomes and miss one information source."),
    "1.1": ("world", "Launch a clean Windows build and check tracked metadata against ignored caches."),
    "1.2": ("world", "Pause while moving. Check focus and motion on resume."),
    "1.3": ("world", "Return to each landmark from another approach without a map."),
    "1.4": ("world", "Attempt interaction through a wall, then compare both route times."),
    "2.1": ("simulation", "T02 and T03. Compare stepped and jumped time at the exact cutoff and one tick late."),
    "2.2": ("simulation", "T05. Reverse duty and warning. Omit one and confirm P stays."),
    "2.3": ("simulation", "T06 and T09. Interrupt a commitment and retry from each aftermath."),
    "2.4": ("qa", "T09 and T10. Compare baseline, rescue, baseline at normal speed."),
    "3.1": ("world", "Trace all actors through the meeting and recover a moved person."),
    "3.2": ("world", "Navigate from a wrong turn using only the offered directions."),
    "3.3": ("simulation", "T08. Inspect or move proof and confirm only one location owns it."),
    "3.4": ("simulation", "T08. Talk across a scheduled move and inspect the previous location."),
    "4.1": ("dialogue", "Leave immediately on a fresh profile and verify the plan still works."),
    "4.2": ("dialogue", "Try a mistaken claim, then address the duty before warning P."),
    "4.3": ("access", "T07. Compare slow reading, skip, cancel and double input."),
    "4.4": ("dialogue", "Compare the line before and after loss. Check it gives away no deduction."),
    "5.1": ("simulation", "Persuade with each proof route. Retry without any current proof."),
    "5.2": ("simulation", "T03 and T05. Prepare early, reverse order and arrive one tick late."),
    "5.3": ("dialogue", "T04. Compare four frozen results and explain each observable absence."),
    "5.4": ("qa", "Rehearse all outcomes. Verify combined success at walking speed."),
    "6.1": ("access", "T07 and T09. Cancel restart and check focus, time and the decision."),
    "6.2": ("persistence", "T11 and T12. Relaunch after a failed write and a read-only replay."),
    "6.3": ("access", "T13. Mute sound, enlarge text and test focus and clock suspension."),
    "6.4": ("access", "T13 and T14. Disable sound and attempt to reach debug controls."),
    "7.1": ("qa", "Account for T01-T14. Reproduce a failure and repeat the affected checks."),
    "7.2": ("qa", "T10 and T14. Record the worst reset and clean extraction result."),
    "7.3": ("qa", "Confirm build ID, a clean profile and absence of internal solutions."),
    "8.1": ("study", "Separate assisted progress and forced returns from voluntary retries."),
    "8.2": ("qa", "Reproduce the highest-impact obstacle before and after the change."),
    "8.3": ("study", "Separate revised-build observations from delayed original-build returns."),
    "8.4": ("study", "Audit denominators and identify a result that would change the decision."),
}

# Public lookup suggestions only. Plan generation stays offline.
DICTIONARY = {
    "0.2": ("level_designer", "leading-lines"),
    "1.3": ("level_designer", "leading-lines"),
    "1.4": ("unity_integrator", "line-of-sight"),
    "3.2": ("level_designer", "leading-lines"),
    "3.3": ("unity_integrator", "environmental-storytelling"),
    "4.4": ("playability_reviewer", "environmental-storytelling"),
    "5.3": ("playability_reviewer", "environmental-storytelling"),
    "6.1": ("accessibility_reviewer", "diegetic-ui"),
    "6.4": ("accessibility_reviewer", "spatial-audio"),
}

FOLLOW_UP = {
    "1.1": "Lead creates the project and build profile before scene integration.",
    "2.1": "The lead owns the development-only controls if no adapter specialist is assigned.",
    "3.1": "If schedules require new rules, assign simulation_engineer after paths are agreed.",
    "4.3": "Assign simulation_engineer to any missing time-cost rules before integrating the UI.",
    "7.1": "After triage, assign each fix to its layer owner and repeat the affected checks.",
    "8.2": "After ranking failures, assign the selected fix to its layer owner and retest.",
}


def check_profiles(tasks, agents, skills):
    workflows.validate(agents, skills)
    missing = modeling.SPECIALISTS.keys() - agents
    if missing:
        raise ValueError(f"Missing model specialists: {', '.join(sorted(missing))}")
    if set(tasks) != PROBES.keys():
        raise ValueError(f"Update planning probes for {sorted(set(tasks) ^ PROBES.keys())}")
    for key, (role, slug) in DICTIONARY.items():
        if key not in tasks or role not in TEAMS[PROBES[key][0]].owners or not slug:
            raise ValueError(f"Invalid dictionary assignment for {key}")
    for area, team in TEAMS.items():
        if len(set(team.owners)) != 3 or not set(team.owners) <= (agents & ROLES.keys()):
            raise ValueError(f"Invalid or missing specialist in {area}")
        for name in ("plan", *team.skills):
            if name not in SKILLS or "neverwas-" + name not in skills:
                raise ValueError(f"Missing skill neverwas-{name}")
    for name, _ in MODEL_SKILLS.values():
        if name not in skills:
            raise ValueError(f"Missing skill {name}")
    for area, proof in PROBES.values():
        if area not in TEAMS or not proof.strip():
            raise ValueError(f"Invalid planning probe for {area}")


def assignment_skills(owner, team):
    names = [f"neverwas-{s}" for s in ROLE_SKILLS.get(owner, ()) if s in team.skills]
    return " ".join(names) or "neverwas-evidence"


def override_wave(area):
    team = TEAMS[area]
    if area == "blender":
        jobs = (
            workflows.work("blender_specialist", "neverwas-blender model-scene", "verify scene and inspect assigned objects"),
            workflows.work("asset_reviewer", "neverwas-asset-review model-review-visual", "review saved views only"),
            workflows.work("unity_integrator", "neverwas-evidence", "compare documented import targets without opening Unity"),
        )
    else:
        jobs = tuple(workflows.work(owner, assignment_skills(owner, team), ROLES[owner]) for owner in team.owners)
    return workflows.Wave(f"reviewed chapter and assigned {area} scope", jobs,
                          "repeat affected scenario checks on the integrated revision")


def draft(objective, *, key=None, area=None, small=False, exit_check="", model=None,
          groups=None, delivery=None, extras=(), scope=None, risk=None, concurrency=None, diagnosis=None):
    if model is not None and area != "blender":
        raise ValueError("--model requires --area blender.")
    default, proof = PROBES.get(key, ("docs", "Compare the requested change with a failing or unaffected case."))
    if groups is None:
        groups = scenario.scope(key, area, None)
    if diagnosis is not None and not model:
        raise ValueError("--diagnosis requires --model refine.")
    if risk is not None:
        if risk not in RISKS or key or small or scope or model or groups or area not in ORDINARY:
            raise ValueError("Use --risk for unnumbered docs, harness, world, access or dialogue briefs without --scope or --small.")
        if risk == "low":
            scope = "isolated"
        small = risk == "medium"
    if scope:
        eligible = {"trivial": {"docs"}, "isolated": ORDINARY}
        if key or small or model or groups or area not in eligible.get(scope, set()):
            raise ValueError("Reduced staffing requires an eligible unnumbered brief. Keep the regular review for this task.")
        if scope == "trivial":
            return (f"Goal | {objective}\n1 lead + 0 specialists. Wording or link only.\n"
                    "Skills (1) | $neverwas-plan (lead)\nTools (2) | Git and nw.py (lead)\n"
                    "Lead verifies the intended text or link, checks a nearby control and runs nw.py check.")
    if groups or model:
        extra_wave = None
        if key and groups and area and area != default and not model:
            extra_wave = override_wave(area)
        return workflows.describe(objective, key, groups, model, delivery, extras, small,
                                  DICTIONARY.get(key), proof, exit_check, extra_wave,
                                  concurrency=concurrency, diagnosis=diagnosis)
    limit = workflows.capacity(small, concurrency)
    team = TEAMS[area or default]
    roles = ROLES
    if area == "blender":
        roles = {**ROLES, "unity_integrator": "Check planned import scale, pivot and orientation against Unity requirements."}
        if key is None:
            proof = "Compare saved dimensions and silhouette with the brief at near and far viewing distances."
    elif area == "cutscene" and key is None:
        proof = ("Compare full playback and skip from the same state. Verify identical time, outcome, "
                 "player control and save data. Retry and check for stale cues.")
    owners = team.owners[:2] if small else team.owners
    staffing = f"1 lead + {len(owners)} parallel specialists"
    order = "Agree on inputs and one writer per file. Split independent work, then integrate."
    if scope == "isolated":
        owners = (team.owners[1],)
        staffing = "1 lead + 1 independent reviewer"
        order = "Lead implements the isolated fix. Reviewer prepares a counterexample and rechecks the final diff."
    effort = "low" if scope else "medium" if small and area in ORDINARY and not key else "high"
    assignments = []
    if len(owners) > limit:
        staffing = f"1 lead + {len(owners)} specialists, at most {limit} at a time"
    for index, role in enumerate(owners):
        if len(owners) > limit and index % limit == 0:
            assignments.append(f"Wave {index // limit + 1} | Same input revision")
        skills_for_job = assignment_skills(role, team)
        assignment = roles[role] if scope != "isolated" else "Challenge the failure case and integrated result, read only."
        assignments.append(f"  {role} | {skills_for_job} | {assignment}")
    skills = {f"neverwas-{s}": SKILLS[s] for s in ("plan", *team.skills, "evidence")}
    tools = ("Git (all inspect changes)", "nw.py (lead checks)", *team.tools)
    if key in DICTIONARY:
        role, slug = DICTIONARY[key]
        if area == "blender":
            role = "asset_reviewer"
        owner = role if role in owners else "unity_integrator" if "unity_integrator" in owners else "lead"
        tools += (f"Hypercho MCP ({owner} looks up {slug} for a design check)",)
    lines = [
        "Planning draft only. Confirm paths and capacity. For review-only requests all roles inspect without edits.",
        f"Goal {key or '(unlisted)'} | {objective}",
        f"Staffing | {staffing}",
        *assignments,
        f"Skills ({len(skills)}) | " + ", ".join(f"${s} ({purpose})" for s, purpose in skills.items()),
        f"Tools ({len(tools)}) | " + ", ".join(tools),
        f"Order | {order}",
        workflows.routing(effort),
        f"Acceptance probe | {proof}",
        "Handoff | Lead runs nw.py check. Independent reviewer checks the integrated result again after fixes.",
        workflows.RECHECK,
    ]
    if key in FOLLOW_UP:
        lines.append("Dependency | " + FOLLOW_UP[key])
    if exit_check:
        lines.append("Milestone exit | " + exit_check)
    return "\n".join(lines)


def check_slug(slug):
    if (not isinstance(slug, str) or not re.fullmatch(r"[a-z0-9]+(?:-[a-z0-9]+)*", slug)
            or re.fullmatch(r"con|prn|aux|nul|(?:com|lpt)[0-9]", slug)):
        raise ValueError("Saving a brief requires a safe lowercase slug, for example --save fix-link.")


def save_record(root, key, objective, proposal, *, delivery=None, extras=(), groups=(), trivial=False):
    directory = root / "docs/tasks"
    path = directory / f"{key}.md"
    if path.resolve().parent != root.resolve() / "docs/tasks":
        raise ValueError("Task records must stay directly under docs/tasks.")
    relative = path.relative_to(root).as_posix()
    if path.is_file():
        return f"Resume {relative}. Existing record unchanged."
    filename = "task-trivial.md" if trivial else "task-record.md"
    template = (root / "docs/templates" / filename).read_text(encoding="utf-8")
    fields = {"key": key, "objective": objective, "draft": proposal}
    if any("{{" + name + "}}" not in template for name in fields):
        raise ValueError("Task template requires {{key}}, {{objective}} and {{draft}}.")
    record = re.sub(r"{{(key|objective|draft)}}", lambda m: fields[m[1]], template)
    if groups:
        record = record.rstrip() + "\n\n" + scenario.checklist(groups)
    if delivery:
        checklist = (root / modeling.TEMPLATE).read_text(encoding="utf-8")
        checklist = checklist.replace("Delivery: [fill]", f"Delivery: {delivery}")
        checklist = checklist.replace("Additional stages: none", "Additional stages: " + (" ".join(extras) or "none"))
        record = record.rstrip() + "\n\n" + checklist
    directory.mkdir(parents=True, exist_ok=True)
    with path.open("x", encoding="utf-8", newline="\n") as output:
        output.write(record)
    return f"Saved {relative}"


def check_records(root, tasks, *, model=None, scenario_task=None):
    directory = root / "docs/tasks"
    records = {path.stem: path for path in directory.glob("*.md")}
    for kind, target in (("model", model), ("scenario", scenario_task)):
        if target is not None and target not in records:
            raise ValueError(f"Unknown {kind} task {target}. Use a saved task ID or slug.")
    completed = {key for key, (done, _) in tasks.items() if done}
    for key in completed:
        if not (directory / f"{key}.md").is_file():
            raise ValueError(f"Completed task {key} requires docs/tasks/{key}.md")
    for path in records.values():
        text = path.read_text(encoding="utf-8")
        sections = re.split(r"^##[ \t]+(.+?)[ \t]*$", text, flags=re.M)
        bodies = dict(zip(sections[1::2], sections[2::2]))
        for heading in ("Specification", "Plan", "Evidence and handoff"):
            if not bodies.get(heading, "").strip():
                raise ValueError(f"{path.name} requires a nonempty ## {heading} section")
        complete = path.stem in completed or path.stem in (model, scenario_task)
        evidence = bodies["Evidence and handoff"]
        try:
            if path.stem in scenario.TASKS or path.stem == scenario_task or scenario.REVIEW.search(text):
                scenario.check_review(evidence, path.stem, complete=complete)
            if path.stem == model or modeling.HEADING.search(text):
                modeling.check_quality(evidence, complete=complete)
        except ValueError as error:
            raise ValueError(f"{path.name}: {error}") from error
        if complete and re.search(r"\[fill\]|{{(?:key|objective|draft)}}", text):
            raise ValueError(f"{path.name} still contains unfilled template markers")

"""Compose offline briefs for the lead. Only the lead dispatches specialists."""
from dataclasses import dataclass

import modeling
import scenario


@dataclass(frozen=True)
class Job:
    owner: str
    skills: tuple[str, ...]
    output: str


@dataclass(frozen=True)
class Wave:
    inputs: str
    jobs: tuple[Job, ...]
    handoff: str


def work(owner, skills, output):
    return Job(owner, tuple(skills.split()), output)


# Each row starts from the same input revision. Dependent checks follow integration.
CHAPTER = {
    "G01": Wave("candidate ideas and the chapter question", (
        work("narrative_designer", "scenario-pitch", "S01 contrasting pitches with choices for prevention or mitigation"),
        work("project_writer", "scenario-emotion", "S02 emotional turns and a return decision per candidate"),
        work("playability_reviewer", "neverwas-evidence", "challenge one pitch with an indifferent player"),
    ), "playability_reviewer retests the chosen human problem without historical foreknowledge"),
    "G02": Wave("shortlisted pitches", (
        work("historical_researcher", "scenario-research", "S03 sources and disputed claims about who can act and when"),
        work("scenario_reviewer", "scenario-authenticity", "S04 independent historical and ethical objections"),
        work("project_writer", "scenario-character", "S05 provisional identity, authority, limits and stakes"),
    ), "scenario_reviewer checks the sourced identity and removes one premise per intervention"),
    "G03": Wave("accepted premise and available district sketch", (
        work("narrative_designer", "scenario-structure scenario-relationships", "S06 beats and S08 relationship dependencies"),
        work("project_writer", "scenario-character", "S07 motives, routines and refusal conditions"),
        work("scenario_reviewer", "neverwas-evidence", "separate belief, willingness and ability"),
    ), "scenario_reviewer checks each refusal against the relationship map and reopens affected G04 work"),
    "G04": Wave("approved setting, roles and time window", (
        work("level_designer", "scenario-layout", "S11 sketch with landmarks and walking times"),
        work("systems_designer", "scenario-timeline", "S09 unaided timeline, fixed events and deadlines to prevent harm"),
        work("narrative_designer", "scenario-timeline", "S10 individual routines and dated knowledge sources"),
    ), "join the schedule and sketch before testing missing information"),
    "G05": Wave("people, timeline and routes", (
        work("systems_designer", "scenario-intervention",
             "S12 first-visit conditions and costs for direct action or persuasion. "
             "Record when the change becomes irreversible and when any delayed reply arrives"),
        work("level_designer", "scenario-clues", "S13 local clues to cause and timing, with alternative sources"),
        work("dialogue_writer", "scenario-dialogue",
             "S15 responses to a prediction alone, current evidence, interruptions and repeat requests"),
    ), "merge provisional action, clue and dialogue drafts before testing S14"),
    "G06": Wave("integrated interventions, clues and responses", (
        work("verification_engineer", "scenario-rehearsal",
             "S18 test each cutoff in each order. Separate timely action with a delayed reply from late action"),
        work("playability_reviewer", "scenario-rehearsal", "S17 unexpected actions, mistakes and a useful late fallback"),
        work("project_writer", "scenario-outcomes",
             "S16 visible consequences and eligible decisions for unaided, partial and fullest plausible outcomes"),
    ), "verification_engineer and playability_reviewer replay a missed clue and test retry after the fullest intervention"),
    "G07": Wave("feasibility estimate, prototype and build evidence", (
        work("production_planner", "scenario-feasibility", "S19 reconcile costs, assets and dependencies"),
        work("unity_integrator", "neverwas-unity", "S20 compare measured prototype routes with predictions"),
        work("verification_engineer", "neverwas-playtest", "audit the T01-T14 matrix and blockers"),
    ), "verification_engineer verifies the frozen candidate after exclusive editor access is released"),
    "G08": Wave("authorized sessions and anonymized results by build", (
        work("playability_reviewer", "neverwas-playtest", "S21 observed actions and competing explanations"),
        work("project_writer", "neverwas-playtest", "S22 revision, retests and proposed decision"),
        work("verification_engineer", "neverwas-evidence", "check eligibility and delayed returns separately"),
    ), "playability_reviewer challenges the recommendation against eligible observations and uncertainty"),
}
DEDUCTIONS = Wave("G05 merged drafts", (
    work("narrative_designer", "scenario-deduction", "S14 inference paths with latest useful times"),
    work("playability_reviewer", "neverwas-evidence", "recover from one missing source without a solution sheet"),
    work("dialogue_writer", "scenario-dialogue", "S15 retest responses in reverse order"),
), "playability_reviewer tests the joined inference and action trace before G05 passes")


def chapter_waves(groups):
    for group in groups:
        yield CHAPTER[group]
        if group == "G04":
            yield Wave("joined district sketch and routines", (
                work("playability_reviewer", "neverwas-evidence", "follow directions after missing the meeting"),
                work("scenario_reviewer", "neverwas-evidence", "trace how separated people hear the news in time"),
            ), "repeat the affected walk on the reconciled district revision")
        if group == "G05":
            yield DEDUCTIONS
        if group == "G06" and "G07" not in groups:
            yield Wave("paper rehearsal before production", (
                work("production_planner", "scenario-feasibility", "early S19 inventory, cost risks and cuts"),
                work("scope_reviewer", "neverwas-evidence", "check a cheaper prototype still tests the decision"),
            ), "carry the estimate to G07 without claiming build verification")


DIAGNOSES = {
    "silhouette": ("model-silhouette",),
    "fit": ("model-fit",),
    "both": ("model-silhouette", "model-fit"),
}


def model_waves(mode, stages, diagnosis=None):
    if diagnosis is not None and (diagnosis not in DIAGNOSES or mode != "refine" or stages.isdisjoint({"05", "06"})):
        raise ValueError("--diagnosis requires --model refine and affected stage 05 or 06.")
    if mode == "create":
        yield Wave("asset brief and existing references", (
            work("reference_researcher", "model-references", "01 sourced construction and dimensions"),
            work("art_director", "model-concept", "02 silhouette targets and gameplay views"),
            work("technical_artist", "model-technical", "03 topology, motion and cost constraints"),
        ), "lead reconciles reference conflicts and accepts C01 before construction")
    else:
        yield Wave("protected baseline and defect report", (
            work("blender_specialist", "model-scene model-diagnose", "confirm scene, reproduce defect and preserve a control"),
            work("asset_reviewer", "model-review-visual", "independent baseline comparison from saved captures"),
            work("technical_artist", "model-review-technical", "identify invalidated maps, weights and imports"),
        ), "declare affected stages before edits and repeat downstream checks")
        if stages == {"14"}:
            return
        for key, owner, skill in (("01", "reference_researcher", "model-references"),
                                  ("02", "art_director", "model-concept"),
                                  ("03", "technical_artist", "model-technical")):
            if key in stages:
                yield Wave("existing C01 target", (
                    work(owner, skill, f"{key} revised constraints"),
                    work("asset_reviewer", "model-review-visual", "compare protected feature"),
                ), "reconcile updated C01 before editing")
    if "04" in stages:
        fit = "15" in stages
        yield Wave("confirmed C01 and isolated scene", (
            work("blender_specialist", "model-scene model-blockout" + (" model-export" if fit else ""),
                 "04 saved assembly, dimensions and approach views"),
            work("asset_reviewer", "model-review-visual", "prepare a wrong-turn and reach test"),
            work("unity_integrator", "neverwas-unity model-export", "check early fit once the assigned blockout is available")
            if fit else work("art_director", "model-concept", "check target silhouette in the intended camera"),
        ), "asset_reviewer must pass C02 on the saved blockout before detail")
    phases = (
        (("05", "06", "07", "08"), "model-forms model-forms model-detail model-topology"),
        (("09", "10", "11"), "model-uv model-bake model-materials"),
        (("12", "13"), "model-rig model-optimize"),
    )
    for keys, modules in phases:
        selected = {k: name for k, name in zip(keys, modules.split()) if k in stages}
        if not selected:
            continue
        skills = list(dict.fromkeys(selected.values()))
        if diagnosis and selected.keys() & {"05", "06"}:
            skills.extend(DIAGNOSES[diagnosis])
        advisor = "material_artist" if "09" in keys else "technical_artist"
        yield Wave("approved preceding stages and protected control", (
            work("blender_specialist", " ".join(["model-scene", *skills]),
                 "execute in order " + ", ".join(selected) + " and save each pass"),
            work(advisor, "model-review-technical", "trace dependencies and plan checks from prior evidence"),
            work("asset_reviewer", "model-review-visual", "select comparison views and an unaffected feature"),
        ), "review each applicable checkpoint on fresh evidence before dependent work")
    yield Wave("accepted source changes", (
        work("blender_specialist", "model-scene model-compare", "14 reopen and capture matched views"),
        work("asset_reviewer", "model-review-visual", "derive visual checks from targets and baseline"),
        work("technical_artist", "model-review-technical", "prepare independent measurement checks"),
    ), "asset_reviewer checks reopened evidence and technical findings at 14")
    if "15" in stages:
        yield Wave("reviewed source and assigned export path", (
            work("blender_specialist", "model-scene model-export", "export only the approved assembly"),
            work("unity_integrator", "neverwas-unity model-export", "prepare import checks, wait for export before importing"),
            work("asset_reviewer", "model-review-technical", "define source-to-import comparisons"),
        ), "unity_integrator verifies import and metadata, asset_reviewer checks stage 15 before C10")


RECHECK = "Retest | Reopen dependent checks. Repeat the failure and an unchanged control."


def routing(effort):
    return (f"Effort | {effort} for lead. Match tool access. "
            "Use low for lookups, medium for edits, high for risky decisions.")


def capacity(small, concurrency):
    if concurrency is not None and concurrency not in (1, 2, 3):
        raise ValueError("--concurrency must be 1, 2 or 3.")
    return min(2 if small else 3, concurrency or 3)


def schedule(waves, small=False, concurrency=None):
    """Split work on the same inputs. The original gate follows the last batch."""
    limit = capacity(small, concurrency)
    for wave in waves:
        for start in range(0, len(wave.jobs), limit):
            end = start + limit
            handoff = (wave.handoff if end >= len(wave.jobs)
                       else "hold outputs and continue on the same input revision")
            yield Wave(wave.inputs, wave.jobs[start:end], handoff)


def resources(waves, groups, mode):
    roles = set()
    skills = {"neverwas-plan": "lead", "neverwas-evidence": "independent review"}
    if groups:
        skills["neverwas-scenario"] = "lead"
    if mode:
        skills["3d-model" if mode == "create" else "refine-model"] = "blender_specialist"
        skills["neverwas-blender"] = "blender_specialist"
        skills["neverwas-asset-review"] = "asset_reviewer"
    for wave in waves:
        for job in wave.jobs:
            roles.add(job.owner)
            for name in job.skills:
                skills.setdefault(name, "see assignment")
    return roles, skills


def describe(objective, key, groups, mode, delivery, extras, small, lookup, proof, exit_check, extra_wave,
             *, concurrency=None, diagnosis=None):
    waves = list(chapter_waves(groups))
    if extra_wave:
        waves.append(extra_wave)
    if mode:
        delivery = delivery or ("source" if mode == "create" else "refinement")
        waves.extend(model_waves(mode, modeling.REQUIRED[delivery].union(extras), diagnosis))
    waves = list(schedule(waves, small, concurrency))
    roles, skills = resources(waves, groups, mode)
    tools = ["Git (all inspect changes)", "nw.py (lead checks)"]
    if "historical_researcher" in roles:
        tools.append("web research (historical_researcher and scenario_reviewer check historical sources)")
    if "reference_researcher" in roles:
        tools.append("reference research (reference_researcher checks period sources)")
    if "blender_specialist" in roles:
        tools.append("Blender MCP (blender_specialist is the sole operator)")
    if "neverwas-unity" in skills:
        tools.append("Unity Editor (unity_integrator only)")
    if "neverwas-playtest" in skills:
        tools.append("Windows player (lead coordinates sessions)")
    if lookup:
        owner, slug = lookup
        owner = "asset_reviewer" if "asset_reviewer" in roles else owner if owner in roles else "lead"
        tools.append(f"Hypercho MCP ({owner} looks up {slug} for a design check)")
    first = len(waves[0].jobs)
    staffing = "1 specialist" if first == 1 else f"{first} parallel specialists"
    lines = [
        "Planning draft only. Lead dispatches. For review-only requests inspect without edits.",
        f"Goal {key or '(unlisted)'} | {objective}",
        f"Capacity | 1 lead + {staffing} in wave 1, "
        f"{len(roles)} distinct specialist roles and {sum(len(w.jobs) for w in waves)} assignments "
        f"across {len(waves)} waves.",
        f"Skills ({len(skills)}) | " + ", ".join(f"${s} ({purpose})" for s, purpose in skills.items()),
        f"Tools ({len(tools)}) | " + ", ".join(tools),
        "Order | Supply one input revision per wave. Return outputs, evidence, conflicts and retests to the lead.",
        routing("high"),
        RECHECK,
    ]
    if groups:
        writer = "project_writer" if "project_writer" in roles else "lead"
        lines.append(f"Chapter | {writer} alone integrates the worksheet. Other specialists return findings.")
        lines.append(scenario.DESIGN)
        if "G04" in groups:
            lines.append("Moved meeting | Recheck G04, affected G05 clues and G06 deadlines.")
        if key == "0.4":
            lines.append("London prototype | Rehearse all four outcomes. "
                         "Replay the same missed clue through B then A and A alone.")
    if "blender_specialist" in roles:
        lines.append("Asset | Only blender_specialist writes the source. Advisors and asset_reviewer use saved evidence.")
    if mode == "create" or mode == "refine" and extras:
        lines.append("Mesh edits | Recheck affected UVs, maps, weights, costs and exports. Review reopened source at C10.")
    for number, wave in enumerate(waves, 1):
        lines.append(f"Wave {number} | Input: {wave.inputs}")
        for job in wave.jobs:
            lines.append(f"  {job.owner} | {', '.join(job.skills)} | {job.output}")
        lines.append(f"Handoff | {wave.handoff}.")
    if key:
        lines.append(f"Acceptance probe | {proof}")
    if exit_check:
        lines.append(f"Milestone exit | {exit_check}")
    lines.append("Lead integrates and runs nw.py check. Independent reviewers recheck the saved result after fixes.")
    return "\n".join(lines)


def validate(agents, skills):
    if tuple(CHAPTER) != tuple(scenario.GROUPS):
        raise ValueError("Missing scenario wave or checkpoint.")
    groups = tuple(CHAPTER)
    for mode in ("create", "refine"):
        diagnosis = "both" if mode == "refine" else None
        waves = [*chapter_waves(groups), *model_waves(mode, set(modeling.STAGES), diagnosis)]
        for wave in waves:
            owners = {job.owner for job in wave.jobs}
            if len(owners) != len(wave.jobs) or not 2 <= len(owners) <= 3:
                raise ValueError(f"Invalid parallel assignments for {wave.inputs}.")
        roles, required = resources(waves, groups, mode)
        missing = sorted((roles - agents) | (required.keys() - skills))
        if missing:
            raise ValueError("Missing pipeline roles or skills: " + ", ".join(missing))

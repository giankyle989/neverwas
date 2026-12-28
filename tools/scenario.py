"""Scenario checkpoints. Reviewers judge the historical and playable evidence."""
import re


PROCEDURE = "docs/design/scenario-creation.md"
DESIGN = (
    "Design | Is prevention of the initiating event plausible? Give evidence. "
    "If the hazard is fixed or prevention fails, who can still benefit from mitigation? "
    "Compare the unaided outcome, meaningful partial help and the fullest plausible intervention."
)
STAGES = {
    "S01": "Scenario ideation", "S02": "Experience and emotional direction",
    "S03": "Historical research", "S04": "Historical and ethical review",
    "S05": "Player identity and stakes", "S06": "Narrative structure",
    "S07": "Character development", "S08": "Relationship mapping",
    "S09": "Baseline timeline", "S10": "NPC knowledge and routines",
    "S11": "Spatial design", "S12": "Intervention design",
    "S13": "Clue placement", "S14": "Deduction mapping",
    "S15": "Dialogue and interaction design", "S16": "Outcome and aftermath design",
    "S17": "Edge cases and alternate solutions", "S18": "Timing and paper rehearsal",
    "S19": "Production feasibility", "S20": "Playable prototyping",
    "S21": "Blind playtesting", "S22": "Refinement and approval",
}
GROUPS = {
    "G01": "S01 S02", "G02": "S03 S04 S05", "G03": "S06 S07 S08",
    "G04": "S09 S10 S11", "G05": "S12 S13 S14 S15", "G06": "S16 S17 S18",
    "G07": "S19 S20", "G08": "S21 S22",
}
TASKS = {
    "0.1": ("G01", "G02"), "0.2": ("G04",), "0.3": ("G03",),
    "0.4": ("G05", "G06"), "7.3": ("G07",), "8.4": ("G08",),
}
AREAS = {"scenario": tuple(GROUPS)[:6], "layout": ("G04",), "rehearsal": ("G06",)}
HEADING = "### Scenario review"
REVIEW = re.compile(rf"^{HEADING}[ \t]*$", re.M)
HEADER = "| Checkpoint | Stages | Status | Independent reviewer | Evidence |"
DIVIDER = "| --- | --- | --- | --- | --- |"


def scope(key, area, selected):
    if key is not None:
        if selected:
            raise ValueError("--scenario is for free briefs only. Numbered tasks have fixed checkpoints.")
        return TASKS.get(key, ())
    defaults = AREAS.get(area, ())
    if not selected:
        return defaults
    if area == "scenario":
        defaults = tuple(GROUPS)
    if len(set(selected)) != len(selected) or not set(selected).issubset(defaults):
        raise ValueError("Use unique --scenario checkpoints within the brief's scenario, layout or rehearsal scope.")
    return tuple(sorted(selected))


def plan_lines(groups):
    yield f"Scenario review | Follow {PROCEDURE}. Record each decision against the integrated revision."
    for group in groups:
        work = ", ".join(f"{key} {STAGES[key]}" for key in GROUPS[group].split())
        yield f"  {group} | {work}"
    yield "Completion | Run python tools/nw.py check --scenario <id-or-slug> after independent review."


def checklist(groups):
    rows = [f"| {group} | {GROUPS[group]} | Unverified | [fill] | [fill] |" for group in groups]
    return "\n".join([HEADING, "", "Checkpoints: " + " ".join(groups), "", HEADER, DIVIDER, *rows, ""])


def check_procedure(root, sheet):
    text = (root / PROCEDURE).read_text(encoding="utf-8")
    if re.findall(r"^### (S\d+)\. (.+)$", text, re.M) != list(STAGES.items()):
        raise ValueError("The scenario procedure needs S01-S22 in order.")
    if re.findall(r"^\| (G\d+) \| ([^|]+) \|", text, re.M) != list(GROUPS.items()):
        raise ValueError("Check scenario checkpoints G01-G08 and their stages in the procedure.")
    expected = [(group, stage) for group, stages in GROUPS.items() for stage in stages.split()]
    if re.findall(r"^### (G\d+) · (S\d+) ", sheet, re.M) != expected:
        raise ValueError("The worksheet must cover each scenario stage under its checkpoint in order.")


def check_review(text, key, *, complete):
    sections = REVIEW.split(text)
    if len(sections) != 2:
        raise ValueError("Expected one ### Scenario review under Evidence and handoff.")
    section = re.split(r"^#{1,3} ", sections[1], maxsplit=1, flags=re.M)[0]
    declarations = re.findall(r"^Checkpoints:[ \t]*(.*)$", section, re.M)
    groups = declarations[0].split() if len(declarations) == 1 else []
    if not groups or groups != sorted(set(groups)) or not set(groups).issubset(GROUPS):
        raise ValueError("Declare unique scenario checkpoints in order.")
    if key in TASKS and tuple(groups) != TASKS[key]:
        raise ValueError(f"This task requires scenario checkpoints {' '.join(TASKS[key])}.")
    lines = [line.strip() for line in section.splitlines() if line.lstrip().startswith("|")]
    if lines[:2] != [HEADER, DIVIDER] or len(lines) != len(groups) + 2:
        raise ValueError("Expected one scenario review table row per declared checkpoint.")
    for group, line in zip(groups, lines[2:]):
        cells = [cell.strip() for cell in line[1:-1].split("|")]
        if not line.endswith("|") or len(cells) != 5 or cells[:2] != [group, GROUPS[group]]:
            raise ValueError(f"Expected scenario row {group} with stages {GROUPS[group]}.")
        status, reviewer, evidence = cells[2:]
        if status not in {"Pass", "Rework", "Unverified"} or (complete and status != "Pass"):
            raise ValueError(f"Check scenario result for {group}: {status}. Completion requires Pass.")
        if status == "Pass" and any(not field or "[fill]" in field for field in (reviewer, evidence)):
            raise ValueError(f"Scenario checkpoint {group} needs an independent reviewer and evidence.")

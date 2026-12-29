"""Model planning and structural checks. Visual judgments belong to the reviewer."""
import re


TEMPLATE = "docs/templates/model-checklist.md"
STAGES = tuple(f"{n:02}" for n in range(1, 16))
CHECKPOINTS = {
    "C01": ("01", "02", "03"),
    "C02": ("04",),
    "C03": ("05",),
    "C04": ("06",),
    "C05": ("07",),
    "C06": ("08",),
    "C07": ("09", "10"),
    "C08": ("11",),
    "C09": ("12",),
    "C10": ("13", "14", "15"),
}
SOURCE = {"01", "02", "03", "04", "05", "06", "08", "11", "13", "14"}
REQUIRED = {
    "blockout": {"01", "02", "03", "04", "14"},
    "source": SOURCE,
    "unity": SOURCE | {"15"},
    "refinement": {"14"},
}
SPECIALISTS = {
    "reference_researcher": "01 evidence and period constraints",
    "art_director": "02 design and 04-07 forms",
    "technical_artist": "03 approach, 08-10 mesh and bake, 12-13 deformation and costs",
    "material_artist": "09-11 surface treatment and lighting",
}
HEADING = re.compile(r"^### Model quality[ \t]*$", re.M)


def rows(section):
    entries = []
    for line in section.splitlines():
        if not re.match(r"^\|\s*C?\d+\s*\|", line):
            continue
        cells = [s.strip() for s in line.strip().strip("|").split("|", 3)]
        if len(cells) != 4 or not cells[1]:
            raise ValueError(f"Malformed model checklist row: {line}")
        entries.append(cells)
    if [row[0] for row in entries] != [*STAGES, *CHECKPOINTS]:
        raise ValueError("Expected model stages 01-15 and checkpoints C01-C10 exactly once, in order.")
    return entries


def check_quality(text, *, complete=False):
    sections = HEADING.split(text)[1:]
    if not sections:
        raise ValueError("Missing ### Model quality checklist.")
    for section in sections:
        section = re.split(r"^#{1,3} ", section, maxsplit=1, flags=re.M)[0]
        entries = rows(section)
        scopes = re.findall(r"^Delivery:[ \t]*(.*)$", section, re.M)
        scope = scopes[0].strip() if len(scopes) == 1 else ""
        if scope not in REQUIRED and (complete or scope != "[fill]"):
            raise ValueError("Set one model delivery to blockout, source, unity or refinement.")
        extras = re.findall(r"^Additional stages:[ \t]*(.*)$", section, re.M)
        ids = extras[0].split() if len(extras) == 1 else []
        if not ids or (ids != ["none"] and not set(ids).issubset(STAGES)):
            raise ValueError("List additional model stages as space-separated IDs or none.")
        additional = set() if ids == ["none"] else set(ids)
        passed = set()
        for key, _, result, evidence in entries:
            if result not in {"Pass", "Rework", "Unverified", "N/A"}:
                raise ValueError(f"{key} has an invalid model result: {result}")
            if result in {"Pass", "N/A"}:
                if not evidence or "[fill]" in evidence:
                    raise ValueError(f"{key} needs evidence or an exclusion reason.")
            elif complete:
                raise ValueError(f"{key} remains {result}.")
            if result == "Pass":
                passed.add(key)
        if complete:
            if scope == "refinement" and not additional - {"14"}:
                raise ValueError("List the affected stages of the refinement in Additional stages.")
            missing = (REQUIRED[scope] | additional) - passed
            if missing:
                raise ValueError(f"Required model stages need a pass: {', '.join(sorted(missing))}")
            for checkpoint, stages in CHECKPOINTS.items():
                if (checkpoint in passed) != bool(passed.intersection(stages)):
                    raise ValueError(f"{checkpoint} must match the applicable stages {', '.join(stages)}.")


def check_procedure(root):
    checklist = (root / TEMPLATE).read_text(encoding="utf-8")
    check_quality(checklist)
    entries = rows(checklist)
    if any(result != "Unverified" or evidence != "[fill]" for _, _, result, evidence in entries):
        raise ValueError("Start all model template rows unverified with empty evidence prompts.")
    procedure = (root / "docs/engineering/3d-modeling.md").read_text(encoding="utf-8")
    headings = re.findall(r"^### (\d+)\. (.+)$", procedure, re.M)
    if headings != [(key, name) for key, name, _, _ in entries if key in STAGES]:
        raise ValueError("Modeling procedure and checklist must have the same 15 stage IDs and names.")
    gates = re.findall(r"^\| (C\d+) \| ([^|]+) \| ([^|]+) \|", procedure, re.M)
    if len(gates) != len(CHECKPOINTS):
        raise ValueError("Modeling procedure must include checkpoints C01-C10 in order.")
    for gate, (key, label, _, _) in zip(gates, entries[len(STAGES):]):
        stages = CHECKPOINTS[key]
        span = stages[0] if len(stages) == 1 else f"{stages[0]}–{stages[-1]}"
        if gate != (key, label, span):
            raise ValueError(f"Model checkpoint {key} must match the checklist and stage grouping.")


def scope(mode, delivery, stages):
    if not mode:
        if delivery or stages:
            raise ValueError("--delivery and --stage require --model create or refine.")
        return None, ()
    delivery = delivery or ("refinement" if mode == "refine" else "source")
    if delivery not in REQUIRED or (mode == "refine") != (delivery == "refinement"):
        raise ValueError("Use --delivery refinement only for refine, or blockout, source or unity for create.")
    if len(set(stages)) != len(stages) or not set(stages).issubset(STAGES):
        raise ValueError("Use a unique --stage 01 through --stage 15 for each additional stage.")
    if delivery == "refinement" and set(stages) == {"14"}:
        raise ValueError("Refinement needs an affected --stage besides saved review at 14.")
    return delivery, tuple(sorted(set(stages) - REQUIRED[delivery]))


def plan_lines(root, delivery, extras):
    template = (root / TEMPLATE).read_text(encoding="utf-8")
    check_quality(template)
    names = {key: name for key, name, _, _ in rows(template)}
    selected = REQUIRED[delivery].union(extras)
    yield f"Quality | {delivery} | Required stages {' '.join(sorted(selected))} | docs/engineering/3d-modeling.md"
    yield "Visual review | Compare each applicable checkpoint with its reference. Visible misses require Rework even after technical checks pass."
    yield "Long sessions | Preserve the visual target. Save a versioned source and resume point before lengthy operations."
    if delivery == "refinement" and not extras:
        yield "Diagnosis only. Add affected --stage IDs before editing. Stage 14 alone cannot close a correction."
    for checkpoint, stages in CHECKPOINTS.items():
        work = ", ".join(f"{key} {names[key]}" for key in stages)
        label = "review" if selected.intersection(stages) else "justify exclusion"
        yield f"  {checkpoint} {names[checkpoint]} | {work} | {label}"
    yield "Recheck | Review any blockout before detail. Reopen the candidate, repeat affected checks and a control."
    yield "Completion | Run python tools/nw.py check --model <id-or-slug> after independent review."

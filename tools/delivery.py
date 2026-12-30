"""Read-only milestone status and handoff checks. No editor or chat access."""
from pathlib import Path
import re
import textwrap


def milestones(root):
    plan = (root / "docs/planning/phase-2.md").read_text(encoding="utf-8")
    entries = re.findall(r"^\| \*\*(\d+) · ([^|]+?)\*\* \| [^|]+ \| ([^|]+) \|$", plan, re.M)
    if [n for n, _, _ in entries] != list("12345"):
        raise ValueError("Check delivery order in docs/planning/phase-2.md")
    return {int(n): (title, goal) for n, title, goal in entries}


def record(root, number):
    return root / f"docs/tasks/titanic-m{number}.md"


def evidence(path):
    if not path.is_file():
        return ""
    return path.read_text(encoding="utf-8").partition("## Evidence and handoff")[2].strip()


def field(body, key):
    values = re.findall(r"^\*\*" + key + r"\*\* · (.+)$", body, re.M)
    if len(values) > 1:
        raise ValueError(f"Duplicate {key} in milestone evidence")
    return values[0].strip() if values else ""


def status(root):
    for n, (title, _) in milestones(root).items():
        path = record(root, n)
        body = evidence(path)
        state = "No record"
        if path.is_file():
            state = "Started"
            if re.search(r"^\*\*Next\*\* · \S", body, re.M) and "[fill]" not in body:
                state = "Evidence recorded"
            if record(root, n + 1).is_file():
                state = "Successor recorded"
            try:
                marker = field(body, "Delivery").lower()
            except ValueError:
                yield f"M{n}", title, "Conflicting delivery markers"
                continue
            if marker == "blocked":
                state = "Blocked"
            elif marker in ("ready", "verified"):
                state = f"Reported {marker}"
        yield f"M{n}", title, state


def parse_report(path):
    import xml.etree.ElementTree as ET

    try:
        return ET.parse(path).getroot()
    except ET.ParseError as error:
        raise ValueError(f"Invalid XML in {path.name}: {error}") from error


def _run(path, mode=None, revision=None):
    suite = parse_report(path)
    cases = suite.findall(".//test-case")
    if (suite.tag != "test-run" or suite.get("result") != "Passed" or not cases
            or any(int(suite.get(k, "0")) for k in ("skipped", "inconclusive", "failed"))
            or any(int(suite.get(k, "-1")) != len(cases) for k in ("total", "passed"))
            or any(case.get("result") != "Passed" for case in cases)
            or not any("Titanic" in case.get("fullname", "") for case in cases)):
        raise ValueError(f"Need complete passing results including Titanic in {path.name}")
    # Older Unity exports can omit these fields. Compare test identities even
    # when timestamps, whitespace, result IDs or element order have changed.
    platform = suite.get("test-platform") or suite.get("testPlatform")
    if platform and mode and platform.casefold() != mode.casefold():
        raise ValueError(f"Unexpected test platform in {path.name}")
    if revision and suite.get("revision", revision).casefold() != revision.casefold():
        raise ValueError(f"Unexpected revision in {path.name}")
    identities = frozenset(case.get("fullname", "").strip() for case in cases)
    if "" in identities:
        raise ValueError(f"Missing test identity in {path.name}")
    return len(cases), identities


def results(path):
    return _run(path)[0]


def handoff(root, number, revision, *, reviewed, released, no_successor, build_name=None):
    stages = milestones(root)
    if number not in stages or number == max(stages):
        raise ValueError("Only M1 through M4 have a successor. Stop after M5.")
    if not re.fullmatch(fr"m{number}[a-z][a-z0-9-]*", revision):
        raise ValueError(f"Use a matching milestone revision such as m{number}a")
    if any(record(root, n).exists() for n in stages if n > number):
        raise ValueError("A later task already exists. Check session metadata before proceeding.")
    if not (reviewed and released and no_successor):
        raise ValueError("Confirm review, released editors and absence of a successor session.")
    if (root / "NeverwasPrototype/Temp/UnityLockfile").exists():
        raise ValueError("Unity project appears open")
    if any(not record(root, n).is_file() for n in stages if n < number):
        raise ValueError("Missing earlier milestone record")
    body = evidence(record(root, number))
    limits, first = field(body, "Limits"), field(body, "Next")
    if (not limits or not first or "[fill]" in body or field(body, "Delivery").lower() not in ("", "ready", "verified")
            or not re.search(rf"\b{re.escape(revision)}\b", body, re.I)):
        raise ValueError("Missing revision, Limits or Next in evidence, or blocked delivery")
    build_name = build_name or f"Titanic-dev-{revision}"
    if not re.fullmatch(rf"Titanic-(?:[a-z0-9_-]+[-_])?{revision}", build_name, re.I):
        raise ValueError("Use a Titanic build folder matching the revision")
    build = Path("Builds") / build_name / "Neverwas.exe"
    if not (root / build).is_file() or not (root / build).stat().st_size:
        raise ValueError(f"Missing or empty build {build}")
    runs = []
    reports = []
    for mode in ("EditMode", "PlayMode"):
        path = root / f"Artifacts/{revision}-{mode}.xml"
        if path.name not in body:
            raise ValueError(f"Record {path.name} in milestone evidence")
        runs.append(_run(path, mode, revision))
        reports.append(path)
    if reports[0].samefile(reports[1]) or runs[0][1] == runs[1][1]:
        raise ValueError("Need separate Edit Mode and Play Mode evidence")
    if any(p.stat().st_mtime_ns > record(root, number).stat().st_mtime_ns
           for p in [root / build, *reports]):
        raise ValueError("Evidence changed after the task record. Review the revision again.")
    following = number + 1
    title, goal = stages[following]
    # The fresh thread receives only the next goal and bounded single-line excerpts.
    return (
        f"Lead Titanic M{following} - {title}. Read prior evidence at {root} without editing it. "
        f"Follow AGENTS.md and docs/engineering/workflow.md to prepare or verify the titanic-m{following} "
        "task worktree before saving. Use that worktree for the new milestone.\n"
        f"M{number} build {build.as_posix()}. Passed {runs[0][0]} Edit Mode and {runs[1][0]} Play Mode tests.\n"
        f"Limits: {textwrap.shorten(limits, 320)}\nFirst test: {textwrap.shorten(first, 400)}\n"
        f"Acceptance: {textwrap.shorten(goal, 480)}\n"
        f"See docs/tasks/titanic-m{number}.md evidence, delivery {following} in docs/planning/phase-2.md "
        "and relevant rules in docs/chapters/titanic.md. Keep London intact and work local. "
        "Keep fresh sessions in sequence. The old single-checkout examples are historical. Stop after M5."
    )

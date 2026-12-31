"""Bounded read-only task briefs. History is never used to infer current ownership."""
from pathlib import Path
import re
import shutil
import sys
import os
import textwrap

import planning
import worktrees


def record(root, key):
    if not re.fullmatch(r"[0-9]+\.[0-9]+", key):
        planning.check_slug(key)
    path = root / "docs/tasks" / f"{key}.md"
    if path.resolve() != root.resolve() / "docs/tasks" / path.name or not path.is_file():
        raise ValueError(f"Unknown or redirected task record {key}")
    return path


def section(body, heading):
    matches = list(re.finditer(r"^##[ \t]+(.+?)[ \t]*$", body, re.M))
    if sum(m[1] == heading for m in matches) > 1:
        raise ValueError(f"Conflicting {heading} sections. Reconcile before dispatch.")
    for i, match in enumerate(matches):
        if match[1] == heading:
            end = matches[i + 1].start() if i + 1 < len(matches) else len(body)
            return body[match.end():end].strip()
    return ""


def field(body, label):
    rows = re.findall(r"^\*\*" + re.escape(label) + r"\*\*[ \t]*[·:–-]?[ \t]*(.+)$", body, re.M)
    if len(rows) > 1:
        raise ValueError(f"Conflicting {label} lines. Reconcile the task before dispatch.")
    return rows[0].strip() if rows and "[fill]" not in rows[0] else ""


def active_task(root):
    index = root / "docs/project-record.md"
    if not index.is_file():
        return
    text = index.read_text(encoding="utf-8")
    # Use the latest explicitly active heading. Never search the history for a fallback.
    first = re.split(r"^##[ \t]+", text, maxsplit=2, flags=re.M)
    if len(first) > 1:
        title, _, paragraph = first[1].partition("\n")
        task = re.search(r"\]\(\./tasks/([a-z0-9.-]+)\.md\)", paragraph)
        if task and re.search(r"(?:\bin progress|^active|[·-] active)\s*$", title, re.I):
            return title, task[1]


def active(root):
    current = active_task(root)
    if current:
        title, key = current
        print(f"Project record | {title} | docs/tasks/{key}.md (verify live owner and revision)")
        brief(root, key, compact=True)


def brief(root, key, *, role=None, wave=None, budget=400, compact=False):
    if not 100 <= budget <= 1000:
        raise ValueError("Choose a context budget of 100 to 1000 words.")
    path = record(root, key)
    body = path.read_text(encoding="utf-8")
    state = section(body, "Current state")
    spec = section(body, "Specification")
    plan = section(body, "Plan")
    if wave is not None and (not role or wave < 1):
        raise ValueError("Use a positive --wave together with --role.")
    rows = []
    if not compact:
        rows.append(f"Task {key} | docs/tasks/{key}.md | Verify branch, ownership and evidence before action.")
    if role:
        if not re.fullmatch(r"[a-z][a-z0-9_]*", role) or not (
                role == "worker" or (root / ".codex/agents" / f"{role}.toml").is_file()):
            raise ValueError("Use an existing project role.")
        jobs = []
        number = None
        for line in plan.splitlines():
            if match := re.match(r"^Wave (\d+) \|", line):
                number = int(match[1])
            if re.match(r"^\s*" + re.escape(role) + r"\s*\|", line) and (wave is None or wave == number):
                parts = line.split("|", 2)
                if len(parts) != 3 or not all(part.strip() for part in parts):
                    raise ValueError("Incomplete assignment. Verify role, skill and output in Plan.")
                jobs.append(line.strip())
        if len(jobs) != 1:
            raise ValueError("Need one matching Plan row 'role | skills | assignment'. Check --wave or use the full brief.")
        rows.append("Proposed assignment | " + jobs[0])
    missing = []
    for label in ("Status", "Owner", "Revision", "Next", "Limits"):
        value = field(state, label)
        if value:
            rows.append(f"{label} | {value}")
        else:
            missing.append(label)
    if missing:
        if not state and field(plan, "Active ownership"):
            rows.append("Legacy record | Check Active ownership in Plan and verify against live sessions.")
        rows.append("Unconfirmed " + ", ".join(missing) + ". Inspect Plan and Evidence and handoff before resuming.")
    if not compact:
        for label in ("Goal", "Acceptance", "Rejection test"):
            if value := field(spec, label):
                rows.append(f"{label} | {value}")
        if not field(spec, "Goal") or not field(spec, "Acceptance"):
            rows.append("See Specification for the full goal and acceptance criteria.")
    # Cap single fields as well as the whole brief. Never silently truncate a limit.
    shortened = [textwrap.shorten(row, width=500 if not compact else 180, placeholder=" ...") for row in rows]
    clipped = any(" ".join(a.split()) != b for a, b in zip(rows, shortened))
    output = "\n".join(shortened)
    if clipped or len(output.split()) > budget:
        print("WARNING: Excerpt shortened. Read omitted fields in the source before acting.")
        if len(output.split()) > budget:
            output = " ".join(output.split()[:budget]) + " ..."
    print(output)
    if not compact and len(state.split()) > 400:
        print("WARNING: Current state exceeds 400 words. Move history into Evidence and handoff.")


def doctor(root, require):
    """Probe installed paths only. Do not launch editors or connect to their ports."""
    print(f"Python {sys.version.split()[0]} | {sys.executable}")
    print(f"Root {root} | primary {worktrees.primary(root)}")
    print("Git | " + worktrees._git(root, "--version"))
    project = root / "NeverwasPrototype"
    version_path = project / "ProjectSettings/ProjectVersion.txt"
    version = re.search(r"^m_EditorVersion: (\S+)", version_path.read_text(encoding="utf-8"), re.M) if version_path.is_file() else None
    program_files = Path(os.getenv("ProgramFiles", "C:/Program Files"))
    unity = program_files / "Unity/Hub/Editor" / (version[1] if version else "unknown") / "Editor/Unity.exe"
    blenders = sorted((program_files / "Blender Foundation").glob("Blender */blender.exe"))
    paths = {"unity": os.getenv("UNITY_EDITOR") or unity,
             "blender": os.getenv("BLENDER_EXE") or shutil.which("blender") or (blenders[-1] if blenders else None),
             "uvx": shutil.which("uvx")}
    missing = []
    for tool, path in paths.items():
        found = path and Path(path).is_file()
        print(f"{tool} | {path if found else 'not found'}")
        if tool in require and not found:
            missing.append(tool)
    if (project / "Temp/UnityLockfile").exists():
        print("Unity project lock present. Verify ownership before opening.")
    if missing:
        raise ValueError("Missing required dependencies: " + ", ".join(missing))

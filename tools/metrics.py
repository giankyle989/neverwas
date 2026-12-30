"""Opt-in local counts, outcomes and timings. Never store prompts or command arguments."""
from collections import defaultdict
from datetime import datetime, timezone
import json
import math
import sys
from pathlib import Path
import re
import stat
import tempfile
import time

import worktrees


LABELS = ("milestone", "category", "model", "effort")
MEASURES = ("seconds", "tokens_in", "tokens_out", "usd", "agents")
OUTCOMES = ("accepted", "rework", "blocked")
EXTRA = (*LABELS, "run_id", "outcome", "cached_in", "wait_seconds", "human_seconds")


def configure(usage, board):
    usage.add_argument("--run-id", help="Stable ID for this increment within the task. Replays count once.")
    usage.add_argument("--agents", type=int, help="Actual agent launches.")
    usage.add_argument("--cached-in", type=int, help="Cached subset of input tokens.")
    usage.add_argument("--wait-seconds", type=float, help="Waiting portion of --seconds.")
    usage.add_argument("--human-seconds", type=float, help="Human portion of --seconds, excluding waiting.")
    usage.add_argument("--outcome", choices=OUTCOMES, help="One observed review decision.")
    for field in LABELS:
        usage.add_argument("--" + field, help="Short ID for comparison, e.g. m2 or high.")
    board.add_argument("--all-worktrees", action="store_true", help="Include registered worktree measurements.")
    board.add_argument("--group-by", choices=("task", *LABELS), default="task",
                       help="Compare whole tasks by label. Multiple labels appear as mixed.")


def record_usage(root, args):
    log(root, args.task, **{key: getattr(args, key) for key in (*MEASURES, *EXTRA)})


def validate(task, seconds=None, tokens_in=None, tokens_out=None, usd=None):
    _check(dict(task=task, seconds=seconds, tokens_in=tokens_in, tokens_out=tokens_out,
                usd=usd, action="usage"))


def _check(row):
    if not isinstance(row, dict) or not {"task", "seconds", "tokens_in", "tokens_out", "usd", "action"} <= row.keys():
        raise ValueError("Incomplete measurement record")
    if not row["action"]:
        raise ValueError("Missing command name")
    if not re.fullmatch(r"(?:[a-z0-9]+(?:-[a-z0-9]+)*|\d+\.\d+)", row["task"]):
        raise ValueError("Use a task slug or numbered task ID")
    for key in (*LABELS, "run_id", "action"):
        if row.get(key) is not None and not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9_.-]{0,63}", row[key]):
            raise ValueError(f"Use a short ID for {key} with letters, numbers, dots, underscores or dashes")
    if row.get("outcome") not in (None, *OUTCOMES):
        raise ValueError("Unknown outcome")
    if (row.get("outcome") or row.get("run_id")) and datetime.fromisoformat(row["utc"]).tzinfo is None:
        raise ValueError("Expected a measurement timestamp with time zone")
    if row["action"] != "usage":
        if type(row["passed"]) is not bool or row["seconds"] is None or any(
                row.get(k) is not None for k in (*MEASURES[1:], *EXTRA)):
            raise ValueError("Expected a timed command")
    elif row.get("passed") is not None:
        raise ValueError("Use outcome for manual review decisions")
    if (row["tokens_in"] is None) != (row["tokens_out"] is None):
        raise ValueError("Supply both input and output token counts")
    if not row.get("outcome") and all(row.get(k) is None for k in MEASURES):
        raise ValueError("Supply time, token counts, agent count, cost or an outcome")
    for key in (*MEASURES, "cached_in", "wait_seconds", "human_seconds"):
        value = row.get(key)
        if value is None:
            continue
        if type(value) not in (int, float) or not 0 <= value <= sys.float_info.max:
            raise ValueError("Measurements must be finite and nonnegative")
        if key in ("agents", "tokens_in", "tokens_out", "cached_in") and type(value) is not int:
            raise ValueError("Use whole counts")
    if row.get("cached_in") is not None and (row["tokens_in"] is None or row["cached_in"] > row["tokens_in"]):
        raise ValueError("Cached tokens must be a subset of input tokens")
    if row.get("wait_seconds") is not None or row.get("human_seconds") is not None:
        parts = (row.get("wait_seconds") or 0) + (row.get("human_seconds") or 0)
        if row["seconds"] is None or (parts > row["seconds"] and not math.isclose(parts, row["seconds"])):
            raise ValueError("Waiting and human time must fit within --seconds")


def _path(root):
    path = root.resolve() / "Local/harness/metrics.jsonl"
    if path.resolve() != path:
        raise ValueError("Refusing redirected measurement path")
    try:
        info = path.stat()
    except FileNotFoundError:
        return path
    if info.st_nlink != 1 or not stat.S_ISREG(info.st_mode):
        raise ValueError("Expected a private regular measurement file")
    return path


def log(root, task, *, seconds=None, tokens_in=None, tokens_out=None, usd=None,
        action="usage", passed=None, agents=None, **extra):
    if extra.keys() - set(EXTRA):
        raise ValueError("Unexpected measurement fields")
    entry = dict(task=task, seconds=seconds, tokens_in=tokens_in, tokens_out=tokens_out,
                 usd=usd, action=action, passed=passed, utc=datetime.now(timezone.utc).isoformat())
    entry.update({k: v for k, v in dict(extra, agents=agents).items() if v is not None})
    _check(entry)
    path = _path(root)
    if entry.get("run_id"):
        for existing in _read(path):
            if _identity(existing) == _identity(entry):
                _same(existing, entry)
                return
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("a", encoding="utf-8") as stream:
        stream.write(json.dumps(entry) + "\n")


def timed(root, task, action, run, *, start=None):
    if task is None:
        return run()
    validate(task, seconds=0)
    if start is None:
        start = time.perf_counter()
    passed = False
    try:
        result = run()
        passed = True
        return result
    finally:
        log(root, task, seconds=time.perf_counter() - start, action=action, passed=passed)


def _read(path):
    if path.exists():
        with path.open(encoding="utf-8") as stream:
            for number, line in enumerate(stream, 1):
                try:
                    row = json.loads(line)
                    _check(row)
                except (ValueError, KeyError, TypeError, OverflowError) as error:
                    raise ValueError(f"Invalid metrics entry in {path} at line {number}") from error
                yield row


def _roots(root, include_all):
    if not include_all:
        yield root
        return
    main = worktrees.primary(root)
    for path, fields in worktrees._worktrees(main):
        if any(field.startswith("prunable") for field in fields):
            continue
        if path.resolve() != path or worktrees.primary(path) != main:
            raise ValueError("Unexpected checkout in worktree list")
        yield path


def _identity(row):
    if row.get("run_id"):
        return row["task"], row["run_id"]
    # Old files can have been copied between worktrees. Only fold exact duplicates.
    return json.dumps(row, sort_keys=True)


def _same(first, second):
    if {**first, "utc": None} != {**second, "utc": None}:
        raise ValueError("Conflicting measurements for the same task and run ID")


def _tasks(root, include_all=False):
    tasks = defaultdict(list)
    seen = {}
    decisions = defaultdict(lambda: defaultdict(dict))
    for checkout in _roots(root, include_all):
        occurrences = defaultdict(int)
        for row in _read(_path(checkout)):
            key = _identity(row)
            if not row.get("run_id"):
                # Two real increments can share one Windows clock tick.
                occurrences[key] += 1
                key = key, occurrences[key]
            if row.get("outcome"):
                decisions[row["task"], datetime.fromisoformat(row["utc"])][checkout][key] = None
            if key in seen:
                previous = seen[key]
                _same(previous, row)
                if not row.get("run_id") or datetime.fromisoformat(row["utc"]) >= datetime.fromisoformat(previous["utc"]):
                    continue
            seen[key] = row
    for row in seen.values():
        if not row.get("outcome"):
            tasks[row["task"]].append(row)
    # Local append order resolves ties. A copied log can be a prefix of another.
    # Ignore later replays of a stable ID before comparing simultaneous decisions.
    for (task, instant), by_root in decisions.items():
        orders = [[key for key in keys if datetime.fromisoformat(seen[key]["utc"]) == instant]
                  for keys in by_root.values()]
        longest = max(orders, key=len)
        keys = dict.fromkeys(key for order in orders for key in order)
        if len({seen[key]["outcome"] for key in keys}) > 1:
            if any(order != longest[:len(order)] for order in orders):
                raise ValueError(f"Conflicting simultaneous review decisions for {task}")
            keys = longest
        tasks[task].extend(seen[key] for key in keys)
    return tasks


def _total(rows, field, spec=","):
    values = [row[field] for row in rows if row.get(field) is not None]
    if field in ("usd", "seconds", "wait_seconds", "human_seconds"):
        from decimal import Decimal
        values = [Decimal(str(v)) for v in values]
    return format(sum(values), spec) if values else "-"


def _commands(rows):
    return (str(len(rows)), str(sum(not r["passed"] for r in rows)), _total(rows, "seconds", ".2f"))


def totals(root):
    """Legacy tuple layout. Command seconds and manual wall time now stay separate."""
    for task, rows in sorted(_tasks(root).items()):
        commands = [r for r in rows if r["action"] != "usage"]
        yield (task, *_commands(commands), _total(rows, "tokens_in"),
               _total(rows, "tokens_out"), _total(rows, "usd", ".4f"))


def _label(rows, field):
    labels = {r[field] for r in rows if r.get(field)}
    return labels.pop() if len(labels) == 1 else "(mixed)" if labels else "-"


def _outcomes(name, tasks):
    from decimal import Decimal

    accepted = first = reviewed = rework = 0
    spend = []
    complete = True
    for rows in tasks:
        decisions = sorted((r for r in rows if r.get("outcome")), key=lambda r: datetime.fromisoformat(r["utc"]))
        if decisions:
            reviewed += 1
            if decisions[-1]["outcome"] == "accepted":
                accepted += 1
                first += all(r["outcome"] == "accepted" for r in decisions)
            rework += sum(r["outcome"] == "rework" for r in decisions)
        increments = [r for r in rows if r["action"] == "usage" and any(r.get(k) is not None for k in MEASURES)]
        if (decisions and not increments) or any(r["usd"] is None for r in increments):
            complete = False
        spend.extend(Decimal(str(r["usd"])) for r in increments if r["usd"] is not None)
    cost = f"{sum(spend) / accepted:.4f}" if accepted and complete else "-"
    return (name, str(len(tasks)), str(accepted), f"{first}/{reviewed}" if reviewed else "-",
            str(rework), f"{sum(spend):.4f}" if spend else "-", cost)


def _timing(name, rows):
    wall = [r for r in rows if r["action"] == "usage" and r["seconds"] is not None]
    commands = [r for r in rows if r["action"] != "usage"]

    def part(field):
        return _total(wall, field, ".2f") if all(r.get(field) is not None for r in wall) else "-"

    wait, human = part("wait_seconds"), part("human_seconds")
    active = "-"
    if wait != "-" and human != "-":
        seconds = sum(max(0, r["seconds"] - r["wait_seconds"] - r["human_seconds"]) for r in wall)
        active = f"{seconds:.2f}"
    runs, failed, duration = _commands(commands)
    return (name, _total(wall, "seconds", ".2f"), active, wait, human, duration, runs, failed)


def _sections(tasks, field):
    groups = defaultdict(list)
    commands = defaultdict(list)
    for rows in tasks.values():
        groups[_label(rows, field)].append(rows)
        for row in rows:
            if row["action"] != "usage":
                commands[row["action"]].append(row)
    outcomes, timings, usage = [], [], []
    ordered = sorted(groups.items())
    if len(groups) > 1:
        ordered.append(("(all)", list(tasks.values())))
    for name, group in ordered:
        rows = [r for members in group for r in members]
        outcomes.append(_outcomes(name, group))
        timings.append(_timing(name, rows))
        usage.append((name, *(_total(rows, k) for k in ("agents", "tokens_in", "cached_in", "tokens_out")),
                      *(_label(rows, k) for k in LABELS if k != field)))
    title = field.title()
    return [
        ("Review outcomes", (title, "Tasks", "Accepted", "First pass", "Rework", "Logged USD", "USD/accepted"), outcomes),
        ("Time in seconds", (title, "Wall", "Active", "Wait", "Human", "Commands", "Runs", "Failed"), timings),
        ("Measured usage", (title, "Agents", "Input", "Cached", "Output",
                            *(k.title() for k in LABELS if k != field)), usage),
        ("Tracked commands", ("Command", "Runs", "Failed", "Seconds"),
         [(name, *_commands(rows)) for name, rows in sorted(commands.items())]),
    ]


def dashboard(root, progress, stages, html, *, args=None):
    include_all = getattr(args, "all_worktrees", False)
    field = getattr(args, "group_by", "task")
    sections = [
        ("Titanic / Phase 2", ("Stage", "Delivery", "Record"), list(stages)),
        *_sections(_tasks(root, include_all), field),
    ]
    scope = "registered worktrees" if include_all else "current checkout"
    note = (f"Usage scope covers {scope}. A dash means unreported or incomplete. "
            "First pass counts tasks accepted without rework or blocking among reviewed tasks. "
            "USD/accepted divides all reported costs by accepted tasks when spend is complete. "
            "Active excludes waiting and human time. Command durations can overlap. Cached tokens are included in input. "
            "Records alone do not prove completion.")
    if not html:
        print(progress)
        for title, headings, rows in sections:
            print("\n" + title)
            print(" | ".join(headings))
            for row in rows:
                print(" | ".join(row))
            if not rows:
                print("No entries yet.")
        print(note)
        return
    from html import escape

    body = ""
    for title, headings, rows in sections:
        body += f"<section><h2>{escape(title)}</h2>"
        if not rows:
            body += "<p>No entries yet.</p></section>"
            continue
        body += "<table><thead><tr>" + "".join(f"<th>{escape(h)}</th>" for h in headings) + "</tr></thead><tbody>"
        for row in rows:
            body += "<tr>" + "".join(f"<td>{escape(cell)}</td>" for cell in row) + "</tr>"
        body += "</tbody></table></section>"
    folder = root / "Artifacts"
    folder.mkdir(exist_ok=True)
    with tempfile.NamedTemporaryFile(mode="w", encoding="utf-8", dir=folder, prefix="workflow-",
                                     suffix=".html", delete=False) as output:
        output.write(f"""<!doctype html><html lang="en"><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>NEVERWAS · Development</title><style>
body{{background:#101c25;color:#f2ebdc;max-width:960px;margin:6vh auto;padding:0 5%;font:16px/1.5 system-ui}}
h1,h2{{font-family:Georgia,serif;font-weight:400}}h1{{font-size:2.6rem;margin:0}}
section{{background:#192933;margin:24px 0;padding:16px 24px;border-radius:12px;overflow:auto}}
h2{{margin:0 0 12px}} table{{border-collapse:collapse;width:100%;text-align:left;font-variant-numeric:tabular-nums}}
th,small{{color:#efbe78;letter-spacing:.08em;text-transform:uppercase;font-size:.78rem}}
td,th{{padding:10px;border-bottom:1px solid #39505d}} p{{color:#c3d1d6}}
</style><main><small>NEVERWAS / {datetime.now().astimezone():%Y-%m-%d %H:%M %Z}</small>
<h1>Development overview</h1><p>{escape(progress)}</p>{body}<p>{escape(note)}</p></main></html>""")
        print(Path(output.name).resolve())

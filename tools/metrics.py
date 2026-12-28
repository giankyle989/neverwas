"""Opt-in local measurements. Store counts only, never prompts or command arguments."""
from collections import defaultdict
from datetime import datetime, timezone
from html import escape
import json
import math
from pathlib import Path
import re
import tempfile
import time


def validate(task, seconds=None, tokens_in=None, tokens_out=None, usd=None):
    if not re.fullmatch(r"(?:[a-z0-9]+(?:-[a-z0-9]+)*|\d+\.\d+)", task):
        raise ValueError("Use a task slug or numbered task ID")
    if (tokens_in is None) != (tokens_out is None):
        raise ValueError("Supply both input and output token counts")
    if all(value is None for value in (seconds, tokens_in, usd)):
        raise ValueError("Supply time, token counts or cost")
    for value in (seconds, tokens_in, tokens_out, usd):
        if value is not None and (not math.isfinite(value) or value < 0):
            raise ValueError("Measurements must be finite and nonnegative")


def log(root, task, *, seconds=None, tokens_in=None, tokens_out=None, usd=None,
        action="usage", passed=None):
    validate(task, seconds, tokens_in, tokens_out, usd)
    entry = dict(task=task, seconds=seconds, tokens_in=tokens_in, tokens_out=tokens_out,
                 usd=usd, action=action, passed=passed, utc=datetime.now(timezone.utc).isoformat())
    folder = root / "Local/harness"
    folder.mkdir(parents=True, exist_ok=True)
    with (folder / "metrics.jsonl").open("a", encoding="utf-8") as stream:
        stream.write(json.dumps(entry) + "\n")


def timed(root, task, action, run):
    if task is None:
        return run()
    validate(task, seconds=0)
    start = time.perf_counter()
    passed = False
    try:
        result = run()
        passed = True
        return result
    finally:
        log(root, task, seconds=time.perf_counter() - start, action=action, passed=passed)


def totals(root):
    path = root / "Local/harness/metrics.jsonl"
    tasks = defaultdict(list)
    if path.exists():
        with path.open(encoding="utf-8") as stream:
            for number, line in enumerate(stream, 1):
                try:
                    row = json.loads(line)
                    validate(row["task"], row["seconds"], row["tokens_in"], row["tokens_out"], row["usd"])
                    tasks[row["task"]].append(row)
                except (ValueError, KeyError, TypeError) as error:
                    raise ValueError(f"Invalid metrics entry at line {number}") from error
    for task, rows in sorted(tasks.items()):
        def total(field, spec):
            values = [r[field] for r in rows if r[field] is not None]
            return format(sum(values), spec) if values else "-"
        yield (task, str(sum(r.get("passed") is not None for r in rows)),
               str(sum(r.get("passed") is False for r in rows)), total("seconds", ".2f"),
               total("tokens_in", ","), total("tokens_out", ","), total("usd", ".4f"))


def dashboard(root, progress, stages, html):
    sections = [
        ("Titanic / Phase 2", ("Stage", "Delivery", "Record"), list(stages)),
        ("Measured usage", ("Task", "Runs", "Failed", "Seconds", "Input", "Output", "USD"), list(totals(root))),
    ]
    note = "Only logged measurements are summed. A dash means unreported. Records alone do not prove completion."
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

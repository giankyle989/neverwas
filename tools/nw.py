"""Local project checks and Unity test entry point. Python 3.11+."""
import time
STARTED = time.perf_counter() if __name__ == "__main__" else None

import argparse
import os
from pathlib import Path
import re
import subprocess
import sys
import tempfile

import briefing
import delivery as milestones
import metrics
import modeling
import planning
import scenario
import vq
import worktrees

ROOT = Path(__file__).resolve().parents[1]
PLAN = "docs/planning/prototype-plan.md"
SHEET = "docs/templates/prototype-worksheet.md"
PROJECT = "NeverwasPrototype"


def backlog(text):
    tasks, exits = {}, {}
    stage = None
    for line in text.splitlines():
        if match := re.match(r"### M(\d+) · (.*)", line):
            stage = match[1]
        elif match := re.match(r"- \[([ xX])\] \*\*(\d+\.\d+)\*\* (.+)", line):
            mark, key, title = match.groups()
            if key in tasks or key.split(".")[0] != stage:
                raise ValueError(f"Duplicate or misplaced task {key}")
            tasks[key] = (mark.lower() == "x", title)
        elif line.startswith("**Exit** ") and stage is not None:
            exits[stage] = line.removeprefix("**Exit** ")
        elif re.match(r"- \[.\] \*\*\d", line):
            raise ValueError(f"Malformed task: {line}")
    for stage in map(str, range(9)):
        if not exits.get(stage) or not any(k.startswith(stage + ".") for k in tasks):
            raise ValueError(f"Missing tasks or exit check for M{stage}")
    return tasks, exits


def report(text, key=None):
    tasks, exits = backlog(text)
    pending = [k for k in tasks if not tasks[k][0]]
    print(f"{len(tasks) - len(pending)}/{len(tasks)} numbered tasks complete")
    if key is None:
        if not pending:
            print("All tasks checked. Review the milestone evidence and decision.")
            return
        key = pending[0]
    if key not in tasks:
        raise ValueError(f"Unknown task {key}. Use a number such as 0.1.")
    done, title = tasks[key]
    stage = key.split(".")[0]
    print(f"M{stage} / {key} [{'x' if done else ' '}] {title}")
    print(f"Milestone exit: {exits[stage]}")


def worktree_command(action, key):
    if action == "list":
        if key is not None:
            raise ValueError("Use worktree list without a task key.")
        print(worktrees.listing(worktrees.primary(ROOT)))
        return
    if not key:
        raise ValueError("Supply the task ID or brief slug.")
    if key in vq.SLUGS.values():
        raise ValueError("Use vq prepare for VQ3–6. VQ2 stays in its existing checkout.")
    if key not in backlog((ROOT / PLAN).read_text(encoding="utf-8"))[0]:
        planning.check_slug(key)
    if action == "prepare":
        path = worktrees.prepare(ROOT, key)
        print(f"Prepared {path} on {worktrees.branch_name(key)}")
    else:
        branch = worktrees.validate(ROOT, worktrees.primary(ROOT), key)
        print(f"Verified {ROOT} on {branch}")


def check_plan_tree(key, owner):
    if key in vq.SLUGS.values() and key != vq.SLUGS[2]:
        return vq.check_plan(ROOT, key, owner)
    if owner:
        raise ValueError("--vq-owner applies only to VQ3–6 study plans.")
    main = worktrees.primary(ROOT)
    if ROOT == main:
        # A resume only reports the existing path. Never create a primary record here.
        record = Path("docs/tasks") / f"{key}.md"
        if (ROOT / record).is_file():
            return f"Resume {record.as_posix()}. Existing record unchanged."
        raise ValueError(f"New task requires a worktree. Run python tools/nw.py worktree prepare {key}")
    if key == vq.SLUGS[2]:
        raise ValueError("VQ2 stays in its existing checkout.")
    worktrees.validate(ROOT, main, key)


def plan(text, args):
    delivery, extras = modeling.scope(args.model, args.delivery, args.stage)
    exit_check = ""
    if args.brief is not None:
        if not args.brief.strip() or not args.area:
            raise ValueError("A free-form plan needs a nonempty --brief and --area.")
        if args.save is not None:
            planning.check_slug(args.save)
        key, objective = args.save, args.brief.strip()
        groups = scenario.scope(None, args.area, args.scenario)
    else:
        if isinstance(args.save, str):
            raise ValueError("Use plan <id> --save for a numbered task. Slugs require --brief.")
        tasks, exits = backlog(text)
        key = args.id
        if key is None:
            if args.save:
                raise ValueError("Use --brief with --area and --save SLUG, or specify an archived task ID.")
            current = briefing.active_task(ROOT)
            if current:
                return f"{current[0]} | docs/tasks/{current[1]}.md"
            return "See docs/planning/roadmap.md for current work."
        if key not in tasks:
            raise ValueError(f"Unknown task {key}. Use a number such as 0.1.")
        objective = tasks[key][1]
        groups = scenario.scope(key, args.area, args.scenario)
        exit_check = exits[key.split(".")[0]]
    proposal = planning.draft(objective, key=key if args.brief is None else None,
                              area=args.area, small=args.small, model=args.model, groups=groups,
                              delivery=delivery, extras=extras, exit_check=exit_check, scope=args.scope,
                              risk=args.risk, concurrency=args.concurrency, diagnosis=args.diagnosis)
    if groups:
        proposal += "\n" + "\n".join(scenario.plan_lines(groups))
    if args.model is not None:
        proposal += "\n" + "\n".join(modeling.plan_lines(ROOT, delivery, extras))
    if args.save is None:
        return proposal
    resume = check_plan_tree(key, args.vq_owner)
    if resume:
        return resume
    return planning.save_record(ROOT, key, objective, proposal, delivery=delivery, extras=extras,
                                groups=groups, trivial=args.scope == "trivial")


def local_links(doc, cache=None):
    if cache is None:
        cache = {}
    text = doc.read_text(encoding="utf-8")
    for link in re.findall(r"\]\(([^)\n]+)\)", text):
        if re.match(r"[a-z]+:", link):
            continue
        path, _, anchor = link.partition("#")
        target = doc.parent / path if path else doc
        if not target.is_file():
            raise ValueError(f"Broken link in {doc.name}: {link}")
        if anchor:
            key = os.path.normcase(os.path.abspath(target))
            if key not in cache:
                headings = re.findall(r"^#+ (.+)$", target.read_text(encoding="utf-8"), re.M)
                cache[key] = {re.sub(r"[^\w -]", "", h.lower()).replace(" ", "-") for h in headings}
            if anchor not in cache[key]:
                raise ValueError(f"Missing heading in {doc.name}: {link}")


def validate(root, *, model=None, scenario_task=None):
    import tomllib
    import boundary

    plan = (root / PLAN).read_text(encoding="utf-8")
    tasks, _ = backlog(plan)
    modeling.check_procedure(root)
    sheet = (root / SHEET).read_text(encoding="utf-8")
    scenario.check_procedure(root, sheet)
    planning.check_records(root, tasks, model=model, scenario_task=scenario_task)
    cases = re.findall(r"^\| (T\d+) \|", plan, re.M)
    if not cases or len(cases) != len(set(cases)) or cases != re.findall(r"^\| (T\d+) \|", sheet, re.M):
        raise ValueError("Check the verification IDs and order in the plan and worksheet")
    skills = list((root / ".agents/skills").glob("*/SKILL.md"))
    agents = list((root / ".codex/agents").glob("*.toml"))
    if not skills or not agents:
        raise ValueError("Missing project skills or agents")
    for file in skills:
        header = file.read_text(encoding="utf-8").split("---", 2)
        if len(header) != 3 or header[0] or not header[2].strip():
            raise ValueError(f"Invalid skill structure: {file}")
        fields = dict(re.findall(r"^(name|description): (.+)$", header[1], re.M))
        if fields.get("name") != file.parent.name or not fields.get("description", "").strip():
            raise ValueError(f"Invalid skill metadata: {file}")
    for file in agents:
        data = tomllib.loads(file.read_text(encoding="utf-8"))
        if data.get("name") != file.stem or not all(
            isinstance(data.get(k), str) and data[k].strip()
            for k in ("description", "developer_instructions")
        ):
            raise ValueError(f"Invalid agent metadata: {file}")
    planning.check_profiles(tasks, {f.stem for f in agents}, {f.parent.name for f in skills})
    docs = [*root.glob("*.md"), *(root / "docs").rglob("*.md"), *skills]
    headings = {}  # This validation only. Edits must be visible to the next check.
    for doc in docs:
        local_links(doc, headings)
    print(f"Checked {len(tasks)} tasks, {len(cases)} QA cases, {len(docs)} documents, "
          f"{len(skills)} skills and {len(agents)} agent definitions.")
    if model is not None:
        print(f"Checked model evidence entries for {model}. Visual quality requires independent review.")
    if scenario_task is not None:
        print(f"Checked scenario evidence entries for {scenario_task}. Confirm the results independently.")
    project = root / PROJECT
    print(boundary.check_simulation(project))
    if not project.exists():
        if tasks.get("1.1", (False,))[0]:
            raise ValueError("Task 1.1 marked done but Unity project is missing")
        print("Pre-Unity phase. No Unity checks ran.")
        return
    for rel in ("Assets", "ProjectSettings/ProjectVersion.txt", "Packages/manifest.json"):
        if not (project / rel).exists():
            raise ValueError(f"Incomplete project: missing {rel}")
    assets = project / "Assets/Neverwas"
    if not (assets / "Scenes/LetterRoom.unity").is_file():
        raise ValueError("LetterRoom.unity entry scene is missing")
    if assets.exists() != assets.with_suffix(".meta").exists():
        raise ValueError("Check Assets/Neverwas and its folder metadata")
    for path in assets.rglob("*"):
        if any(part.startswith(".") or part.endswith("~") for part in path.relative_to(assets).parts):
            continue
        pair = path.with_suffix("") if path.suffix == ".meta" else Path(str(path) + ".meta")
        if not pair.exists():
            raise ValueError(f"Missing asset or metadata: {pair}")
    print("Unity layout checked. Run the relevant editor tests separately.")


def check_results(path):
    suite = milestones.parse_report(path)
    if suite.tag != "test-run" or suite.get("result") != "Passed" or int(suite.get("passed", "0")) < 1:
        raise ValueError(f"No successful test run: {path}")
    if any(int(suite.get(key, "0")) for key in ("failed", "inconclusive", "skipped")):
        raise ValueError(f"Tests failed or incomplete: {path}")
    print(f"{suite.get('passed')} tests passed. {path}")


def unity(root, mode):
    project = root / PROJECT
    version_file = project / "ProjectSettings/ProjectVersion.txt"
    if not version_file.is_file():
        raise ValueError("Unity project unavailable. Project creation belongs to M1.")
    version = re.search(r"^m_EditorVersion: (\S+)", version_file.read_text(encoding="utf-8"), re.M)
    if not version:
        raise ValueError("Cannot identify the project's editor version")
    default = Path("C:/Program Files/Unity/Hub/Editor") / version[1] / "Editor/Unity.exe"
    editor = Path(os.getenv("UNITY_EDITOR", str(default)))
    if not editor.is_file():
        raise ValueError(f"Set UNITY_EDITOR to the executable for {version[1]}")
    if (project / "Temp/UnityLockfile").exists():
        raise ValueError("Project appears open. Use its Test Runner or close it first.")
    base = root / "Artifacts"
    base.mkdir(exist_ok=True)
    out = Path(tempfile.mkdtemp(prefix=mode + "-", dir=base))
    results = out / "results.xml"
    print(f"Unity output: {out}", flush=True)
    subprocess.run([str(editor), "-batchmode", "-projectPath", str(project),
                    "-runTests", "-testPlatform", mode + "mode", "-testResults",
                    str(results), "-logFile", str(out / "editor.log")], check=True)
    check_results(results)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--track", metavar="TASK", help="Log elapsed seconds and result locally for this command.")
    commands = parser.add_subparsers(dest="action", required=True)
    vq.configure(commands)
    auto = commands.add_parser("autonomy", help="Run bounded jobs from an approved local objective.",
                               allow_abbrev=False)
    auto.add_argument("operation", choices=("start", "step", "status", "pause", "resume", "stop", "events",
                                             "worker", "bundle", "analyze", "reconcile", "build-manifest", "build-verify"))
    auto.add_argument("target", help="Objective file for start, revision for build commands, otherwise run ID")
    auto.add_argument("--build", help="Builds subfolder ending in the revision for build commands")
    auto.add_argument("--digest", help="Pinned build-manifest SHA-256 for build-verify")
    auto.add_argument("--allow-agent", action="store_true",
                      help="Permit tool-free OpenAI API drafts, billed separately, within max_agent_calls")
    auto.add_argument("--concurrency", type=int, choices=range(1, 9), help="Maximum jobs in one step")
    auto.add_argument("--detach", action="store_true", help="Launch worker in the background")
    auto.add_argument("--job", help="Uncertain job to reconcile")
    auto.add_argument("--attempt", type=int, help="Uncertain attempt number")
    auto.add_argument("--confirm-exit", action="store_true", help="Confirm adapter and descendants exited")
    auto.add_argument("--evidence", help="Describe how exit was verified for reconciliation")
    tree = commands.add_parser("worktree", help="List, prepare or verify a linked task checkout.")
    tree.add_argument("operation", choices=("list", "prepare", "verify"))
    tree.add_argument("key", nargs="?", help="Backlog ID or brief slug")
    doctor = commands.add_parser("doctor", help="Check tools without launching any editor.")
    doctor.add_argument("--require", action="append", default=[], choices=("unity", "blender", "uvx"))
    context = commands.add_parser("context", help="Print a bounded task brief without replaying history.")
    context.add_argument("task")
    context.add_argument("--role", help="Show a single matching assignment from Plan.")
    context.add_argument("--wave", type=int, help="Disambiguate a repeated role.")
    context.add_argument("--budget", type=int, default=400, help="Soft word budget (100-1000).")
    status = commands.add_parser("status")
    status.add_argument("--task", help="Include this task's recorded state instead of the project pointer.")
    status.add_argument("--phase", choices=("1", "2", "all"), help="Inspect an archived prototype.")
    board = commands.add_parser("dashboard", help="Show active work and measured local usage.")
    board.add_argument("--html", action="store_true", help="Write a private snapshot under Artifacts.")
    usage = commands.add_parser("usage", help="Add a measured usage increment under Local/harness.")
    usage.add_argument("task")
    usage.add_argument("--tokens-in", type=int)
    usage.add_argument("--tokens-out", type=int)
    usage.add_argument("--seconds", type=float)
    usage.add_argument("--usd", type=float)
    metrics.configure(usage, board)
    handoff = commands.add_parser("handoff", help="Check Titanic evidence and print a fresh brief. Never dispatches.")
    handoff.add_argument("milestone", type=int)
    handoff.add_argument("revision", help="Revision prefix for the development build and both test reports, e.g. m1c.")
    handoff.add_argument("--build", help="Titanic build folder under Builds containing the revision.")
    handoff.add_argument("--reviewed", action="store_true", help="Independent review and revision match confirmed.")
    handoff.add_argument("--released", action="store_true", help="All writers and editors have released the checkout.")
    handoff.add_argument("--no-successor", action="store_true", help="Checked session metadata for duplicates.")
    frames = commands.add_parser("visual", help="Compare Windows PNG captures or two matched folders.")
    frames.add_argument("baseline", type=Path)
    frames.add_argument("candidate", type=Path)
    frames.add_argument("--tolerance", type=int, default=0, help="Maximum channel difference per pixel.")
    frames.add_argument("--max-percent", type=float, default=0, help="Allowed percentage of changed pixels.")
    check = commands.add_parser("check")
    check.add_argument("--model", metavar="TASK", help="Require complete model evidence in a task ID or slug.")
    check.add_argument("--scenario", metavar="TASK", help="Require complete scenario evidence in a task ID or slug.")
    commands.add_parser("task").add_argument("id")
    planner = commands.add_parser("plan", help="Preview or save a task plan")
    target = planner.add_mutually_exclusive_group()
    target.add_argument("id", nargs="?", help="Explicit archived task ID. Omit for current work.")
    target.add_argument("--brief", help="Describe unnumbered work. Also specify --area.")
    planner.add_argument("--area", choices=planning.TEAMS)
    planner.add_argument("--model", choices=planning.MODEL_SKILLS,
                         help="Select a new model or refinement workflow with --area blender.")
    planner.add_argument("--scenario", action="append", metavar="CHECKPOINT",
                         help="Select scenario reviews G01-G08 (default G01-G06), layout G04 or rehearsal G06. Repeat as needed.")
    planner.add_argument("--delivery", choices=modeling.REQUIRED, help="Model scope. Defaults to source for create or refinement for refine.")
    planner.add_argument("--stage", action="append", default=[], metavar="ID",
                         help="Additional or affected modeling stage 01-15. Repeat as needed.")
    size = planner.add_mutually_exclusive_group()
    size.add_argument("--small", action="store_true", help="Use two focused specialists")
    size.add_argument("--scope", choices=("trivial", "isolated"), help="Reduce staffing for eligible low-risk briefs.")
    size.add_argument("--risk", choices=planning.RISKS, help="Staff eligible ordinary briefs by risk.")
    planner.add_argument("--concurrency", type=int, choices=(1, 2, 3), help="Limit parallel jobs without dropping work.")
    planner.add_argument("--diagnosis", choices=planning.DIAGNOSES, help="Route a reproduced 05/06 model repair.")
    planner.add_argument("--save", nargs="?", const=True, metavar="SLUG",
                         help="Create or resume a task record. Supply a slug only with --brief.")
    planner.add_argument("--vq-owner", help="Lead chat UUID for saving an assigned VQ3–6 study plan.")
    commands.add_parser("test").add_argument("mode", choices=("edit", "play"))
    args = parser.parse_args()
    if args.action == "usage" and args.track:
        parser.error("Use usage or --track separately to avoid double counting.")
    metrics.timed(ROOT, args.track, args.action, lambda: execute(args), start=STARTED)


def execute(args):
    if args.action == "autonomy":
        from autonomy import cli

        return cli.run(ROOT, args)
    if args.action == "doctor":
        return briefing.doctor(ROOT, args.require)
    if args.action == "context":
        return briefing.brief(ROOT, args.task, role=args.role, wave=args.wave, budget=args.budget)
    if args.action == "worktree":
        return worktree_command(args.operation, args.key)
    if args.action == "vq":
        return vq.run(ROOT, args)
    if args.action == "usage":
        return metrics.record_usage(ROOT, args)
    if args.action == "visual":
        import visual

        return visual.compare(args.baseline, args.candidate, args.tolerance, args.max_percent)
    if args.action == "handoff":
        print(milestones.handoff(ROOT, args.milestone, args.revision, reviewed=args.reviewed,
                                 released=args.released, no_successor=args.no_successor, build_name=args.build))
        return
    if args.action == "dashboard":
        current = briefing.active_task(ROOT)
        progress = current[0] if current else "See docs/planning/roadmap.md for current work."
        return metrics.dashboard(ROOT, progress, args.html, args=args)
    if args.action == "status":
        if args.task:
            briefing.brief(ROOT, args.task, compact=True)
        elif not args.phase:
            briefing.active(ROOT)
        if args.phase in ("1", "all"):
            print("Archive / What we owe")
            report((ROOT / PLAN).read_text(encoding="utf-8"))
        if args.phase in ("2", "all"):
            print("Archive / Titanic")
            for row in milestones.status(ROOT):
                print(" | ".join(row))
        return
    if args.action == "check":
        validate(ROOT, model=args.model, scenario_task=args.scenario)
    elif args.action == "plan":
        print(plan((ROOT / PLAN).read_text(encoding="utf-8"), args))
    elif args.action == "test":
        unity(ROOT, args.mode)
    else:
        report((ROOT / PLAN).read_text(encoding="utf-8"), getattr(args, "id", None))


if __name__ == "__main__":
    try:
        main()
    except (ValueError, OSError, subprocess.SubprocessError) as error:
        sys.exit(f"ERROR: {error}")

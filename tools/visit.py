"""Prepare local facilitator sheets and launch a single visit on a fresh profile."""
import argparse
import hashlib
import os
from pathlib import Path
import re
import subprocess
import uuid
import zipfile

ROOT = Path(__file__).resolve().parents[1]


def sheets(root):
    protocol = (root / "docs/playtesting/sessions.md").read_text(encoding="utf-8")
    worksheet = (root / "docs/templates/prototype-worksheet.md").read_text(encoding="utf-8")
    log = protocol[protocol.index("## During play"):protocol.index("After play ask")]
    questions = worksheet[worksheet.index("### Ask after play"):worksheet.index("## 6.")]
    return log + questions


def prepare(root, build, revision):
    archive = root / "Builds" / f"NEVERWAS-{build}-win64.zip"
    with archive.open("rb") as source:
        digest = hashlib.file_digest(source, "sha256").hexdigest()
        with zipfile.ZipFile(source) as player:
            runtime = player.read("Neverwas_Data/Managed/Neverwas.Runtime.dll")
            if "NEVERWAS_VISIT".encode("utf-16-le") not in runtime or player.testzip():
                raise ValueError("Invalid archive or player lacks visit isolation")
            if player.read("Readme.txt").splitlines()[0].split(b"/")[-1].strip() != build.encode():
                raise ValueError("Version in archive does not match the requested build")
    notes = root / "Local/Playtests" / build
    template = sheets(root)
    visits = [f"B{i}-first" for i in range(1, 5)] if revision else [
        "A1-first", "A2-first", "A3-first", "A4-first", "return-1", "return-2"]
    notes.mkdir(parents=True, exist_ok=False)
    (notes / "archive.sha256").write_text(digest, encoding="ascii")
    for visit in visits:
        header = f"# {visit} · {build}\n\nArchive SHA-256 `{digest}`\n\n"
        if visit.startswith("return"):
            header += "Record original anonymous code and interval. No recap. Note the first person and fact recovered unaided.\n\n"
        (notes / f"{visit}.md").write_text(header + template, encoding="utf-8")
    decision = (root / "docs/templates/prototype-worksheet.md").read_text(encoding="utf-8")
    decision = decision.replace("](../planning/", "](../../../docs/planning/")
    for cohort in (["fresh"] if revision else ["fresh", "returns"]):
        (notes / f"compare-{cohort}.md").write_text(decision[decision.index("## 6."):], encoding="utf-8")
    return notes


def launch(root, build, visit):
    notes = root / "Local/Playtests" / build
    session = uuid.uuid4().hex
    env = {**os.environ, "NEVERWAS_VISIT": session}
    args = []
    if visit is None:
        run = root / "Artifacts" / f"qa-{build}-{session}"
        folder = run / "player"
        env["NEVERWAS_TIMING"] = "1"
        args = ["-screen-width", "1920", "-screen-height", "1080", "-screen-fullscreen", "1",
                "-logFile", str(run / "player.log")]
    else:
        if not re.fullmatch(r"[AB][1-4]-first|return-[12]", visit) or not (notes / f"{visit}.md").is_file():
            raise ValueError("No prepared visit for this build")
        folder = notes / visit
        env.pop("NEVERWAS_TIMING", None)
    archive = root / "Builds" / f"NEVERWAS-{build}-win64.zip"
    with archive.open("rb") as source:
        if hashlib.file_digest(source, "sha256").hexdigest() != (notes / "archive.sha256").read_text():
            raise ValueError("Archive changed since preparation")
        if visit is None:
            run.mkdir(parents=True, exist_ok=False)
            print(f"Technical QA log in {run}", flush=True)
        else:
            if folder.exists():
                raise FileExistsError(folder)
            with (notes / f"{visit}.profile").open("x", encoding="ascii") as marker:
                marker.write(session)
        folder.mkdir(exist_ok=False)
        with zipfile.ZipFile(source) as player:
            player.extractall(folder)
    return subprocess.run([str(folder / "Neverwas.exe"), *args], cwd=folder, check=True, env=env)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("build")
    action = parser.add_mutually_exclusive_group(required=True)
    action.add_argument("--prepare", choices=["original", "revision"])
    action.add_argument("--launch", metavar="VISIT")
    action.add_argument("--qa", action="store_true", help="Fresh technical run with frame timings, no visit slot")
    args = parser.parse_args()
    if not re.fullmatch(r"\d+\.\d+\.\d+", args.build):
        parser.error("Use the numbered version of the packaged player")
    if args.prepare:
        print(prepare(ROOT, args.build, args.prepare == "revision"))
    else:
        launch(ROOT, args.build, args.launch)

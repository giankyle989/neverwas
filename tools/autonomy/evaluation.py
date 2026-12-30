"""Bind approved inputs and independently replay the exact text acceptance rules."""
from graphlib import TopologicalSorter
from hashlib import sha256
import json
import os
from pathlib import Path
import re
import stat
import subprocess

from .runtime import MAX_BYTES
from .state import StateError, _link


def digest(value):
    return sha256(json.dumps(value, sort_keys=True, separators=(",", ":"), allow_nan=False).encode()).hexdigest()


def _revision(root):
    if not (root / ".git").exists():
        return "unversioned"
    try:
        return subprocess.check_output(["git", "rev-parse", "--verify", "HEAD"], cwd=root,
                                       creationflags=getattr(subprocess, "CREATE_NO_WINDOW", 0),
                                       stderr=subprocess.DEVNULL, timeout=5).decode("ascii").strip()
    except (OSError, subprocess.SubprocessError) as exc:
        raise StateError("source revision unavailable") from exc


def _read_source(path, info, remaining):
    if not stat.S_ISREG(info.st_mode) or info.st_size > remaining:
        raise StateError("invalid or oversized source snapshot")
    with open(path, "rb") as source:
        data = source.read(info.st_size + 1)
    if len(data) != info.st_size:
        raise StateError("source size changed during verification")
    return data


def _local_links(folder, data):
    # Match nw.local_links using the Markdown already read for the check.
    for match in re.finditer(rb"\]\(([^)\r\n]+)\)", data):
        link = match[1]
        if re.match(rb"[a-z]+:", link):
            continue
        raw, _, anchor = link.partition(b"#")
        if not raw:
            continue
        if len(raw) > 4096 or raw.startswith((b"/", b"\\")) or b":" in raw or b"\0" in raw:
            raise StateError("unsafe local link")
        parent = Path(folder)
        parts = Path(raw.decode("utf-8")).parts
        while parts and parts[0] == ".." and parent.parts:
            parent, parts = parent.parent, parts[1:]
        # Only leading .. components may ascend. A later one could hide a redirect.
        if not parts or any(part.endswith((" ", ".")) for part in parts):
            raise StateError("unsafe local link")
        yield parent.joinpath(*parts).as_posix(), bool(anchor)


def _linked_file(root, path):
    # Check every component before descending, including Windows junctions.
    target = root
    for part in Path(path).parts:
        target /= part
        try:
            info = target.lstat()
        except (FileNotFoundError, NotADirectoryError):
            return None
        if stat.S_ISLNK(info.st_mode) or _link(info):
            raise StateError("redirected source input")
    return info if stat.S_ISREG(info.st_mode) else None


def _inputs(root, scopes):
    """One bounded walk. Hash validation text, record asset layout, skip binary contents."""
    tools, files, links = {}, {}, {}
    check = "check" in scopes
    tasks = {"docs/tasks/" + s.split("/")[1] + ".md" for s in scopes if s.startswith("context/")}
    remaining = 32 * 1024 * 1024
    entries = 8192
    folders = [""]
    while folders:
        folder = folders.pop()
        with os.scandir(root / folder) as items:
            for item in items:
                entries -= 1
                if entries < 0:
                    raise StateError("source snapshot exceeds entry limit")
                name = item.name
                path = f"{folder}/{name}" if folder else name
                if not folder and name != "tools" and not (tasks and name == "docs") and not (check and (
                        name in ("docs", ".agents", ".codex", "NeverwasPrototype") or name.lower().endswith(".md"))):
                    continue
                if not check and folder.startswith("docs") and path != "docs/tasks" and path not in tasks:
                    continue
                if folder == "NeverwasPrototype" and name not in ("Assets", "Packages", "ProjectSettings"):
                    continue
                if folder == "NeverwasPrototype/Assets" and name not in ("Neverwas", "Neverwas.meta"):
                    continue
                if name == "__pycache__":
                    continue
                info = item.stat(follow_symlinks=False)
                if stat.S_ISLNK(info.st_mode) or _link(info):
                    raise StateError("redirected source input")
                if stat.S_ISDIR(info.st_mode):
                    folders.append(path)
                    if path.startswith("NeverwasPrototype"):
                        files[path] = "directory"
                    continue
                if path.startswith("tools/"):
                    if not name.endswith(".py") or name.startswith("test_"):
                        continue
                    target = tools
                elif path.lower().endswith((".md", ".toml", ".asmdef", ".asmref", ".cs")) or path in (
                        "NeverwasPrototype/Packages/manifest.json", "NeverwasPrototype/ProjectSettings/ProjectVersion.txt"):
                    target = files
                else:
                    files[path] = "file"
                    continue
                data = _read_source(item.path, info, remaining)
                target[path] = sha256(data).hexdigest()
                remaining -= len(data)
                if check and name.lower().endswith(".md") and (
                        not folder or path.startswith("docs/") or
                        (folder.startswith(".agents/skills/") and name == "SKILL.md")):
                    for link, anchored in _local_links(folder, data):
                        entries -= 1
                        if entries < 0:
                            raise StateError("source snapshot exceeds entry limit")
                        links[link] = anchored or links.get(link, False)
    for path, anchored in links.items():
        if path in tools or (path in files and (not anchored or files[path] != "file")):
            continue
        entries -= len(Path(path).parts)
        if entries < 0:
            raise StateError("source snapshot exceeds entry limit")
        info = _linked_file(root, path)
        if info is None:
            continue
        if anchored:
            data = _read_source(root / path, info, remaining)
            files[path] = sha256(data).hexdigest()
            remaining -= len(data)
        else:
            files[path] = "file"
    return digest(tools), files


def _scope(job):
    return job["kind"] if job["kind"] != "context" else "context/" + job["task"]


def approval(root, objective):
    revision = _revision(root)
    scopes = {_scope(job) for job in objective["jobs"]}
    tools, files = _inputs(root, scopes)
    sources = {}
    for scope in scopes:
        extra = None
        if scope == "check":
            extra = files
        elif scope.startswith("context/"):
            path = "docs/tasks/" + scope.split("/")[1] + ".md"
            extra = files.get(path)
        sources[scope] = {"revision": revision, "inputs": digest([tools, extra])}
    return {"objective": digest(objective), "sources": sources}


class Rejected(ValueError):
    """A fixed diagnostic with no model output or private fragments."""


def evaluate(approved, job, token, attempt, deps, text):
    if (not isinstance(text, str) or not text.strip() or "\0" in text or len(text.encode()) > MAX_BYTES):
        raise Rejected("invalid output")
    if any(fragment not in text for fragment in job.get("requires", [])):
        raise Rejected("required text missing")
    if any(fragment in text for fragment in job.get("forbids", [])):
        raise Rejected("forbidden text present")
    manifest = {"objective": approved["objective"], "source": approved["sources"][_scope(job)],
                "job": job["id"], "token": token, "attempt": attempt,
                "deps": {key: deps[key] for key in job.get("deps", [])},
                "output": sha256(text.encode()).hexdigest()}
    return {"text": text, "manifest": manifest}


def verify(root, record):
    """Derive the trusted view in dependency order without rewriting historical rows."""
    current = approval(root, record["objective"])
    receipts = record["receipts"]
    saved = receipts.get(None)
    if not isinstance(saved, dict) or not isinstance(saved.get("sources"), dict):
        saved = {"sources": {}}
    jobs = {j["id"]: j for j in record["jobs"]}
    graph = {key: j["spec"].get("deps", []) for key, j in jobs.items()}
    verified = {}
    stale = set()
    for key in TopologicalSorter(graph).static_order():
        job = jobs[key]
        spec = job["spec"]
        scope = _scope(spec)
        if (saved.get("objective") != current["objective"] or
                saved["sources"].get(scope) != current["sources"][scope]):
            stale.add(key)
        if job["status"] != "succeeded":
            continue
        try:
            expected = evaluate(current, spec, job["token"], job["attempts"], verified, job["result"]["text"])
            proof = digest(expected["manifest"])
            if (key not in stale and job["result"].keys() == expected.keys() and
                    digest(job["result"]["manifest"]) == proof and
                    receipts.get(key) == {"token": job["token"], "evaluation": proof}):
                verified[key] = proof
                continue
        except (ValueError, KeyError, TypeError):
            pass
        stale.add(key)
        job["status"] = "blocked"
    return current, verified, stale

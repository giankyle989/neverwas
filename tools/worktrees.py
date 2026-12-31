"""Discover and prepare isolated task worktrees from committed main."""
import os
from pathlib import Path
import re
import subprocess

import planning


def _git(root, *args):
    for name in ("GIT_DIR", "GIT_WORK_TREE", "GIT_COMMON_DIR", "GIT_INDEX_FILE",
                 "GIT_OBJECT_DIRECTORY", "GIT_NAMESPACE"):
        if name in os.environ:
            raise ValueError(f"Unset {name} before running worktree commands.")
    try:
        result = subprocess.run(["git", *args], cwd=root, capture_output=True,
                                encoding="utf-8", stdin=subprocess.DEVNULL)
    except OSError as error:
        raise ValueError(f"Cannot run Git in {root}: {error}") from error
    if result.returncode:
        raise ValueError(f"Git {args[0]} failed in {root}: {result.stderr.strip()}")
    return result.stdout.removesuffix("\n")


def primary(root):
    """Require a checkout root with a conventional primary .git directory."""
    root = Path(root).resolve()
    top, common = _git(root, "rev-parse", "--path-format=absolute", "--show-toplevel",
                       "--git-common-dir").splitlines()
    common = Path(common).resolve()
    if Path(top).resolve() != root or common.name != ".git" or not common.is_dir():
        raise ValueError(f"Expected a Git worktree root at {root}.")
    return common.parent


def listing(main):
    return _git(main, "worktree", "list")


def _worktrees(main):
    # NUL-delimited porcelain preserves spaces and non-ASCII path names.
    listing = _git(main, "worktree", "list", "--porcelain", "-z")
    for record in listing.rstrip("\0").split("\0\0"):
        fields = record.split("\0")
        if not fields[0].startswith("worktree "):
            raise ValueError("Cannot identify registered Git worktrees.")
        yield Path(fields[0].removeprefix("worktree ")), fields[1:]


def _target(main, slug, namespace):
    if namespace not in ("task", "vq"):
        raise ValueError("Expected task or vq branch namespace.")
    if not isinstance(slug, str) or not re.fullmatch(r"[0-9]+\.[0-9]+", slug):
        planning.check_slug(slug)
    return main.with_name(f"{main.name}-{slug}"), branch_name(slug, namespace)


def branch_name(slug, namespace="task"):
    if namespace == "vq":
        return f"vq/{slug}"
    if "." in slug:
        return f"feat/{slug}"
    kind, _, description = slug.partition("-")
    if description and kind in {"feat", "fix", "docs", "test", "refactor", "perf",
                                "build", "ci", "style", "chore"}:
        return f"{kind}/{description}"
    return f"chore/{slug}"


def validate(root, main, slug, *, namespace="task"):
    """Check both Git's registration and the checkout that will run the command."""
    main, root = Path(main).resolve(), Path(root).resolve()
    target, branch = _target(main, slug, namespace)
    if root != target or primary(root) != main:
        raise ValueError(f"Run this task from the linked worktree at {target} on branch {branch}.")
    head = _git(root, "symbolic-ref", "HEAD")
    # Resume existing assignments without renaming another owner's branch.
    if namespace == "task" and head == f"refs/heads/task/{slug}":
        branch = f"task/{slug}"
    ref = f"refs/heads/{branch}"
    matches = [path for path, fields in _worktrees(main) if f"branch {ref}" in fields]
    if matches != [root] or head != ref:
        raise ValueError(f"Expected a unique registered worktree at {target} on branch {branch}.")
    return branch


def prepare(main, slug, *, namespace="task"):
    """Create a new branch from the committed primary HEAD, preserving local edits."""
    main = Path(main).resolve()
    target, branch = _target(main, slug, namespace)
    if primary(main) != main or _git(main, "symbolic-ref", "HEAD") != "refs/heads/main":
        raise ValueError("Prepare tasks from the primary checkout on branch main.")
    record = f"docs/tasks/{slug}.md"
    if _git(main, "--no-optional-locks", "status", "--porcelain", "--untracked-files=all", "--", record):
        raise ValueError(f"Task record already in progress in the primary checkout: {record}")
    if os.path.lexists(target):
        raise ValueError(f"Worktree path already exists: {target}")
    for path, fields in _worktrees(main):
        if path == target or f"branch refs/heads/{branch}" in fields:
            raise ValueError(f"Worktree already registered for {target} or branch {branch}.")
    if namespace == "task":
        if "codex" in branch.split("/", 1)[1].split("-"):
            raise ValueError("Choose a task key without Codex attribution.")
        if _git(main, "for-each-ref", "--format=%(refname)", f"refs/heads/task/{slug}"):
            raise ValueError(f"Branch already exists: task/{slug}")
    if _git(main, "for-each-ref", "--format=%(refname)", f"refs/heads/{branch}"):
        raise ValueError(f"Branch already exists: {branch}")
    commit = _git(main, "rev-parse", "--verify", "HEAD^{commit}")
    _git(main, "worktree", "add", "-b", branch, str(target), commit)
    validate(target, main, slug, namespace=namespace)
    return target

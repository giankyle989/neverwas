"""Exercise project-wide worktree and plan commands against disposable Git repositories."""
from contextlib import redirect_stdout
import io
import os
from pathlib import Path
import subprocess
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch

import nw


def git(root, *args):
    return subprocess.run(["git", *args], cwd=root, check=True, capture_output=True,
                          text=True).stdout.strip()


def private_repo(test):
    # A caller's Git environment must never redirect a fixture write.
    env = {k: v for k, v in os.environ.items() if not k.startswith("GIT_")}
    env.update(GIT_CONFIG_GLOBAL=os.devnull, GIT_CONFIG_NOSYSTEM="1")
    test.enterContext(patch.dict(os.environ, env, clear=True))
    main = Path(test.enterContext(TemporaryDirectory())).resolve() / "primary repo"
    main.mkdir()
    git(main, "init", "-b", "main")
    for relative in (nw.PLAN, "docs/templates/task-record.md"):
        (main / relative).parent.mkdir(parents=True, exist_ok=True)
        (main / relative).write_bytes((nw.ROOT / relative).read_bytes())
    (main / "record").write_bytes(b"committed")
    git(main, "add", "record", "docs")
    git(main, "-c", "user.name=Fixture", "-c", "user.email=fixture@example.invalid",
        "commit", "-m", "fixture")
    return main


class TaskWorktreeTests(unittest.TestCase):
    def setUp(self):
        self.main = private_repo(self)
        self.brief = ("plan", "--brief", "Fix one link", "--area", "docs", "--small")

    def command(self, root, *args):
        with patch.object(nw, "ROOT", root), patch("sys.argv", ["nw.py", *args]), \
                redirect_stdout(io.StringIO()) as out:
            nw.main()
        return out.getvalue()

    def test_numbered_and_free_plans_save_only_in_their_own_checkout(self):
        for key, args, branch in (
            ("1.1", ("plan", "1.1"), "feat/1.1"),
            ("fix-link", self.brief, "fix/link"),
            ("plain", self.brief, "chore/plain"),
            ("docs-git-conventions", self.brief, "docs/git-conventions"),
        ):
            with self.subTest(key=key):
                save = (*args, "--save") if key == "1.1" else (*args, "--save", key)
                self.assertTrue(self.command(self.main, *args).strip())
                with self.assertRaisesRegex(ValueError, "worktree"):
                    self.command(self.main, *save)
                self.command(self.main, "worktree", "prepare", key)
                linked = self.main.with_name(f"primary repo-{key}")
                self.assertEqual(branch, git(linked, "branch", "--show-current"))
                self.assertIn(branch, self.command(self.main, "worktree", "list"))
                self.assertIn(branch, self.command(linked, "worktree", "verify", key))
                relative = f"docs/tasks/{key}.md"
                self.assertIn(f"Saved {relative}", self.command(linked, *save))
                self.assertIn(f"# Task {key}", (linked / relative).read_text(encoding="utf-8"))
                self.assertIn(f"Resume {relative}", self.command(linked, *save))
                self.assertFalse((self.main / relative).exists())
        self.assertEqual("", git(self.main, "status", "--porcelain"))

    def test_existing_task_branch_still_verifies_in_place(self):
        linked = self.main.with_name("primary repo-fix-link")
        git(self.main, "worktree", "add", "-b", "task/fix-link", str(linked), "HEAD")
        self.assertIn("task/fix-link", self.command(linked, "worktree", "verify", "fix-link"))
        self.assertIn("Saved docs/tasks/fix-link.md",
                      self.command(linked, *self.brief, "--save", "fix-link"))
        self.assertEqual("task/fix-link", git(linked, "branch", "--show-current"))
        with self.assertRaises(ValueError):
            self.command(self.main, "worktree", "prepare", "fix-link")
        self.assertEqual("", git(self.main, "branch", "--list", "fix/link"))

    def test_primary_can_resume_without_replacing_or_forking_active_work(self):
        record = self.main / "docs/tasks/fix-link.md"
        record.parent.mkdir()
        record.write_bytes(b"active draft")
        self.assertIn("Resume docs/tasks/fix-link.md",
                      self.command(self.main, *self.brief, "--save", "fix-link"))
        with self.assertRaisesRegex(ValueError, "fix-link"):
            self.command(self.main, "worktree", "prepare", "fix-link")
        self.assertEqual(b"active draft", record.read_bytes())
        self.assertFalse(self.main.with_name("primary repo-fix-link").exists())

    def test_wrong_key_branch_or_detached_head_cannot_save_or_verify(self):
        self.command(self.main, "worktree", "prepare", "fix-link")
        linked = self.main.with_name("primary repo-fix-link")
        for key, switch in (("another", ()), ("fix-link", ("-c", "other")), ("fix-link", ("--detach",))):
            if switch:
                git(linked, "switch", *switch)
            for args in (("worktree", "verify", key), (*self.brief, "--save", key)):
                with self.subTest(switch=switch, args=args), self.assertRaises(ValueError):
                    self.command(linked, *args)
        self.assertFalse((linked / "docs/tasks").exists())

    def test_invalid_and_reserved_keys_cannot_create_worktrees(self):
        for key in ("99.9", "../escape", "codex-fix-link", "fix-link-codex", *nw.vq.SLUGS.values()):
            with self.subTest(key=key), self.assertRaises(ValueError):
                self.command(self.main, "worktree", "prepare", key)
        self.assertEqual("main", git(self.main, "branch", "--format=%(refname:short)"))
        self.assertEqual([self.main], list(self.main.parent.iterdir()))

    def test_redirected_git_environment_cannot_prepare_or_save(self):
        self.command(self.main, "worktree", "prepare", "fix-link")
        linked = self.main.with_name("primary repo-fix-link")
        for name, target in (("GIT_DIR", self.main / ".git"), ("GIT_WORK_TREE", linked),
                             ("GIT_INDEX_FILE", self.main / ".git/index")):
            with self.subTest(name=name), patch.dict(os.environ, {name: str(target)}):
                with self.assertRaisesRegex(ValueError, name):
                    self.command(self.main, "worktree", "prepare", "another")
                with self.assertRaisesRegex(ValueError, name):
                    self.command(linked, *self.brief, "--save", "fix-link")
        self.assertFalse((linked / "docs/tasks").exists())
        self.assertFalse(self.main.with_name("primary repo-another").exists())

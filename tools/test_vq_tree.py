"""Exercise the VQ command parser and worktree rules in disposable Git repositories."""
import argparse
from contextlib import redirect_stdout
from hashlib import sha256
import io
import json
import unittest
from unittest.mock import patch
from uuid import uuid4

import vq
from test_worktrees import git, private_repo


class WorktreeTests(unittest.TestCase):
    def setUp(self):
        self.main = private_repo(self)
        self.wave = self.main.with_name("primary repo-bm-vq03-wave")
        self.station = self.main.with_name("primary repo-bm-vq04-station")
        self.master = self.main / vq.MASTER
        self.master.parent.mkdir(parents=True)
        self.master.write_bytes(b"approved")
        self.enterContext(patch.object(vq, "APPROVED", sha256(b"approved").hexdigest()))
        self.enterContext(patch.object(vq, "listener", return_value=None))
        self.shared = self.main / "Local/vq"
        self.owner, self.other = str(uuid4()), str(uuid4())
        self.parser = argparse.ArgumentParser()
        vq.configure(self.parser.add_subparsers())

    def command(self, root, action, number=None, owner=None):
        argv = ["vq", action]
        if number is not None:
            argv.append(str(number))
        if owner is not None:
            argv.extend(("--owner", owner))
        with redirect_stdout(io.StringIO()) as out:
            vq.run(root, self.parser.parse_args(argv))
        return out.getvalue()

    def test_prepare_uses_committed_main_and_preserves_unfinished_work(self):
        record = self.main / "record"
        record.write_bytes(b"staged")
        git(self.main, "add", "record")
        record.write_bytes(b"in progress")
        self.command(self.main, "prepare", 3)
        self.assertEqual("vq/bm-vq03-wave", git(self.wave, "branch", "--show-current"))
        self.assertEqual(git(self.main, "rev-parse", "main"), git(self.wave, "rev-parse", "HEAD"))
        self.assertEqual(b"committed", (self.wave / "record").read_bytes())
        self.assertFalse((self.wave / vq.MASTER).exists())
        self.assertFalse(list(self.shared.glob("*.json")))
        (self.wave / "record").write_bytes(b"private")
        with self.assertRaisesRegex(ValueError, "(?i)already"):
            self.command(self.main, "prepare", 3)
        self.assertEqual(b"private", (self.wave / "record").read_bytes())
        self.assertEqual("main", git(self.main, "branch", "--show-current"))
        self.assertEqual("staged", git(self.main, "show", ":record"))
        self.assertEqual(b"in progress", record.read_bytes())
        self.assertEqual(b"approved", self.master.read_bytes())

    def test_prepare_refuses_reserved_milestone_existing_directory_or_branch(self):
        self.wave.mkdir()
        git(self.main, "branch", "vq/bm-vq04-station")
        for number in (2, 3, 4):
            with self.subTest(number=number), self.assertRaises(ValueError):
                self.command(self.main, "prepare", number)
        self.assertFalse(list(self.wave.iterdir()))
        self.assertFalse(self.station.exists())
        listing = git(self.main, "worktree", "list", "--porcelain")
        self.assertEqual(1, sum(line.startswith("worktree ") for line in listing.splitlines()))

    def test_prepare_requires_primary_on_main_and_free_port(self):
        git(self.main, "switch", "-c", "unrelated")
        with self.assertRaisesRegex(ValueError, "main"):
            self.command(self.main, "prepare", 3)
        git(self.main, "switch", "main")
        with patch.object(vq, "listener", return_value=222), self.assertRaisesRegex(ValueError, "9877"):
            self.command(self.main, "prepare", 3)
        self.assertFalse(self.wave.exists())
        self.assertEqual("", git(self.main, "branch", "--list", "vq/*"))

    def test_primary_cannot_claim(self):
        with self.assertRaisesRegex(ValueError, "(?i)worktree"):
            self.command(self.main, "claim", 3, self.owner)
        self.assertFalse(list(self.shared.glob("*.json")))

    def test_commands_require_matching_worktree_and_current_branch(self):
        self.command(self.main, "prepare", 3)
        with self.assertRaisesRegex(ValueError, "(?i)primary"):
            self.command(self.wave, "prepare", 4)
        with self.assertRaisesRegex(ValueError, "(?i)worktree"):
            self.command(self.wave, "claim", 4, self.owner)
        self.command(self.wave, "claim", 3, self.owner)
        lease = self.shared / "bm-vq03-wave.json"
        before = lease.read_bytes()
        self.assertEqual(str(self.wave), json.loads(before)["worktree"])
        git(self.wave, "switch", "-c", "other")
        with self.assertRaisesRegex(ValueError, "(?i)branch"):
            self.command(self.wave, "release", 3, self.owner)
        self.assertEqual(before, lease.read_bytes())
        git(self.wave, "switch", "vq/bm-vq03-wave")
        self.command(self.wave, "release", 3, self.owner)
        git(self.wave, "switch", "other")
        with self.assertRaisesRegex(ValueError, "(?i)branch"):
            self.command(self.wave, "claim", 3, self.owner)
        self.assertFalse(lease.exists())

    def test_linked_copy_cannot_mask_changed_primary_master(self):
        self.command(self.main, "prepare", 3)
        copy = self.wave / vq.MASTER
        copy.parent.mkdir(parents=True, exist_ok=True)
        copy.write_bytes(b"approved")
        self.master.write_bytes(b"changed")
        with self.assertRaisesRegex(ValueError, "(?i)master|approved|hash"):
            self.command(self.wave, "claim", 3, self.owner)
        self.assertFalse(list(self.shared.glob("*.json")))

    def test_worktrees_share_owners_status_and_render_reservations(self):
        self.command(self.main, "prepare", 3)
        self.command(self.main, "prepare", 4)
        self.command(self.wave, "claim", 3, self.owner)
        with self.assertRaisesRegex(ValueError, "(?i)owner"):
            self.command(self.station, "claim", 4, self.owner)
        self.command(self.station, "claim", 4, self.other)
        self.command(self.wave, "render-lock", 3, self.owner)
        lock = self.shared / "render.json"
        self.assertEqual(self.owner, json.loads(lock.read_bytes())["owner"])
        for action in ("render-lock", "render-unlock"):
            with self.subTest(action=action), self.assertRaisesRegex(ValueError, "(?i)render"):
                self.command(self.station, action, 4, self.other)
        for root in (self.main, self.wave, self.station):
            status = self.command(root, "status")
            self.assertIn(self.owner, status)
            self.assertIn(self.other, status)
            self.assertRegex(status, "Render.*" + self.owner)
        self.command(self.wave, "render-unlock", 3, self.owner)
        self.command(self.station, "render-lock", 4, self.other)
        self.assertEqual(self.other, json.loads(lock.read_bytes())["owner"])
        for root in (self.wave, self.station):
            self.assertFalse(list((root / "Local/vq").glob("*.json")))

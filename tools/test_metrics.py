"""Usage and timing checks in disposable worktrees only."""
from contextlib import redirect_stdout
from io import StringIO
import json
import os
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

import metrics
import nw
from test_worktrees import git, private_repo


class Measurements(unittest.TestCase):
    def setUp(self):
        self.root = Path(self.enterContext(tempfile.TemporaryDirectory())).resolve()
        (self.root / nw.PLAN).parent.mkdir(parents=True)
        (self.root / nw.PLAN).write_bytes((nw.ROOT / nw.PLAN).read_bytes())
        self.enterContext(patch.object(nw.milestones, "status", return_value=[]))
        self.path = self.root / "Local/harness/metrics.jsonl"

    def cli(self, *args):
        with patch.object(nw, "ROOT", self.root), patch("sys.argv", ["nw.py", *args]), \
                redirect_stdout(StringIO()) as out:
            nw.main()
        return out.getvalue().strip()

    def test_command_time_does_not_extend_task_wall(self):
        with patch.object(metrics.time, "perf_counter", return_value=14):
            metrics.timed(self.root, "work", "check", lambda: None, start=10)
        self.cli("usage", "work", "--seconds", "12", "--wait-seconds", "2",
                 "--human-seconds", "3", "--usd", "5", "--outcome", "accepted")
        output = self.cli("dashboard")
        self.assertIn("work | 12.00 | 7.00 | 2.00 | 3.00 | 4.00", output)
        self.assertIn("check | 1 | 0 | 4.00", output)
        self.assertNotIn("16.00", output)
        self.assertIn("work | 1 | 1 | 1/1 | 0 | 5.0000 | 5.0000", output)

    def test_group_cost_includes_rework_and_unaccepted_spend(self):
        self.cli("usage", "one", "--agents", "3", "--tokens-in", "1000", "--tokens-out", "34",
                 "--cached-in", "900", "--model", "model-x", "--effort", "high",
                 "--usd", "3", "--category", "code", "--milestone", "m1", "--outcome", "rework")
        self.cli("usage", "one", "--usd", "1", "--outcome", "accepted")
        self.cli("usage", "two", "--category", "code", "--usd", "2", "--outcome", "blocked")
        output = self.cli("dashboard", "--group-by", "category")
        self.assertIn("code | 2 | 1 | 0/2 | 1 | 6.0000 | 6.0000", output)
        self.assertIn("code | 3 | 1,000 | 900 | 34", output)
        for field, name in (("model", "model-x"), ("milestone", "m1"), ("effort", "high")):
            self.assertIn(f"{name} | 1 | 1 | 0/1 | 1 | 4.0000 | 4.0000",
                          self.cli("dashboard", "--group-by", field))
        page = Path(self.cli("dashboard", "--html")).read_text(encoding="utf-8")
        self.assertIn("USD/accepted", page)
        self.assertIn("model-x", page)

    def test_incomplete_cost_or_time_is_not_inferred(self):
        self.cli("usage", "one", "--usd", "2", "--outcome", "accepted")
        self.cli("usage", "one", "--tokens-in", "20", "--tokens-out", "8")
        self.cli("usage", "two", "--outcome", "accepted")
        self.cli("usage", "three", "--seconds", "12", "--wait-seconds", "0", "--usd", "0")
        self.cli("usage", "three", "--outcome", "accepted")
        output = self.cli("dashboard")
        self.assertIn("one | 1 | 1 | 1/1 | 0 | 2.0000 | -", output)
        self.assertIn("two | 1 | 1 | 1/1 | 0 | - | -", output)
        self.assertIn("three | 1 | 1 | 1/1 | 0 | 0.0000 | 0.0000", output)
        self.assertIn("three | 12.00 | - | 0.00 | - | -", output)

    def test_bad_inputs_do_not_write(self):
        for args in [("--agents", "-1"), ("--run-id", "a"), ("--usd", "1", "--model", "private text"),
                     ("--cached-in", "1"), ("--seconds", "1", "--wait-seconds", "inf"),
                     ("--seconds", "2", "--wait-seconds", "2", "--human-seconds", "1"),
                     ("--usd", "1", "--human-seconds", "1"),
                     ("--tokens-in", "1", "--tokens-out", "0", "--cached-in", "2")]:
            with self.subTest(args=args), self.assertRaises(ValueError):
                self.cli("usage", "item", *args)
        self.assertFalse(self.path.exists())

    def test_deduplication_and_corrupt_rows(self):
        args = ("usage", "work", "--run-id", "x1", "--usd")
        self.cli(*args, "1")
        self.cli(*args, "1")
        self.assertEqual(len(self.path.read_text().splitlines()), 1)
        with self.assertRaisesRegex(ValueError, "run"):
            self.cli(*args, "2")
        entry = json.loads(self.path.read_text())
        for key, value in (("agents", True), ("seconds", float("nan")), ("passed", 0),
                           ("tokens_in", -1), ("outcome", "private text")):
            self.path.write_text(json.dumps(dict(entry, **{key: value})))
            with self.subTest(key=key), self.assertRaisesRegex(ValueError, "line 1"):
                self.cli("dashboard")

    def test_registered_worktrees_only_and_copied_rows_once(self):
        main = private_repo(self)
        linked = main.with_name("linked")
        git(main, "worktree", "add", "-b", "task/link", str(linked))
        metrics.log(self.root, "unregistered", usd=42)
        self.root = linked
        self.cli("usage", "item", "--run-id", "x", "--usd", "2")
        self.root = main
        self.assertNotIn("item", self.cli("dashboard"))
        self.cli("usage", "item", "--run-id", "x", "--usd", "2")
        self.cli("usage", "item", "--outcome", "accepted")
        self.root = linked
        output = self.cli("dashboard", "--all-worktrees")
        self.assertIn("item | 1 | 1 | 1/1 | 0 | 2.0000 | 2.0000", output)
        self.assertNotIn("unregistered", output)
        with patch.dict(os.environ, {"GIT_DIR": str(main / ".git")}):
            with self.assertRaisesRegex(ValueError, "GIT_DIR"):
                self.cli("dashboard", "--all-worktrees")

    def test_legacy_rows_keep_time_and_cost_and_latest_decision_wins(self):
        row = dict(task="1.2", action="usage", passed=None, seconds=9.1, usd=2, tokens_in=None,
                   tokens_out=None, utc="2024-04-05T02:00:00+00:00")
        self.path.parent.mkdir(parents=True)
        self.path.write_text(json.dumps(row) + "\n")
        self.cli("usage", "1.2", "--model", "small", "--outcome", "accepted")
        self.cli("usage", "1.2", "--model", "large", "--outcome", "rework")
        output = self.cli("dashboard", "--group-by", "model")
        self.assertIn("(mixed) | 1 | 0 | 0/1 | 1 | 2.0000 | -", output)
        self.assertIn("(mixed) | 9.10 | - | - | - | -", output)
        self.path.write_text("{}\n")
        with self.assertRaisesRegex(ValueError, "line 1"):
            self.cli("dashboard")

    def test_refuse_redirected_files(self):
        with patch.object(metrics.Path, "resolve", autospec=True,
                          side_effect=lambda path: self.root if path == self.root else self.root / "outside"):
            with self.assertRaisesRegex(ValueError, "redirected"):
                metrics.log(self.root, "work", usd=1)
        self.assertFalse(self.path.exists())

    def test_replayed_decisions_keep_original_order_in_both_checkouts(self):
        second = self.root / "other"
        metrics.log(self.root, "task", run_id="a", usd=1, outcome="accepted")
        metrics.log(self.root, "task", run_id="b", usd=2, outcome="blocked")
        a, b = map(json.loads, self.path.read_text().splitlines())
        a["utc"] = "2026-01-01T01:00:00+00:00"
        b["utc"] = "2026-01-01T02:00:00+00:00"
        self.path.write_text(json.dumps(a) + "\n" + json.dumps(b) + "\n")
        other_path = second / "Local/harness/metrics.jsonl"
        other_path.parent.mkdir(parents=True)
        other_path.write_text(json.dumps(dict(a, utc="2026-01-01T03:00:00+00:00")))
        for roots in ((self.root, second), (second, self.root)):
            with patch("metrics._roots", return_value=roots):
                self.assertIn("task | 1 | 0 | 0/1 | 0 | 3.0000 | -", self.cli("dashboard", "--all-worktrees"))
        self.path.write_text(json.dumps(a) + "\n" + json.dumps(dict(b, utc=a["utc"])))
        self.assertIn("task | 1 | 0 | 0/1 | 0 | 3.0000 | -", self.cli("dashboard"))
        self.path.write_text(json.dumps(a))
        other_path.write_text(json.dumps(dict(b, utc=a["utc"])))
        with patch("metrics._roots", return_value=(self.root, second)), self.assertRaisesRegex(ValueError, "simultaneous"):
            self.cli("dashboard", "--all-worktrees")

    def test_same_tick_increments_count_locally_and_fold_copied_log(self):
        self.cli("usage", "work", "--usd", "3")
        self.path.write_text(self.path.read_text() * 2)
        second = self.root / "other"
        path = second / "Local/harness/metrics.jsonl"
        path.parent.mkdir(parents=True)
        path.write_bytes(self.path.read_bytes())
        with patch("metrics._roots", return_value=(self.root, second)):
            self.assertIn("work | 1 | 0 | - | 0 | 6.0000 | -", self.cli("dashboard", "--all-worktrees"))

    def test_same_tick_prefix_copies_and_conflicting_order(self):
        self.cli("usage", "task", "--outcome", "accepted", "--usd", "2")
        a = json.loads(self.path.read_text())
        b = dict(a, outcome="blocked")
        second = self.root / "second"
        other = second / "Local/harness/metrics.jsonl"
        other.parent.mkdir(parents=True)
        self.path.write_text(json.dumps(a) + "\n" + json.dumps(b))
        for roots in ((self.root, second), (second, self.root)):
            with patch("metrics._roots", return_value=roots):
                other.write_text(json.dumps(a))
                self.assertIn("task | 1 | 0 | 0/1 | 0 | 4.0000 | -", self.cli("dashboard", "--all-worktrees"))
                other.write_text(json.dumps(b) + "\n" + json.dumps(a))
                with self.assertRaisesRegex(ValueError, "simultaneous"):
                    self.cli("dashboard", "--all-worktrees")

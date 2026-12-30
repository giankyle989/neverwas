"""Offline identity checks for a reviewed Windows player and Unity test reports."""
import hashlib
import json
from pathlib import Path
import re
import stat
import struct
import xml.etree.ElementTree as ET

from worktrees import _git
from .state import _link, _name, _storage


def _check(path, *, directory=False):
    info = path.lstat()
    valid = stat.S_ISDIR(info.st_mode) if directory else stat.S_ISREG(info.st_mode) and info.st_nlink == 1
    if not valid or _link(info):
        raise ValueError(f"unsafe build evidence path: {path}")
    return info.st_size


def _player(path):
    # Reject text and DLL stand-ins. Header checks do not establish that a player runs.
    size = _check(path)
    if not size:
        raise ValueError("empty Neverwas.exe")
    with path.open("rb") as source:
        dos = source.read(64)
        offset = int.from_bytes(dos[60:64], "little")
        if dos[:2] != b"MZ" or not 64 <= offset <= size - 26:
            raise ValueError("invalid Windows player header")
        source.seek(offset)
        header = source.read(26)
    signature, machine, sections, optional, flags, magic = struct.unpack("<4sHH12xHHH", header)
    if (signature != b"PE\0\0" or not 1 <= sections <= 96 or flags & 0x2002 != 2
            or magic != {0x14c: 0x10b, 0x8664: 0x20b, 0xaa64: 0x20b}.get(machine)
            or optional < 2 or offset + 24 + optional + 40 * sections > size):
        raise ValueError("invalid Windows player header")


def _files(folder):
    _check(folder, directory=True)
    for item in sorted(folder.iterdir(), key=lambda p: p.name):
        if stat.S_ISDIR(item.lstat().st_mode):
            yield from _files(item)
        else:
            _check(item)
            with item.open("rb") as source:
                yield item, hashlib.file_digest(source, "sha256").hexdigest()


def _report(path, mode, revision):
    _check(path)
    data = path.read_bytes()
    try:
        suite = ET.fromstring(data)
    except (ET.ParseError, LookupError) as exc:
        raise ValueError(f"invalid XML in {path.name}") from exc
    cases = suite.findall(".//test-case")
    names = {case.get("fullname", "").strip() for case in cases}
    if (suite.tag != "test-run" or suite.get("result") != "Passed" or not cases
            or any(int(suite.get(k, "0")) for k in ("skipped", "inconclusive", "failed"))
            or any(int(suite.get(k, "-1")) != len(cases) for k in ("total", "passed"))
            or any(case.get("result") != "Passed" for case in cases)
            or "" in names or len(names) != len(cases)):
        raise ValueError(f"need passing, distinct named tests in {path.name}")
    for key, expected in (("test-platform", mode), ("testPlatform", mode), ("revision", revision)):
        if suite.get(key, expected).casefold() != expected.casefold():
            raise ValueError(f"wrong {key} in {path.name}")
    return dict(file=path.name, sha256=hashlib.sha256(data).hexdigest(), passed=len(names),
                platform=suite.get("test-platform", suite.get("testPlatform")),
                revision=suite.get("revision")), names


def _commit(root):
    if Path(_git(root, "rev-parse", "--show-toplevel")).resolve() != root:
        raise ValueError("expected checkout root")
    if _git(root, "status", "--porcelain", "--", "NeverwasPrototype"):
        raise ValueError("Unity source has uncommitted changes")
    return _git(root, "rev-parse", "--verify", "HEAD^{commit}")


def manifest(root, revision, build, *, digest=None):
    """Create once, or replay against a separately pinned manifest digest."""
    root = Path(root).absolute()
    _name(revision)
    if not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9_-]{0,127}", build or "") or not (
            build == revision or build.endswith(("-" + revision, "_" + revision))):
        raise ValueError("use --build with a Builds folder ending in the revision")
    if digest is not None and not re.fullmatch("[a-f0-9]{64}", digest):
        raise ValueError("expected a SHA-256 digest")
    commit = _commit(root)
    _check(root / "Builds", directory=True)
    folder = root / "Builds" / build
    _check(folder, directory=True)
    _player(folder / "Neverwas.exe")
    files = {p.relative_to(folder).as_posix(): sha for p, sha in _files(folder)}
    _check(root / "Artifacts", directory=True)
    reports = {}
    identities = set()
    for mode in ("EditMode", "PlayMode"):
        reports[mode], names = _report(root / "Artifacts" / f"{revision}-{mode}.xml", mode, revision)
        if names & identities:
            raise ValueError("duplicate cases across Edit Mode and Play Mode")
        identities.update(names)
    if commit != _commit(root):
        raise ValueError("source changed while hashing")
    record = dict(version=1, revision=revision, commit=commit, build=build, files=files, reports=reports)
    data = json.dumps(record, sort_keys=True, indent=2).encode()
    actual = hashlib.sha256(data).hexdigest()
    if digest is not None and actual != digest:
        raise ValueError("build, reports or source changed since review")
    path = _storage(root).with_name(f"build-{revision}.json")
    if digest is None:
        try:
            with path.open("xb") as out:
                out.write(data)
        except FileExistsError:
            pass
    if _check(path) != len(data) or path.read_bytes() != data:
        raise ValueError("manifest differs, use a new revision for changes")
    return dict(manifest=path.relative_to(root).as_posix(), digest=actual, revision=revision,
                commit=commit, reports=reports, build=build, file_count=len(files))

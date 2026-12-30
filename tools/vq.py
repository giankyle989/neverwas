"""Coordinate isolated Before Midnight study editors in this checkout."""
from contextlib import contextmanager
import json
import os
from pathlib import Path
import struct
import subprocess
import tempfile
import time
from uuid import UUID

import worktrees


SLUGS = {2: "bm-vq02-spill", 3: "bm-vq03-wave", 4: "bm-vq04-station",
         5: "bm-vq05-crossing", 6: "bm-vq06-departure"}
MASTER = Path("art/blender/bm-supper-thumb/Marta-Saloon-Thumb-14.blend")
APPROVED = "c152325e70d8074c9be391c81ac8487a75421ebeca02ea4e14b56cade795f90d"
EDITOR = Path("C:/Program Files/Blender Foundation/Blender 5.3/blender.exe")
ROUTES = ("probe", "look", "exec", "close")


def configure(commands):
    parser = commands.add_parser("vq", help="Manage isolated Before Midnight Blender studies.")
    parser.add_argument("vq_action", choices=("status", "prepare", "claim", "launch", "verify", "release",
                                              "render-lock", "render-unlock", *ROUTES))
    parser.add_argument("milestone", nargs="?", type=int, choices=SLUGS, help="2 is status-only.")
    parser.add_argument("--owner", help="Owning sidebar thread UUID, required except for status and prepare.")
    parser.add_argument("--file", help="Owned .blend path, relative to the checkout or absolute.")
    parser.add_argument("--scene", help="Expected active scene name.")
    parser.add_argument("--script", help="Python script for exec.")
    parser.add_argument("--dirty", action="store_true", help="Expect unsaved changes.")
    parser.add_argument("--render", action="store_true", help="Require this owner's render reservation.")


def listener(port):
    """Inspect Windows TCP listener tables without connecting to any editor."""
    if os.name != "nt":
        raise ValueError("VQ listener inspection requires Windows.")
    import ctypes
    import socket

    found = []
    for family, row, index in ((socket.AF_INET, "<6I", 2), (socket.AF_INET6, "<14I", 5)):
        # TCP_TABLE_OWNER_PID_LISTENER, local port in network byte order.
        size = ctypes.c_ulong()
        table = None
        for _ in range(4):
            code = ctypes.windll.iphlpapi.GetExtendedTcpTable(
                table, ctypes.byref(size), False, family, 3, 0)
            if code != 122:  # ERROR_INSUFFICIENT_BUFFER
                break
            table = ctypes.create_string_buffer(size.value)
        if code:
            raise ctypes.WinError(code)
        count, = struct.unpack_from("<I", table)
        for i in range(count):
            fields = struct.unpack_from(row, table, 4 + i * struct.calcsize(row))
            if socket.ntohs(fields[index] & 0xffff) == port:
                if family != socket.AF_INET or fields[1] != 0x0100007f or found:
                    raise ValueError(f"Port {port} occupied outside a unique 127.0.0.1 listener.")
                found.append(fields[-1])
    return found[0] if found else None


def identity(pid):
    """Windows process creation FILETIME protects against PID reuse."""
    import ctypes

    api = ctypes.WinDLL("kernel32", use_last_error=True)
    api.OpenProcess.restype = ctypes.c_void_p
    handle = ctypes.c_void_p(api.OpenProcess(0x1000, False, pid))  # QUERY_LIMITED_INFORMATION
    if not handle:
        if ctypes.get_last_error() == 87:  # ERROR_INVALID_PARAMETER, exited
            return None
        raise ctypes.WinError(ctypes.get_last_error())
    try:
        times = [ctypes.c_ulonglong() for _ in range(4)]
        if not api.GetProcessTimes(handle, *(ctypes.byref(t) for t in times)):
            raise ctypes.WinError(ctypes.get_last_error())
        return None if times[1].value else str(times[0].value)
    finally:
        api.CloseHandle(handle)


def owned_file(root, slug, value):
    source = (root / value).resolve()
    tree = root.resolve() / "art/blender" / slug
    if (not source.is_relative_to(tree) or source.suffix.lower() != ".blend"
            or not source.is_file() or source.stat().st_nlink != 1):
        raise ValueError(f"Require an existing .blend exclusively under {tree}")
    return source


def read(path):
    try:
        data = json.loads(path.read_text(encoding="utf-8"))
    except FileNotFoundError:
        return None
    if not isinstance(data, dict) or not data.get("slug") or not data.get("owner"):
        raise ValueError(f"Invalid VQ ownership record at {path}")
    return data


def save(path, data, *, replace=False):
    with tempfile.NamedTemporaryFile(dir=path.parent, delete=False) as stream:
        temp = Path(stream.name)
        stream.write(json.dumps(data, indent=2).encode())
    try:
        if replace:
            temp.replace(path)
        elif os.name == "nt":
            temp.rename(path)  # Windows refuses existing targets, including on exFAT
        else:
            os.link(temp, path)  # publish a complete record only if absent
    finally:
        temp.unlink(missing_ok=True)


@contextmanager
def exclusive(path, *, wait=0):
    """Serialize one editor's commands, or just the short claim transaction."""
    deadline = time.monotonic() + wait
    while True:
        try:
            with path.open("x") as stream:
                print(os.getpid(), file=stream)
            break
        except FileExistsError:
            if time.monotonic() >= deadline:
                raise ValueError(f"Another VQ operation may be active. Check {path}") from None
            time.sleep(0.05)
    try:
        yield
    finally:
        path.unlink()


def launch(root, slug, port, source, owner):
    base = root / "Local/vq"
    base.mkdir(parents=True, exist_ok=True)
    temp = Path(tempfile.mkdtemp(prefix=slug + "-", dir=base)).resolve()
    env = dict(os.environ, NW_VQ_PORT=str(port), NW_VQ_OWNER=owner, NW_VQ_SLUG=slug,
               NW_VQ_TEMP=str(temp), TEMP=str(temp), TMP=str(temp), TMPDIR=str(temp),
               BLENDER_USER_CONFIG=str(temp / "config"), BLENDER_MCP_DISABLE_TELEMETRY="1")
    args = [EDITOR, "--factory-startup", "--disable-autoexec", "--addons", "blender_mcp",
            "--python-exit-code", "1", "--python", Path(__file__).with_name("vq_boot.py").resolve()]
    if source:
        args.append(source)
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = subprocess.SW_HIDE
    log = temp / "blender.log"
    with log.open("xb") as stream:
        process = subprocess.Popen(args, cwd=root, env=env, startupinfo=startup,
                                   stdin=subprocess.DEVNULL, stdout=stream, stderr=subprocess.STDOUT)
    print(f"Started {process.pid}, log {log}", flush=True)
    # The Windows launcher may exit after spawning Blender. Only the editor
    # bootstrapped with this private temporary directory can identify itself.
    marker = temp / "editor.pid"
    deadline = time.monotonic() + 60
    while time.monotonic() < deadline:
        if marker.is_file() and marker.stat().st_size:
            pid = int(marker.read_text().strip())
            start = identity(pid)
            if start:
                return pid, start
            break
        time.sleep(0.2)
    raise ValueError(f"Editor startup uncertain. Inspect {log} and the lease before recovery.")


def check_listener(port, lease):
    pid = lease["pid"]
    if not pid or listener(port) != pid or identity(pid) != lease["start"]:
        raise ValueError(f"Cannot verify the leased Blender process on 127.0.0.1:{port}.")
    return pid


def status(base, milestone):
    for number, slug in SLUGS.items():
        if milestone is None or milestone == number:
            port = 9874 + number
            lease = read(base / f"{slug}.json") if number != 2 else None
            info = "reserved, status only" if number == 2 else lease or "unclaimed"
            print(f"{slug} 127.0.0.1:{port} listener={listener(port)} {info}")
    print("Render", read(base / "render.json") or "unclaimed")


def records(main):
    base = main / "Local/vq"
    if base.resolve() != base:
        raise ValueError("VQ records must stay inside Local/vq.")
    return base


def matches(lease, key, port):
    return (lease is not None and all(lease.get(k) == v for k, v in key.items())
            and lease.get("port") == port and "pid" in lease and "start" in lease
            and not lease.get("pending") and (lease["pid"] is None) == (lease["start"] is None))


def check_plan(root, slug, owner):
    main = worktrees.primary(root)
    worktrees.validate(root, main, slug, namespace="vq")
    lease = read(records(main) / f"{slug}.json")
    port = 9874 + next(number for number, name in SLUGS.items() if name == slug)
    key = dict(slug=slug, worktree=str(root), owner=str(UUID(owner)) if owner else None)
    if not matches(lease, key, port):
        raise ValueError("Claim this worktree first and plan with --vq-owner THREAD_UUID.")


def run(root, args):
    action, number = args.vq_action, args.milestone
    main = worktrees.primary(root)
    base = records(main)
    if action == "status":
        return status(base, number)
    if number not in (3, 4, 5, 6) or (action != "prepare" and not args.owner):
        raise ValueError("Specify milestone 3–6 and --owner THREAD_UUID. M2 is status only.")
    if ((args.file is not None and action not in ("launch", *ROUTES))
            or (args.scene is not None and action not in ROUTES)
            or (args.script is not None and action != "exec")
            or ((args.dirty or args.render) and action not in ("exec", "look", "probe"))):
        raise ValueError(f"Unexpected option for {action}.")
    slug, port = SLUGS[number], 9874 + number
    if action == "prepare":
        if root != main or args.owner:
            raise ValueError("Run prepare from the primary checkout without --owner.")
    else:
        args.owner = str(UUID(args.owner))
        worktrees.validate(root, main, slug, namespace="vq")
        records(root)  # private editor logs and temp files must stay local
    if action not in ("release", "render-unlock"):
        import hashlib

        with (main / MASTER).open("rb") as stream:
            if hashlib.file_digest(stream, "sha256").hexdigest() != APPROVED:
                raise ValueError(f"Approved R2 master SHA256 changed at {MASTER}")
    base.mkdir(parents=True, exist_ok=True)
    path = base / f"{slug}.json"
    render = base / "render.json"
    key = dict(slug=slug, owner=args.owner, worktree=str(root))
    with exclusive(base / f"{slug}.busy"):
        lease = read(path)
        if action in ("prepare", "claim"):
            if lease or listener(port) is not None:
                raise ValueError(f"Already claimed or port occupied: {slug} {port}")
            if action == "prepare":
                print(f"Prepared {worktrees.prepare(main, slug, namespace='vq')} on vq/{slug}")
                return
            # Different chats can arrive together. Wait only for the brief
            # owner lookup, never for a conflicting editor or stale lease.
            with exclusive(base / "claim.busy", wait=3):
                for other in base.glob("bm-vq*.json"):
                    if (read(other) or {}).get("owner") == args.owner:
                        raise ValueError("This owner already has a VQ assignment.")
                save(path, dict(key, port=port, pid=None, start=None))
        elif not matches(lease, key, port):
            raise ValueError(f"Missing, mismatched or pending ownership lease. Inspect {path}")
        elif action == "render-lock":
            if read(render):
                raise ValueError("The shared render slot is occupied.")
            save(render, key)
        elif action == "render-unlock":
            if read(render) != key:
                raise ValueError("No matching render reservation.")
            render.unlink()
        elif action in ("release", "launch"):
            if listener(port) is not None or (lease["pid"] and identity(lease["pid"]) is not None):
                raise ValueError("Check port and PID. Close only your verified Blender first.")
            if action == "release":
                if read(render) == key:
                    raise ValueError("Release your render reservation first.")
                path.unlink()
            else:
                source = owned_file(root, slug, args.file) if args.file is not None else None
                save(path, dict(lease, pending=True), replace=True)
                pid, start = launch(root, slug, port, source, args.owner)
                lease.update(pid=pid, start=start)
                save(path, lease, replace=True)
                deadline = time.monotonic() + 60
                while listener(port) is None and time.monotonic() < deadline and identity(pid) == start:
                    time.sleep(0.25)
                check_listener(port, lease)
                print(f"Verified editor PID {pid}, creation {start}")
        else:
            pid = check_listener(port, lease)
            if args.render and read(render) != key:
                raise ValueError("Reserve the shared render slot first.")
            if action in ROUTES:
                import vq_mcp
                return vq_mcp.run(root, args, slug, port, pid)
            print(f"Verified editor PID {pid}, creation {lease['start']}")
        print(f"{action} {slug} 127.0.0.1:{port} {args.owner}")

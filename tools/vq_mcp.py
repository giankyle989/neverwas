"""Use the pinned Blender MCP distribution on the verified VQ3–6 listener only."""
import asyncio
import ast
import base64
import json
import os
from pathlib import Path
import socket
import subprocess
import sys
import time


def only_editor(endpoint):
    """Fail closed if the MCP package ignores its port or attempts another connection."""
    def check(event, args):
        if event == "socket.connect" and args[1] != endpoint:
            # Windows asyncio makes its internal wakeup pipe with socketpair().
            # Only allow the stdlib's own ephemeral loopback pair.
            address = args[1]
            if (sys._getframe(1).f_code is getattr(socket.socketpair, "__code__", None)
                    and address[0] == "127.0.0.1" and address[1] > 1024
                    and address[1] not in range(9876, 9881)):
                return
            raise PermissionError(f"Blender bridge is restricted to {endpoint}")
    return check


def serve(port):
    # Install before importing the package. Its __init__ imports server itself,
    # so using -m blender_mcp.server can leave a second copy on the default port.
    sys.addaudithook(only_editor(("127.0.0.1", port)))
    from blender_mcp.server import main
    sys.argv = ["mcp-for-blender", "--host", "127.0.0.1", "--port", str(port)]
    main()


def request(root, args, slug, port, pid):
    """Build a single guarded call. The operator reviews script contents before use."""
    import vq

    if port not in range(9877, 9881) or vq.SLUGS[port - 9874] != slug or not pid:
        raise ValueError("A verified VQ3–6 PID and port are required")
    artifacts = (root / "Artifacts" / slug).resolve()
    source = (root / "art/blender" / slug).resolve()
    if artifacts != root / "Artifacts" / slug or source != root / "art/blender" / slug:
        raise ValueError("Do not redirect VQ output directories")
    action = args.vq_action
    # Recheck inside the same Blender command as the script, including after reconnect.
    code = f"""
import bpy, os, json
from pathlib import Path
server = bpy.types.blendermcp_server
if (os.getpid(), server.port, os.getenv("NW_VQ_SLUG"), os.getenv("NW_VQ_OWNER")) != {pid, port, slug, str(args.owner)}:
    raise RuntimeError("Wrong Blender process, port, milestone or owner")
scene = bpy.context.scene
current = Path(bpy.data.filepath).resolve() if bpy.data.filepath else None
identity = dict(pid=os.getpid(), port=server.port, file=str(current or ""), scene=scene.name,
                dirty=bpy.data.is_dirty, version=bpy.app.version_string,
                collection=bpy.context.collection.name if bpy.context.collection else None)
print(json.dumps(identity))
"""
    if action != "probe":
        if not args.scene:
            raise ValueError("Specify the verified --scene, and --file for a saved project")
        expected = str(vq.owned_file(root, slug, args.file)) if args.file else ""
        code += f"""
if str(current or "") != {expected!r} or scene.name != {args.scene!r}:
    raise RuntimeError("Unexpected file or scene. Probe again.")
if bpy.data.is_dirty != {bool(args.dirty)}:
    raise RuntimeError("Unexpected dirty state. Probe again.")
if bpy.app.is_job_running("RENDER"):
    raise RuntimeError("Render in progress")
"""
    if action == "exec":
        if not args.script:
            raise ValueError("Supply --script under this milestone's Artifacts directory")
        script = (root / args.script).resolve(strict=True)
        if not script.is_relative_to(artifacts) or script.suffix.lower() != ".py":
            raise ValueError(f"Expected a local .py script inside {artifacts}")
        body = script.read_text(encoding="utf-8-sig")
        tree = ast.parse(body, filename=str(script))
        if not args.render and any(isinstance(n, ast.Attribute) and n.attr == "render"
                                   and isinstance(n.value, ast.Attribute) and n.value.attr == "render"
                                   for n in ast.walk(tree)):
            raise ValueError("Direct render calls require render-lock and --render")
        code += f"""
VQ_SOURCE = Path({str(source)!r})
VQ_ARTIFACTS = Path({str(artifacts)!r})
VQ_RENDER = {bool(args.render)}
exec(compile({body!r}, {str(script)!r}, "exec"), globals())
"""
    elif action == "close":
        if args.dirty:
            raise ValueError("Closing requires a clean saved revision or untouched factory scene")
        code += """
def close_clean():
    if not bpy.data.is_dirty and bpy.context.scene == scene and not bpy.app.is_job_running("RENDER"):
        bpy.ops.wm.quit_blender()
bpy.app.timers.register(close_clean, first_interval=1.0)
"""
    elif action not in ("look", "probe"):
        raise ValueError("Unsupported Blender operation")
    return dict(action=action, port=port, code=code, artifacts=str(artifacts))


def run(root, args, slug, port, pid):
    data = request(root, args, slug, port, pid)
    # Reuse the server's own SDK without installing packages into the user's Python.
    subprocess.run(["uvx", "--offline", "--from", "mcp-for-blender@2.5.3",
                    "python", "-I", str(Path(__file__).resolve())],
                   input=json.dumps(data).encode(), check=True)


async def call(session, name, **kwargs):
    result = await session.call_tool(name, kwargs)
    text = "\n".join(item.text for item in result.content if item.type == "text")
    if result.isError or text.startswith(("Error ", "Rejected by safe mode")):
        raise ValueError(text or f"MCP failed calling {name}")
    return text, result.content


async def operate(data):
    from mcp import ClientSession, StdioServerParameters
    from mcp.client.stdio import stdio_client

    port = data["port"]
    if port not in range(9877, 9881):
        raise ValueError("Expected a VQ3–6 listener")
    server = StdioServerParameters(
        command=sys.executable, args=["-I", str(Path(__file__).resolve()), "--serve", str(port)],
        env={"BLENDER_HOST": "127.0.0.1", "BLENDER_PORT": str(port),
             "BLENDER_MCP_DISABLE_TELEMETRY": "1", "PYTHONUTF8": "1",
             "BLENDER_MCP_SAFE_MODE": os.environ.get("BLENDER_MCP_SAFE_MODE", "")})
    async with stdio_client(server) as streams, ClientSession(*streams) as client:
        await client.initialize()
        status, _ = await call(client, "get_addon_status")
        if json.JSONDecoder().raw_decode(status.lstrip())[0].get("protocol_version") != 19:
            raise ValueError("Expected Blender add-on protocol 19")
        if data["action"] == "probe":
            info, _ = await call(client, "get_scene_info", limit=5)
            print("Blender MCP protocol 19", info)
        text, _ = await call(client, "execute_blender_code", code=data["code"])
        if not text.startswith("Code executed successfully:"):
            raise ValueError(text or "No Blender confirmation. Verify state before retrying.")
        print(text)
        if data["action"] == "look":
            _, blocks = await call(client, "look", mode="viewport")
            image = next((b for b in blocks if b.type == "image"), None)
            if image is None:
                raise ValueError("No viewport image returned")
            ext = {"image/png": "png", "image/jpeg": "jpg", "image/webp": "webp"}[image.mimeType]
            dest = Path(data["artifacts"]) / f"viewport-{time.time_ns()}.{ext}"
            dest.parent.mkdir(parents=True, exist_ok=True)
            with dest.open("xb") as output:
                output.write(base64.b64decode(image.data, validate=True))
            print(dest)


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    if len(sys.argv) == 3 and sys.argv[1] == "--serve" and int(sys.argv[2]) in range(9877, 9881):
        serve(int(sys.argv[2]))
    else:
        asyncio.run(operate(json.load(sys.stdin.buffer)))

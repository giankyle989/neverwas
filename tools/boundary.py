"""Validate the Unity assembly boundary around the simulation."""
import json
from pathlib import Path


def check_simulation(project: Path) -> str:
    """Check declared dependencies, leaving C# compilation to Unity."""
    if not project.exists():
        return "SKIP simulation assembly (Unity project not created yet)"
    folder = project / "Assets/Neverwas/Runtime/Simulation"
    files = [path for path in folder.rglob("*") if path.is_file()]
    if not any(path.suffix.lower() == ".cs" for path in files):
        return "SKIP simulation assembly (no simulation C# files yet)"

    name = "Neverwas.Simulation"
    definition = folder / f"{name}.asmdef"
    if not definition.is_file():
        raise ValueError(f"Simulation C# requires {definition.relative_to(project)}")
    for path in files:
        if path != definition and path.suffix.lower() in {".asmdef", ".asmref"}:
            raise ValueError(f"Unexpected assembly boundary in Simulation: {path.relative_to(project)}")

    try:
        data = json.loads(definition.read_text(encoding="utf-8-sig"))
    except (OSError, ValueError) as error:
        raise ValueError(f"Cannot read {definition.name}: {error}") from error
    if not isinstance(data, dict) or data.get("name") != name:
        raise ValueError(f"{definition.name} must declare the assembly name {name}")
    if data.get("noEngineReferences") is not True:
        raise ValueError(f"{definition.name} requires noEngineReferences set to true")
    for field in ("references", "precompiledReferences", "optionalUnityReferences"):
        if data.get(field, []) != []:
            raise ValueError(f"{definition.name} requires an empty {field} list")
    return f"PASS {name} excludes engine references and declares no assembly dependencies"

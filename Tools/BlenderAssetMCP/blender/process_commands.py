import json
import sys
import traceback
from pathlib import Path

import bpy

SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))

from lib.actions import execute_action

PROTOCOL_VERSION = "blender-asset-mcp.v1"


def project_root() -> Path:
    return Path.cwd()


def command_dir() -> Path:
    return project_root() / ".blender-asset-mcp" / "commands"


def result_dir() -> Path:
    return project_root() / ".blender-asset-mcp" / "results"


def write_result(command_id: str, ok: bool, message: str, output_path=None, metrics=None, error_code=None):
    result_dir().mkdir(parents=True, exist_ok=True)
    result = {
        "id": command_id,
        "ok": ok,
        "message": message,
        "outputPath": output_path or "",
        "metrics": metrics or {},
        "errorCode": error_code or "",
    }
    (result_dir() / f"{command_id}.result.json").write_text(json.dumps(result, indent=2), encoding="utf-8")


def process_command(path: Path):
    command = json.loads(path.read_text(encoding="utf-8"))
    command_id = command.get("id", path.stem)

    if command.get("protocolVersion") != PROTOCOL_VERSION:
        raise ValueError("Invalid Blender Asset MCP protocol version.")

    action = command.get("action")
    payload = command.get("payload") or {}
    result = execute_action(action, payload, project_root())
    write_result(command_id, True, f"Executed {action}.", result.get("outputPath"), result.get("metrics"))
    path.unlink()


def command_sort_key(path: Path):
    try:
        command = json.loads(path.read_text(encoding="utf-8"))
        return command.get("createdAt", ""), path.stat().st_mtime_ns, path.name
    except Exception:
        return "", path.stat().st_mtime_ns, path.name


def main():
    command_dir().mkdir(parents=True, exist_ok=True)
    result_dir().mkdir(parents=True, exist_ok=True)

    for path in sorted(command_dir().glob("*.json"), key=command_sort_key):
        try:
            process_command(path)
        except Exception as exc:
            command_id = path.stem.split(".")[0]
            write_result(command_id, False, str(exc), error_code="blender_bridge_error")
            print(traceback.format_exc())


if __name__ == "__main__":
    main()

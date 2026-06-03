# Blender Asset MCP Architecture

## Folder Structure

```text
Tools/BlenderAssetMCP/
  src/
    server.ts
    schemas/
      toolSchemas.ts
    tools/
      registerTools.ts
    transport/
      fileQueue.ts
    bridge/
      BlenderCommand.ts
    validation/
      whitelist.ts
    logging/
      logger.ts

  blender/
    process_commands.py
    lib/
      actions.py
      common.py
      importers.py
      optimize.py
      colliders.py
      lods.py
      pivots.py
      snap_points.py
      validation.py
      export.py
      materials.py

  docs/
  examples/
```

## Protocol

Command:

```json
{
  "id": "command-guid",
  "action": "decimate_mesh",
  "createdAt": "2026-05-17T20:00:00.000Z",
  "protocolVersion": "blender-asset-mcp.v1",
  "payload": {
    "targetObject": "SolarPanel",
    "ratio": 0.5,
    "maxTriangles": 8000
  }
}
```

Result:

```json
{
  "id": "command-guid",
  "ok": true,
  "message": "Executed decimate_mesh.",
  "outputPath": "",
  "metrics": {
    "meshCount": 1,
    "triangleCount": 7800,
    "materialSlots": 2
  },
  "errorCode": ""
}
```

## Python Execution Layer

`process_commands.py` loads command JSON and calls:

```python
execute_action(action, payload, project_root)
```

`actions.py` contains the whitelist:

```python
ALLOWED_ACTIONS = {
    "import_fbx": importers.import_fbx,
    "decimate_mesh": optimize.decimate_mesh,
    "export_unity_ready": export.export_unity_ready,
}
```

This makes adding new actions explicit and reviewable.

## Error Handling

MCP-side:

- invalid tool args
- unsafe path syntax
- queue write error

Blender-side:

- missing input file
- missing target object
- unsupported action
- Blender operator failure

Failures write:

```json
{
  "ok": false,
  "errorCode": "blender_bridge_error",
  "message": "Reason"
}
```


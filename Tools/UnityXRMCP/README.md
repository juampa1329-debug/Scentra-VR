# Unity XR MCP

Professional Model Context Protocol server for automating Unity XR authoring workflows in industrial VR training simulators.

Target stack:

- Unity 6 LTS
- XR Interaction Toolkit
- OpenXR
- Meta Quest 3
- TypeScript MCP server over stdio
- Unity Editor C# bridge
- File-queue command transport between MCP and Unity

## Architecture

```mermaid
flowchart TD
    Codex["Codex / MCP Client"]
    MCP["Unity XR MCP Server (stdio)"]
    Validate["Zod Validation Layer"]
    Queue["Command Queue (.unity-xr-mcp/commands)"]
    UnityBridge["Unity Editor Bridge"]
    UnityEditor["Unity Editor APIs"]
    Results["Results (.unity-xr-mcp/results)"]

    Codex --> MCP
    MCP --> Validate
    Validate --> Queue
    Queue --> UnityBridge
    UnityBridge --> UnityEditor
    UnityBridge --> Results
```

The MCP server never executes shell commands and never accepts arbitrary code.
Each tool emits one whitelisted Unity command.

## Tools

- `create_xr_scene`
- `setup_xr_origin`
- `create_xr_grabbable`
- `create_snap_zone`
- `create_socket_interactor`
- `register_xr_event`
- `create_interactable_tool`
- `create_procedure_trigger`
- `create_validation_zone`
- `create_quest_prefab`
- `configure_openxr`
- `connect_interaction_event`

## Communication Protocol

MCP tools write command envelopes to:

```text
.unity-xr-mcp/commands/{commandId}.{action}.json
```

Unity writes results to:

```text
.unity-xr-mcp/results/{commandId}.result.json
```

Command envelope:

```json
{
  "id": "8af0e3dc-9980-4e76-8112-8763d247732f",
  "action": "create_xr_grabbable",
  "createdAt": "2026-05-17T20:00:00.000Z",
  "protocolVersion": "unity-xr-mcp.v1",
  "payload": {
    "objectName": "PV_Panel_Training",
    "objectId": "solar_panel_01",
    "shape": "cube",
    "position": { "x": 0, "y": 1.1, "z": 1.4 }
  }
}
```

Result envelope:

```json
{
  "id": "8af0e3dc-9980-4e76-8112-8763d247732f",
  "ok": true,
  "message": "Executed create_xr_grabbable.",
  "assetPath": "",
  "errorCode": ""
}
```

## Unity Flow

1. Start the MCP server through an MCP client.
2. Call one of the whitelisted tools.
3. The MCP validates JSON input and queues a command.
4. In Unity, run `Scentra > Unity XR MCP > Process Pending Commands`.
5. Unity Editor bridge creates or modifies assets/scenes.
6. Unity writes a result JSON.

## Development

```bash
npm install
npm run build
npm run start
```

Set `UNITY_PROJECT_ROOT` when launching the server outside the Unity project root:

```bash
UNITY_PROJECT_ROOT="C:/Scentra VR" node dist/server.js
```

## Safety Model

- No shell execution.
- No arbitrary C# generation.
- No arbitrary file writes outside project command/results queues.
- Tool arguments are validated with Zod.
- Unity actions are whitelisted in `UnityXrMcpBridge`.
- Asset paths must remain under `Assets/`.


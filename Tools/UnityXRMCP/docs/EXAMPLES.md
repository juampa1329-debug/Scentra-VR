# Unity XR MCP Examples

## Create Scene

Request:

```json
{
  "tool": "create_xr_scene",
  "arguments": {
    "scenePath": "Assets/_Project/Scenes/Training/SCN_SolarInstall_MCP.unity",
    "sceneName": "SCN_SolarInstall_MCP",
    "includeXrOrigin": true,
    "includeLighting": true,
    "includeFloor": true
  }
}
```

MCP response:

```json
{
  "queued": true,
  "commandId": "command-guid",
  "action": "create_xr_scene",
  "next": "Open Unity or run UnityXrMcpBridge.ProcessPendingCommands from the Editor."
}
```

## Create Grabbable Solar Panel Placeholder

```json
{
  "tool": "create_xr_grabbable",
  "arguments": {
    "scenePath": "Assets/_Project/Scenes/Training/SCN_SolarInstall_MCP.unity",
    "objectName": "PV_Panel_Training",
    "objectId": "solar_panel_01",
    "shape": "cube",
    "position": { "x": 0, "y": 1.1, "z": 1.3 },
    "scale": { "x": 1.2, "y": 0.08, "z": 0.7 },
    "mass": 8
  }
}
```

## Create Snap Zone

```json
{
  "tool": "create_snap_zone",
  "arguments": {
    "scenePath": "Assets/_Project/Scenes/Training/SCN_SolarInstall_MCP.unity",
    "zoneName": "SNAP_Panel_Mount_01",
    "zoneId": "snap_panel_mount_01",
    "acceptedObjectId": "solar_panel_01",
    "position": { "x": 0, "y": 0.95, "z": 2.0 },
    "size": { "x": 1.4, "y": 0.2, "z": 0.8 },
    "maxPositionErrorMeters": 0.04,
    "maxAngleErrorDegrees": 5
  }
}
```

## Configure OpenXR

```json
{
  "tool": "configure_openxr",
  "arguments": {
    "target": "android",
    "enableMetaQuestSupport": true,
    "enableQuestTouchPlus": true,
    "packageName": "com.scentra.instalacionpanelesvr"
  }
}
```

## Full Flow

```mermaid
sequenceDiagram
    participant Codex
    participant MCP as Unity XR MCP
    participant Queue as Command Queue
    participant Unity as Unity Bridge
    participant Scene as Unity Scene

    Codex->>MCP: create_xr_scene
    MCP->>Queue: write command JSON
    Unity->>Queue: process pending commands
    Unity->>Scene: create scene + XR Origin
    Unity->>Queue: write result JSON

    Codex->>MCP: create_xr_grabbable
    MCP->>Queue: write command JSON
    Unity->>Scene: create XRGrabInteractable

    Codex->>MCP: create_snap_zone
    MCP->>Queue: write command JSON
    Unity->>Scene: create McpSnapZone
```


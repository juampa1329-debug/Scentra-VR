# Unity XR MCP Architecture

## Modular Layers

```text
src/
  server.ts
    MCP server bootstrap with stdio transport.

  schemas/
    Zod schemas for every tool.

  tools/
    Small MCP tool registration handlers.

  transport/
    File queue transport to Unity Editor.

  bridge/
    Shared TypeScript command/result contracts.

  validation/
    Whitelist policy.

  logging/
    Structured stderr logging.
```

Unity side:

```text
Assets/_Project/Scripts/Editor/UnityXRMCP/
  UnityXrMcpBridge.cs
    Reads command JSON, executes whitelisted Editor actions, writes result JSON.

Assets/_Project/Scripts/Runtime/XR/MCP/
  McpSnapZone.cs
  McpProcedureTrigger.cs
  McpValidationZone.cs
  McpToolInteractable.cs
  McpInteractionEventBridge.cs
```

## Tool Design Rules

Each tool must:

- perform exactly one Unity authoring operation
- validate all input
- write one command envelope
- avoid direct shell access
- avoid arbitrary script content
- avoid broad scene mutation

## Initial Tool Responsibilities

```text
create_xr_scene
  Creates a scene shell with runtime root, lighting, floor, optional XR Origin.

setup_xr_origin
  Adds or repositions Quest-ready XR Origin from XRI Starter Assets.

create_xr_grabbable
  Creates a primitive XRGrabInteractable with Rigidbody and TrainingObject id.

create_snap_zone
  Creates trigger-based snap validation volume.

create_socket_interactor
  Creates XRSocketInteractor object.

register_xr_event
  Adds event bridge metadata to an existing object.

create_interactable_tool
  Creates a grabbable tool shell and tool-use event emitter.

create_procedure_trigger
  Creates a trigger volume tied to a procedure step id.

create_validation_zone
  Creates a generic validation trigger.

create_quest_prefab
  Creates a prefab shell optimized for Quest workflows.

configure_openxr
  Applies Android/OpenXR/Meta Quest project settings.

connect_interaction_event
  Maps interaction callbacks to simulation event names.
```

## Error Handling

MCP-side errors:

- invalid path
- invalid enum value
- non-whitelisted tool
- queue write failure

Unity-side errors:

- missing scene
- missing XRI Starter Assets prefab
- unknown whitelisted action
- missing target object
- Unity Editor API exception

Every Unity-side failure writes:

```json
{
  "ok": false,
  "errorCode": "unity_bridge_error",
  "message": "Human readable failure"
}
```

## Future Transport Options

The initial bridge uses files because it is robust and inspectable. Later options:

- local TCP loopback
- Unity named pipe
- Unity Editor WebSocket
- direct Unity package with MCP client callbacks

Keep the command envelope stable across transports.


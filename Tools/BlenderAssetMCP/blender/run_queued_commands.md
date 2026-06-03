# Run Queued Commands

Use this controlled Blender entrypoint to process queued MCP commands:

```bash
blender --background --python Tools/BlenderAssetMCP/blender/process_commands.py
```

The Python entrypoint only reads `.blender-asset-mcp/commands/*.json` and dispatches actions present in `blender/lib/actions.py`.

It does not execute arbitrary Python from command payloads.


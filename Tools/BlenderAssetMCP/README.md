# Blender Asset MCP

Professional MCP server for Blender-based 3D asset workflows targeting industrial XR training simulators on Meta Quest.

Target stack:

- TypeScript MCP server over stdio
- MCP SDK oficial
- Blender Python API
- Controlled Python action layer
- JSON command/result queue
- Unity-ready export workflow

## Architecture

```mermaid
flowchart TD
    Codex["Codex / MCP Client"]
    MCP["Blender Asset MCP (stdio)"]
    Zod["Zod Validation"]
    Queue[".blender-asset-mcp/commands"]
    Blender["Blender Background Process"]
    Python["Whitelisted Python Actions"]
    Results[".blender-asset-mcp/results"]
    Unity["Unity Assets Folder"]

    Codex --> MCP
    MCP --> Zod
    Zod --> Queue
    Queue --> Blender
    Blender --> Python
    Python --> Results
    Python --> Unity
```

The MCP does not execute arbitrary shell commands and does not run arbitrary Python. It writes validated JSON commands. Blender executes only actions registered in `blender/lib/actions.py`.

## Tools

- `import_fbx`
- `import_glb`
- `optimize_mesh`
- `decimate_mesh`
- `generate_collider`
- `create_lods`
- `fix_pivots`
- `center_origin`
- `apply_transforms`
- `generate_snap_points`
- `validate_asset`
- `export_quest_asset`
- `export_unity_ready`
- `bake_textures`
- `reduce_materials`
- `get_command_result`
- `run_asset_pipeline_recipe`

## Development

```bash
npm install
npm run build
npm run start
```

Run queued Blender commands:

```bash
blender --background --python Tools/BlenderAssetMCP/blender/process_commands.py
```

Queue a full recipe such as:

[panel_quest_pipeline.json](</C:/Scentra VR/Tools/BlenderAssetMCP/examples/panel_quest_pipeline.json>)

Then use `get_command_result` with the returned command ids to inspect Blender outputs.

Set `BLENDER_ASSET_PROJECT_ROOT` if launching the MCP outside the project root.

## Safety Model

- Tool inputs are validated with Zod.
- File paths cannot escape the project root.
- Blender bridge dispatches only whitelisted actions.
- No arbitrary script body is accepted from Codex.
- Export paths are explicit and project-relative.
- Python modules are small and domain-focused.

## Quest Asset Goals

- lower triangle counts
- reduced material slots
- generated primitive or low-poly colliders
- applied transforms
- consistent pivots
- LOD variants
- Unity-ready FBX/GLB export
- manifest with asset metrics

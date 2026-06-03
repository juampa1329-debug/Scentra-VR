# AI Asset Generation MCP

Professional MCP for AI-assisted industrial 3D asset generation for Unity XR simulators on Meta Quest.

This server orchestrates safe, whitelisted workflows:

1. Reference image or text prompt
2. Meshy, Tripo, or Rodin generation job
3. Generated mesh download
4. Quest budget validation
5. Blender Asset MCP optimization recipe
6. Unity-ready asset export

The MCP does not execute arbitrary shell commands and does not run arbitrary code. Heavy geometry work stays in Blender Asset MCP.

## Environment

Set API keys only for providers you plan to use:

```powershell
$env:MESHY_API_KEY="..."
$env:TRIPO_API_KEY="..."
$env:RODIN_API_KEY="..."
```

Optional:

```powershell
$env:AI_ASSET_PROJECT_ROOT="C:\Scentra VR"
```

## Build

```powershell
npm install
npm run build
```

## Tools

- `generate_asset_from_image`
- `generate_asset_from_text`
- `validate_generated_mesh`
- `download_generated_asset`
- `send_to_blender_pipeline`
- `generate_lowpoly_version`
- `generate_collision_mesh`
- `create_quest_ready_asset`
- `classify_reference_image`
- `auto_detect_asset_type`
- `run_ai_to_blender_pipeline`
- `create_solar_panel_xr_pipeline`

## Solar Panel XR Pipeline

Use `create_solar_panel_xr_pipeline` for the first production pipeline:

```json
{
  "provider": "meshy",
  "imagePath": "Assets/_Project/Art/References/SolarPanel_Reference.png",
  "assetName": "XR_SolarPanel_AI",
  "queueBlenderCommands": false
}
```

It creates:

- AI generation job
- expected generated GLB path
- Blender Asset MCP recipe
- Quest validation report
- generation manifest
- pipeline log
- expected Unity-ready FBX path

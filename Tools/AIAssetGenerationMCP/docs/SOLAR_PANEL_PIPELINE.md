# Solar Panel Pipeline

The primary production path for this simulator is Blender-first reference modeling. AI 3D APIs remain optional and should only be used when a team explicitly wants provider-generated base meshes.

Primary pipeline:

`reference image -> Blender procedural modeling -> Quest optimization -> Unity-ready FBX`

Optional pipeline:

`reference image -> AI provider GLB -> Blender cleanup -> Unity-ready FBX`

```mermaid
flowchart TD
  A["Reference image"] --> B["AI Asset Generation MCP"]
  B --> C["Meshy / Tripo / Rodin generation job"]
  C --> D["Generated GLB"]
  D --> E["Blender Asset MCP recipe"]
  E --> F["Import GLB"]
  F --> G["Optimize mesh for Quest"]
  G --> H["Reduce materials"]
  H --> I["Fix bottom-center pivot"]
  I --> J["Generate convex collider"]
  J --> K["Create LODs"]
  K --> L["Validate Quest budget"]
  L --> M["Export Unity-ready FBX"]
```

## Tool

`create_solar_panel_xr_pipeline`

## Input

```json
{
  "provider": "meshy",
  "imagePath": "Assets/_Project/Art/References/SolarPanel_Reference.png",
  "assetName": "XR_SolarPanel_AI",
  "outputDirectory": "Assets/_Project/Art/Models/Generated/AI",
  "blenderRecipePath": "Tools/BlenderAssetMCP/examples/solar_panel_ai_to_blender_pipeline.json",
  "pipelineLogPath": ".ai-asset-generation-mcp/logs/solar_panel_ai_to_blender_pipeline.json",
  "queueBlenderCommands": false
}
```

## Output Artifacts

- Generated asset path: `Assets/_Project/Art/Models/Generated/AI/XR_SolarPanel_AI.glb`
- Blender recipe: `Tools/BlenderAssetMCP/examples/solar_panel_ai_to_blender_pipeline.json`
- Pipeline log: `.ai-asset-generation-mcp/logs/solar_panel_ai_to_blender_pipeline.json`
- Unity-ready FBX: `Assets/_Project/Art/Models/Generated/Optimized/XR_SolarPanel_AI.fbx`
- Unity asset manifest: `Assets/_Project/Art/Models/Generated/Optimized/XR_SolarPanel_AI.asset_manifest.json`

## Quest Budget

- Max triangles: 10,000
- Max materials: 3
- Texture resolution: 1024
- Collider: required
- LODs: required
- Pivot: bottom center
- Export: FBX plus GLB preview

## Blender Execution

After the AI provider has produced and downloaded the GLB, queue the generated recipe with Blender Asset MCP:

```json
{
  "recipePath": "Tools/BlenderAssetMCP/examples/solar_panel_ai_to_blender_pipeline.json",
  "stopOnValidationError": true
}
```

Then process Blender commands:

```powershell
blender --background --python Tools/BlenderAssetMCP/blender/process_commands.py
```

The command processor only executes whitelisted Blender actions.

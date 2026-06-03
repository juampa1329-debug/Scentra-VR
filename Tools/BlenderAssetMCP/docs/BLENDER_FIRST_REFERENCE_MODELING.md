# Blender-First Reference Modeling

For this simulator, Blender is the primary modeling executor. External AI 3D APIs are optional accelerators, not the main path.

```mermaid
flowchart TD
  A["Reference image"] --> B["Codex describes asset intent"]
  B --> C["Blender Asset MCP recipe"]
  C --> D["Blender Python procedural modeling"]
  D --> E["Quest optimization"]
  E --> F["Collider generation"]
  F --> G["Pivot correction"]
  G --> H["LOD generation"]
  H --> I["Validation"]
  I --> J["Unity-ready FBX export"]
```

## First Implemented Tool

`model_solar_panel_from_reference`

This tool creates a controlled hard-surface solar panel model in Blender:

- aluminum front frame
- dark photovoltaic cell grid
- rear support frame
- junction box
- short DC cable leads
- reference provenance metadata

## Pipeline Recipe

`Tools/BlenderAssetMCP/examples/solar_panel_blender_reference_pipeline.json`

## Execution

Queue this recipe through `run_asset_pipeline_recipe`, then run:

```powershell
blender --background --python Tools/BlenderAssetMCP/blender/process_commands.py
```

Expected output:

`Assets/_Project/Art/Models/Generated/Optimized/XR_SolarPanel_Blender.fbx`

## Why This Is The Primary Path

- The model is deterministic.
- No provider lock-in.
- No arbitrary code execution.
- Industrial constraints stay under our control.
- Quest budgets are enforced before Unity import.
- The same pattern can be expanded to tools, cables, mounts, inverters, PPE, and training props.

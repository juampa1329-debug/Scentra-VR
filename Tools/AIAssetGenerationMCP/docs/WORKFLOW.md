# Asset Orchestration Flow

```mermaid
sequenceDiagram
  participant Codex
  participant AI as AI Asset Generation MCP
  participant Provider as Meshy/Tripo/Rodin
  participant Blender as Blender Asset MCP
  participant Unity as Unity Project

  Codex->>AI: classify_reference_image
  AI-->>Codex: assetType + confidence
  Codex->>AI: generate_asset_from_image
  AI->>Provider: create generation job
  Provider-->>AI: job id / optional download url
  AI-->>Codex: manifest path
  Codex->>AI: download_generated_asset
  AI->>Provider: download model
  AI->>Unity: write GLB/FBX
  Codex->>AI: send_to_blender_pipeline
  AI->>Blender: write whitelisted recipe JSON
  Codex->>Blender: run_asset_pipeline_recipe
  Blender->>Unity: export optimized FBX + manifest
```

## Recommended Quest Pipeline

1. Generate base model with `generate_asset_from_image` or `generate_asset_from_text`.
2. Download into `Assets/_Project/Art/Models/Generated/AI`.
3. Validate rough metrics using `validate_generated_mesh`.
4. Write Blender recipe using `send_to_blender_pipeline`.
5. Run Blender Asset MCP recipe.
6. Use Unity Asset Pipeline tools to create XR prefabs and validate import settings.

## Quest Budgets

Default target per interactable training prop:

- Triangles: 12k or less
- Materials: 3 or less
- Texture: 1024 max
- Collider: required
- LODs: required for medium/large assets


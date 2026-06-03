# Example Requests

## Generate From Image

```json
{
  "provider": "meshy",
  "imageUrl": "https://example.com/reference/solar-panel-clamp.jpg",
  "assetName": "PV_RailClamp_A",
  "assetType": "mount",
  "style": "hard_surface",
  "prompt": "Roof solar rail clamp for installation training, clean industrial geometry",
  "outputFormat": "glb",
  "questBudget": {
    "maxTriangles": 8000,
    "maxMaterials": 2,
    "textureResolution": "1024",
    "requireCollider": true,
    "requireLods": true
  }
}
```

## Generate From Text

```json
{
  "provider": "tripo",
  "assetName": "MC4_Connector_Male",
  "assetType": "dc_connector",
  "style": "industrial",
  "prompt": "Male MC4 solar DC connector, realistic training prop, black plastic body, metal contact detail, hard-surface model",
  "outputFormat": "glb"
}
```

## Blender Pipeline Recipe

```json
{
  "assetPath": "Assets/_Project/Art/Models/Generated/AI/MC4_Connector_Male.glb",
  "assetName": "MC4_Connector_Male",
  "sourceFormat": "glb",
  "recipeOutputPath": "Tools/BlenderAssetMCP/examples/mc4_ai_pipeline.json",
  "questBudget": {
    "maxTriangles": 5000,
    "maxMaterials": 2,
    "textureResolution": "1024",
    "requireCollider": true,
    "requireLods": true
  }
}
```

## Expected Response Shape

```json
{
  "queued": true,
  "job": {
    "provider": "meshy",
    "providerJobId": "018f...",
    "status": "queued",
    "assetName": "PV_RailClamp_A",
    "assetType": "mount"
  },
  "manifestPath": ".ai-asset-generation-mcp/manifests/...",
  "next": "Use download_generated_asset, then send_to_blender_pipeline."
}
```


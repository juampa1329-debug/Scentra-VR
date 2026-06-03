# Blender Asset MCP Examples

## Import FBX

```json
{
  "tool": "import_fbx",
  "arguments": {
    "sourcePath": "Assets/_Project/Art/Models/Raw/panel.fbx",
    "collectionName": "PV_Panel_Source",
    "scale": 1,
    "applyTransforms": true
  }
}
```

## Optimize Mesh

```json
{
  "tool": "optimize_mesh",
  "arguments": {
    "targetObject": "PV_Panel",
    "mergeByDistance": true,
    "mergeDistance": 0.001,
    "recalculateNormals": true,
    "removeLooseGeometry": true
  }
}
```

## Decimate For Quest

```json
{
  "tool": "decimate_mesh",
  "arguments": {
    "targetObject": "PV_Panel",
    "ratio": 0.45,
    "maxTriangles": 8000
  }
}
```

## Generate Collider

```json
{
  "tool": "generate_collider",
  "arguments": {
    "targetObject": "PV_Panel",
    "colliderType": "box",
    "outputName": "COL_PV_Panel"
  }
}
```

## Create LODs

```json
{
  "tool": "create_lods",
  "arguments": {
    "targetObject": "PV_Panel",
    "levels": [0.6, 0.3, 0.15],
    "namePrefix": "PV_Panel"
  }
}
```

## Generate Snap Points

```json
{
  "tool": "generate_snap_points",
  "arguments": {
    "targetObject": "PV_Panel_LOD0",
    "points": [
      {
        "name": "mount_left",
        "position": { "x": -0.5, "y": 0, "z": 0.25 },
        "rotationEuler": { "x": 0, "y": 0, "z": 0 }
      },
      {
        "name": "mount_right",
        "position": { "x": 0.5, "y": 0, "z": 0.25 },
        "rotationEuler": { "x": 0, "y": 0, "z": 0 }
      }
    ]
  }
}
```

## Export Unity Ready

```json
{
  "tool": "export_unity_ready",
  "arguments": {
    "outputDirectory": "Assets/_Project/Art/Models/Generated",
    "assetName": "PV_Panel_QuestReady",
    "exportFbx": true,
    "exportGlbPreview": true,
    "writeManifest": true
  }
}
```

## Run Pipeline Recipe

```json
{
  "tool": "run_asset_pipeline_recipe",
  "arguments": {
    "recipePath": "Tools/BlenderAssetMCP/examples/panel_quest_pipeline.json",
    "stopOnValidationError": true
  }
}
```

## Get Command Result

```json
{
  "tool": "get_command_result",
  "arguments": {
    "commandId": "00000000-0000-0000-0000-000000000000"
  }
}
```

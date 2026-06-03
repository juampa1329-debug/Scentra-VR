# Solar Support Structure Pipeline

The generated support structure is Blender-first and compatible with the generated panel `xr_solarpanel_blender`.

Reference basis:

- ground-mount systems use rails with steel pipes or mechanical tubing
- solar mounting rails are used for both roof and ground systems
- steel ground structures commonly use posts, rails, clamps, and bolted members

Pipeline:

1. Analyze reference geometry.
2. Model modular hard-surface rack in Blender.
3. Cleanup mesh and recalculate normals.
4. Generate UVs.
5. Optimize materials for Quest.
6. Correct pivots.
7. Generate collider.
8. Generate snap anchors.
9. Export FBX and GLB preview.
10. Convert to Unity XR prefab.

Output recipe:

`Tools/BlenderAssetMCP/examples/solar_support_structure_reference_pipeline.json`

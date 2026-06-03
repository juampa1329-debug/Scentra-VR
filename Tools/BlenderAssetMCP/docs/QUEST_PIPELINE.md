# Quest Optimization Pipeline

Recommended sequence:

```mermaid
flowchart TD
    Import["import_fbx/import_glb"]
    Apply["apply_transforms"]
    Clean["optimize_mesh"]
    Materials["reduce_materials"]
    Decimate["decimate_mesh"]
    Collider["generate_collider"]
    LOD["create_lods"]
    Pivot["fix_pivots"]
    Snap["generate_snap_points"]
    Validate["validate_asset"]
    Export["export_unity_ready"]

    Import --> Apply
    Apply --> Clean
    Clean --> Materials
    Materials --> Decimate
    Decimate --> Collider
    Collider --> LOD
    LOD --> Pivot
    Pivot --> Snap
    Snap --> Validate
    Validate --> Export
```

Default Quest targets:

```text
Single interactable tool: 1k-5k triangles
Solar panel assembly object: 5k-15k triangles
Large static environment prop: 5k-20k triangles with LODs
Material slots per asset: 1-4
Collider: primitive preferred, low-poly mesh only when necessary
Transforms: scale applied, rotation applied
Pivots: meaningful for XR grabbing/snapping
```

Unity export folder:

```text
Assets/_Project/Art/Models/Generated
```

Unity import follow-up:

1. Import generated FBX into Unity.
2. Create prefab under `Assets/_Project/Prefabs/Training/...`.
3. Add `TrainingObject`.
4. Add `XRGrabInteractable` if interactive.
5. Add snap/socket metadata from exported empties.


# Quest VR Asset Pipeline

Professional asset pipeline for Meta Quest 3 industrial VR simulators.

## Goals

```text
Import assets consistently.
Optimize meshes and textures for Quest.
Use mobile-friendly URP materials.
Generate primitive colliders.
Create LOD groups.
Generate Unity XR-ready prefabs.
Validate assets before they enter training scenes.
```

## Pipeline

```mermaid
flowchart TD
    Raw["Raw FBX / GLB / Textures"]
    Import["Unity AssetPostprocessor"]
    Materials["Quest Material Optimizer"]
    Collider["Collider Utility"]
    LOD["LOD Utility"]
    Prefab["XR Prefab Factory"]
    Validate["Quest Asset Validator"]
    Scene["Training Scene"]

    Raw --> Import
    Import --> Materials
    Materials --> Collider
    Collider --> LOD
    LOD --> Prefab
    Prefab --> Validate
    Validate --> Scene
```

## Import Rules

Assets under:

```text
Assets/_Project/Art
```

receive Quest defaults:

```text
Model:
  cameras/lights/animation off
  mesh optimization on
  mesh compression medium
  readable meshes off

Texture:
  mipmaps on
  streaming mipmaps on
  max size 1024
  Android ASTC 6x6
  compressed texture settings
```

## Unity Menus

```text
Scentra > Asset Pipeline > Create Quest Default Materials
Scentra > Asset Pipeline > Optimize Selected Materials For Quest
Scentra > Asset Pipeline > Create XR Grabbable Prefab From Selection
Scentra > Asset Pipeline > Create Static Quest Prefab From Selection
Scentra > Asset Pipeline > Validate Selected Quest Asset
```

## Prefab Output

```text
Static props:
  Assets/_Project/Prefabs/Environment/Workshop

Grabbable tools:
  Assets/_Project/Prefabs/Training/Tools
```

Generated grabbable prefabs include:

```text
TrainingObject
Rigidbody
XRGrabInteractable
QuestReadyGrabInteractable
XRGrabEventBridge
BoxCollider
LODGroup
QuestAssetManifestComponent
```

## Quest Optimization Targets

```text
Prefer 1-4 material slots per asset.
Use ASTC textures on Android.
Prefer primitive colliders.
Use LODGroup on visible complex assets.
Disable mesh read/write unless required.
Avoid realtime shadows for props.
Use URP Lit or Simple Lit with instancing enabled.
```

## Blender To Unity

Use Blender Asset MCP for heavy processing:

```text
decimate_mesh
generate_collider
create_lods
reduce_materials
export_unity_ready
```

Then Unity handles:

```text
import settings
mobile materials
XR prefab shell
collider validation
LOD validation
Quest prefab placement
```


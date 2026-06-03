# Blender To Unity XR Pipeline

```mermaid
flowchart TD
  A["Blender exported FBX/GLB"] --> B["AssetImportManager"]
  B --> C["XRPrefabGenerator"]
  C --> D["ColliderGenerator"]
  C --> E["XRInteractionConfigurator"]
  C --> F["SnapAnchorGenerator"]
  C --> G["QuestOptimizationConfigurator"]
  C --> H["AssetValidationSystem"]
  H --> I["GeneratedXrAssetRegistry"]
  C --> J["Quest-ready XR prefab"]
```

## Automatic Detection

Unity watches:

`Assets/_Project/Art/Models/Generated/Optimized`

Imported `.fbx`, `.glb`, and `.gltf` files are converted into prefabs under:

`Assets/_Project/Prefabs/Generated/XR`

## Manual Commands

- `Scentra > Asset Pipeline > Blender To Unity XR > Generate XR Prefab From Selected Model`
- `Scentra > Asset Pipeline > Blender To Unity XR > Process All Generated Models`
- `Scentra > Asset Pipeline > Blender To Unity XR > Configure Quest Physics Settings`

## Generated Components

- `TrainingObject`
- `Rigidbody`
- `BoxCollider`
- `XRGrabInteractable`
- `QuestReadyGrabInteractable`
- `XRGrabEventBridge`
- `QuestAssetManifestComponent`
- `SnapPoint` anchors

## Quest Defaults

- simple root box collider
- discrete collision detection
- interpolated rigidbody
- URP mobile-friendly materials
- shadows disabled on generated prefabs
- `XRInteractable` layer created automatically
- registry entry written to `GeneratedXrAssetRegistry`

# XR Interaction Toolkit Architecture

This layer defines reusable XR interaction components for industrial VR training. It does not implement gameplay procedure. It only emits simulation events from XR interactions.

## Design Principles

```text
Use XR Interaction Toolkit components as the physical interaction layer.
Keep simulator evaluation outside interactables.
Every meaningful interaction emits a SimulationEvent.
Prefer primitive colliders for Quest.
Use prefab composition instead of large inheritance trees.
Use stable TrainingObject.ObjectId for evaluation and analytics.
```

## Core Components

```text
TrainingObject
  Stable object identity and category.

QuestReadyGrabInteractable
  Adds Quest-friendly Rigidbody + XRGrabInteractable settings.

XRGrabEventBridge
  Emits object_grabbed and object_released.

InteractableTool
  Emits tool_used and wrong_tool_used.

SnapPoint
  Marker transform for authoring alignment positions.

SnapZone
  Trigger zone that validates accepted object, position, and rotation.

TrainingSocketInteractor
  XRSocketInteractor wrapper that emits object_socketed/object_unsocketed.

CableConnector
  Grabbable cable endpoint with polarity metadata.

CableSocket
  Trigger socket that emits cable_connected or polarity_error.

PanelInstallTarget
  Trigger target for panel installation and alignment validation.

TriggerValidationZone
  Generic trigger zone for safety/procedure validation.
```

## Prefab Architecture

```text
PF_Tool_Base
  TrainingObject
  Rigidbody
  Collider
  XRGrabInteractable
  QuestReadyGrabInteractable
  XRGrabEventBridge
  InteractableTool

PF_SnapZone_Base
  BoxCollider (trigger)
  SnapZone

PF_XRSocket_Base
  SphereCollider or BoxCollider
  XRSocketInteractor
  TrainingSocketInteractor

PF_CableConnector_Base
  TrainingObject
  Rigidbody
  Collider
  XRGrabInteractable
  QuestReadyGrabInteractable
  CableConnector

PF_CableSocket_Base
  Collider (trigger)
  CableSocket

PF_PanelInstallTarget_Base
  BoxCollider (trigger)
  PanelInstallTarget

PF_ValidationZone_Base
  BoxCollider (trigger)
  TriggerValidationZone
```

## Event Flow

```mermaid
flowchart TD
    Grab["XRGrabInteractable"]
    Socket["XRSocketInteractor"]
    Trigger["Trigger Zone"]
    Cable["Cable Socket"]
    Panel["Panel Install Target"]
    Bus["SimulationEventBus"]
    Eval["Evaluation / Analytics"]

    Grab --> Bus
    Socket --> Bus
    Trigger --> Bus
    Cable --> Bus
    Panel --> Bus
    Bus --> Eval
```

## Event Examples

```json
{
  "event": "object_grabbed",
  "objectId": "torque_wrench_01",
  "correct": true
}
```

```json
{
  "event": "object_snapped",
  "objectId": "solar_panel_01",
  "correct": true,
  "metadata": {
    "snap_zone_id": "panel_mount_snap_01"
  }
}
```

```json
{
  "event": "polarity_error",
  "objectId": "dc_positive_connector",
  "correct": false,
  "error": "reverse_polarity"
}
```

## Quest Optimization Rules

```text
Prefer BoxCollider, SphereCollider, CapsuleCollider.
Avoid MeshCollider for interactables.
Use Discrete collision for most grabbed objects.
Use ContinuousDynamic only for fast/small critical tools.
Keep Rigidbody mass realistic but stable.
Keep trigger zones simple.
Avoid per-frame validation; validate on XR events and trigger entry.
Use interaction layers to reduce interactor checks.
Disable unused interactor types per scene.
```

## Folder Placement

```text
Assets/_Project/Prefabs/XR/
  XR Origin/
  Interactors/

Assets/_Project/Prefabs/Training/
  Tools/
  SolarPanels/
  Cables/
  Mounts/
  Inverters/
  PPE/
```


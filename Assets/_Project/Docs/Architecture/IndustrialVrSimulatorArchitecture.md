# Industrial Educational VR Simulator Architecture

Project: Instalacion de Paneles VR

Scope: professional architecture foundation only. No gameplay implementation yet.

## Folder Structure

```text
Assets/_Project/
  Art/
    Materials/
    Models/
    Textures/
    VFX/
  Audio/
    Environment/
    Feedback/
    Tools/
  Prefabs/
    XR/
      XR Origin/
      Interactors/
    Training/
      SolarPanels/
      Mounts/
      Cables/
      Inverters/
      PPE/
      Tools/
    Environment/
      Rooftop/
      Workshop/
    UI/
      WorldSpace/
      WristUI/
      InstructorPanel/
    Systems/
  Scenes/
    Boot/
    Training/
    TestScenes/
  ScriptableObjects/
    TrainingModules/
    ProcedureDefinitions/
    AssessmentProfiles/
    ToolDefinitions/
    ErrorDefinitions/
    FeedbackRules/
    AnalyticsSchemas/
  Scripts/
    Runtime/
      Core/
      XR/
      Events/
      Interactions/
      Procedure/
      Assessment/
      Feedback/
      Logging/
      Analytics/
      Reports/
      Data/
      StateMachine/
      Utilities/
    Editor/
      Configuration/
      TrainingAuthoring/
      ValidationTools/
  Settings/
    XR/
    Rendering/
    Addressables/
  Tests/
    EditMode/
    PlayMode/
```

## Main Managers

```text
AppBootstrapper
  Registers services and connects scene-level managers.

TrainingSessionRuntime
  Owns SimulationEventBus and SimulationClock.

XRInteractionLayerManager
  Boundary for XR rig, interactors, controller workflow, and future hand support.

ProcedureManager
  Observes events and coordinates procedural validation.

AssessmentManager
  Observes events and collects assessment evidence.

FeedbackManager
  Observes events and routes UI, haptic, audio, and instructor feedback.

SessionLoggerManager
  Observes events and persists session history.

AnalyticsManager
  Observes events and aggregates metrics.

ReportManager
  Generates learner/instructor/future LMS reports.
```

## Scene Architecture

```text
Boot Scene
  SYS_AppBootstrapper
  SYS_TrainingSessionRuntime
  SYS_ServiceRegistry source
  Global configuration

Training Scene
  XR Origin
  Environment
  Training prefabs
  Procedure module reference
  Feedback UI

Test Scenes
  InteractionSandbox
  EvaluationSandbox
  PerformanceSandbox
```

Current minimum scene:

```text
Assets/_Project/Scenes/Training/SCN_InstalacionPanelesVR_MVP.unity
```

## Prefab Architecture

```text
PF_XROrigin_Quest
  XR Origin
  Controller interactors
  Locomotion providers
  Input Action references

PF_TrainingObject_Base
  TrainingObject
  stable ObjectId
  collider boundary
  optional Rigidbody

PF_Grabbable_Base
  XRGrabInteractable
  Rigidbody
  TrainingObject
  XRGrabEventBridge

PF_SnapZone_Base
  trigger collider
  accepted ObjectId
  snap validation metadata

PF_Tool_Base
  XRGrabInteractable
  TrainingObject
  tool definition reference

PF_UI_WristFeedback
  step status
  warnings
  hint trigger
```

## Event-Driven Architecture

```mermaid
flowchart TD
    XR["XR Interaction Layer"]
    BUS["SimulationEventBus"]
    PROC["ProcedureManager"]
    ASSESS["AssessmentManager"]
    FEED["FeedbackManager"]
    LOG["SessionLoggerManager"]
    ANA["AnalyticsManager"]
    MCP["Simulation Evaluation MCP Bridge"]

    XR --> BUS
    BUS --> PROC
    BUS --> ASSESS
    BUS --> FEED
    BUS --> LOG
    BUS --> ANA
    BUS --> MCP
```

All meaningful VR actions must emit `ISimulationEvent`.

Example:

```json
{
  "event": "panel_placed",
  "correct": true,
  "objectId": "solar_panel_01",
  "time": 82.4
}
```

## Procedural Architecture

Authoring objects:

```text
TrainingModuleDefinition
  module id
  display name
  ordered ProcedureStepDefinition list
  assessment profile

ProcedureStepDefinition
  step id
  order
  required event types
  forbidden event types
  required previous steps
  safety critical flag
```

Runtime:

```text
ProcedureManager
  subscribes to SimulationEventBus
  evaluates current procedure progress
  emits procedural status/error events later
```

No step logic should live inside interactable objects.

## Evaluation Architecture

Authoring objects:

```text
AssessmentProfile
  safety weight
  procedure weight
  precision weight
  time weight
  time thresholds
  hint penalty

ErrorDefinition
  error code
  severity
  learner message
  instructor message
  score penalty
  blocks progression
```

Runtime:

```text
AssessmentManager
  observes event stream
  tracks evidence
  delegates scoring/reporting to Simulation Evaluation MCP
```

Scoring categories:

```text
Safety     40%
Procedure  30%
Precision  20%
Time       10%
```

## Analytics Architecture

Authoring:

```text
AnalyticsSchemaDefinition
  tracked event types
  tracked metric names
```

Runtime:

```text
AnalyticsManager
  observes event stream
  aggregates session metrics
  exports through Simulation Evaluation MCP
```

Analytics examples:

```text
completion time
step duration
hint count
procedural error count
safety violation count
most common error codes
retry count
precision deviation
```

## ScriptableObjects

```text
ProcedureStepDefinition
TrainingModuleDefinition
AssessmentProfile
ErrorDefinition
FeedbackRuleDefinition
AnalyticsSchemaDefinition
```

These keep the simulator data-driven and allow multiple modules, scenarios, and procedures without rewriting runtime systems.

## Quest Optimization

Rendering:

```text
URP mobile pipeline
Vulkan preferred
Linear color
single-pass/multiview OpenXR path
HDR off
opaque texture off
depth texture off unless needed
MSAA conservative
baked lighting
few realtime lights
```

Assets:

```text
low-poly meshes
LOD groups
primitive colliders
texture atlases
compressed textures
mobile shaders
few material slots
```

Runtime:

```text
event-driven validation
avoid per-frame rule checks
pool repeated feedback UI
keep physics layers narrow
disable unused interactors
```

## Design Rules

```text
No monolithic scripts.
No procedure logic inside XR objects.
No scoring inside interactables.
Use ScriptableObjects for authoring.
Use events for cross-system communication.
Use managers as boundaries, not god objects.
Keep future LMS, multiplayer, and AI instructor integrations behind adapters.
```


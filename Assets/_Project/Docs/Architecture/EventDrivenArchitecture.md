# Event-Driven Architecture

Every meaningful XR interaction emits a `SimulationEvent`.

## Core Components

```text
ISimulationEvent
  Stable event contract consumed by procedure, assessment, feedback, logging, analytics, and MCP bridge.

SimulationEvent
  Immutable runtime event implementation.

SimulationEventPayload
  Serializable payload model for typed creation and future network/analytics adapters.

SimulationEventBus
  In-memory publish/subscribe bus.

SimulationEventTypes
  Stable event name catalog.

SimulationEventFactory
  Creates events with runtime time source.

SimulationEventListener
  MonoBehaviour listener with UnityEvent callback.

SimulationEventLogger
  Writes analytics-compatible JSON lines.

SimulationEventDebugEmitter
  Runtime debug event emitter.

SimulationEventDebugWindow
  Editor test tool.
```

## Event Examples

```json
{
  "event": "object_grabbed",
  "actorId": "student",
  "objectId": "solar_panel_01",
  "correct": true,
  "time": 14.2
}
```

```json
{
  "event": "cable_connected",
  "actorId": "student",
  "objectId": "dc_cable_positive_01",
  "correct": false,
  "error": "reverse_polarity",
  "time": 124.5,
  "metadata": {
    "socket_id": "inverter_positive_socket"
  }
}
```

## Flow

```mermaid
flowchart TD
    XR["XR Interactable / Zone / Tool"]
    Factory["SimulationEventFactory"]
    Bus["SimulationEventBus"]
    Listener["SimulationEventListener"]
    Logger["SimulationEventLogger"]
    Procedure["ProcedureManager"]
    Assessment["AssessmentManager"]
    Analytics["AnalyticsManager"]
    Eval["Simulation Evaluation MCP Bridge"]

    XR --> Factory
    Factory --> Bus
    Bus --> Listener
    Bus --> Logger
    Bus --> Procedure
    Bus --> Assessment
    Bus --> Analytics
    Bus --> Eval
```

## Rules

```text
Interactables publish events only.
Interactables do not calculate score.
Interactables do not validate procedure.
Listeners can be added without changing publishers.
Event names use snake_case.
Every event carries stable actorId/objectId/time.
Analytics uses JSON-compatible payloads.
```

## Debug Menus

```text
Scentra > Events > Event Debug Tools
Scentra > Events > Add Event Logger And Debug Emitter
```


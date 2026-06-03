# XR Industrial Platform Architecture

## Goal

This project is now structured as a reusable XR industrial training platform. The solar installation simulator is the first production module, while the platform layer supports future modules for industrial maintenance, electrical training, and safety training.

## Runtime Layers

1. Platform
   - `XRIndustrialPlatformRuntime`
   - `PlatformPluginRegistry`
   - `SimulationModuleDefinition`
   - `ScenarioDefinition`
   - `PlatformServiceHub`

2. Core Services
   - event bus
   - session runtime
   - service registry

3. Domain Systems
   - XR interactions
   - procedure validation
   - assessment
   - analytics
   - safety
   - tools
   - electrical
   - AI instructor
   - LMS/certification

4. Simulation Modules
   - solar training
   - industrial maintenance
   - electrical training
   - safety training

## Plugin Model

Each simulator is represented by a `SimulationModuleDefinition` asset. A module declares:

- module id
- display name
- industry domain
- required platform capabilities
- scenarios
- procedures
- optional asset registry

The central registry is:

`Assets/_Project/ScriptableObjects/Platform/XRIndustrialPlatformRegistry.asset`

## Adding A New Simulator

1. Create a `ScenarioDefinition`.
2. Create a `SimulationModuleDefinition`.
3. Add required capabilities.
4. Add procedure ScriptableObjects.
5. Register generated XR assets.
6. Add the module to `PlatformPluginRegistry`.
7. Build a scene with `SYS_TrainingSessionRuntime`.

## Design Rules

- Every XR interaction emits an event.
- Procedure logic consumes events, not object references.
- Evaluation consumes event evidence.
- Analytics observes all events.
- LMS exports only finalized evaluation data.
- Modules must not depend on solar-specific classes unless they are part of the solar module.

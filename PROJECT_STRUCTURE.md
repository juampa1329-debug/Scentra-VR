# Project Structure

## High-Level Layout

- `Assets/_Project/Scripts/Runtime/Core`: bootstrapping, service access, session runtime
- `Assets/_Project/Scripts/Runtime/Platform`: module and scenario platform layer
- `Assets/_Project/Scripts/Runtime/XR`: XR platform-facing systems
- `Assets/_Project/Scripts/Runtime/Interactions`: reusable interaction components
- `Assets/_Project/Scripts/Runtime/Procedure`: multi-step training flow
- `Assets/_Project/Scripts/Runtime/Assessment`: scoring and grading
- `Assets/_Project/Scripts/Runtime/Analytics`: metrics, export, heatmaps
- `Assets/_Project/Scripts/Runtime/Safety`: hazard and industrial safety logic
- `Assets/_Project/Scripts/Runtime/LMS`: persistence, history, certification, exports
- `Assets/_Project/Scripts/Runtime/AIInstructor`: contextual instructor behavior
- `Assets/_Project/Scripts/Runtime/AssetPipeline`: Quest prefab and generated asset registry
- `Assets/_Project/Scripts/Editor`: setup and automation tools

## Structural Recommendations

1. New industries should register as modules, not as parallel one-off scenes.
2. New training loops should reuse procedure and evaluation layers before adding new managers.
3. If a feature depends on a specific scene object name, move that dependency into a scenario definition or installer.
4. Keep generated content and hand-authored runtime logic clearly separated.

## Current Leading Scenario

- Module: `solar_training`
- Scenario: `solar_installation_vr_full`
- Scene: `Assets/_Project/Scenes/Training/SCN_InstalacionPanelesVR_MVP.unity`

## Data-Driven Runtime Assets

- Solar procedure: `Assets/_Project/ScriptableObjects/ProcedureDefinitions/SolarInstallation/PRC_SolarInstallationIndustrial.asset`
- Solar assessment: `Assets/_Project/ScriptableObjects/AssessmentProfiles/ASP_SolarInstallationIndustrial.asset`
- Regression tests: `Assets/_Project/Tests/EditMode/Editor/SolarPlatformRegressionTests.cs`

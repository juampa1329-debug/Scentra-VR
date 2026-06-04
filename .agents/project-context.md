# Project Context

## Product

Scentra VR is an industrial XR training platform built in Unity 6 LTS for Meta Quest 3. The current flagship simulator trains solar panel installation with procedural guidance, scoring, safety validation, analytics, reporting, and certification readiness.

## Platform Goal

Turn the current solar simulator into a reusable enterprise XR platform for:

- solar training
- electrical training
- industrial maintenance
- safety training

## Current Runtime Pillars

- XR interaction
- procedure execution
- evaluation and scoring
- safety validation
- analytics and reporting
- LMS and certification
- AI instructor
- asset pipeline and prefab automation
- platform and module registry

## Repository Zones

- `Assets/_Project/Scripts/Runtime`: runtime platform code
- `Assets/_Project/Scripts/Editor`: editor automation and scene installers
- `Assets/_Project/Scenes`: training scenes
- `Assets/_Project/Prefabs`: reusable XR and scenario prefabs
- `Assets/_Project/ScriptableObjects`: module, scenario, rule, and platform assets
- `Assets/_Project/Docs`: architecture documentation
- `.unity-xr-mcp`: MCP work for Unity XR automation
- `.blender-asset-mcp`: MCP work for Blender automation
- `.simulation-evaluation-mcp`: MCP work for evaluation workflows
- `.ai-asset-generation-mcp`: MCP work for AI asset generation workflows

## Architecture Direction

The project should behave like a platform, not like a single scene:

- one shared runtime contract
- module-specific scenarios
- reusable evaluation stack
- data-driven procedural rules
- Quest-first asset and interaction budgets

## Non-Negotiables

1. Every meaningful XR interaction emits an event.
2. Scenario logic must stay data-driven where possible.
3. No monolithic manager should own unrelated domains.
4. Mobile VR performance constraints are design constraints, not polish tasks.
5. Evaluation, analytics, and certification must remain decoupled from presentation.

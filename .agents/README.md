# Specialized Agents

This folder defines the working roles for the XR industrial training platform.

Use these agents as responsibility boundaries, not as silos. A feature can involve more than one agent, but one agent should always lead the change.

## Agent Index

- `project-context.md`: global mission, scope, and architecture baseline
- `platform-architect.md`: runtime platform, module boundaries, service contracts
- `xr-interaction-engineer.md`: XR interaction, physics, grab, sockets, Quest interaction fidelity
- `procedure-evaluation-engineer.md`: procedure flow, scoring, analytics, reporting
- `asset-pipeline-engineer.md`: Blender, AI asset generation, import, prefab generation
- `safety-certification-engineer.md`: industrial safety, LMS, certification, persistence
- `quest-performance-qa.md`: performance budgets, profiling, test gates, regression checks

## Collaboration Rules

1. Changes must preserve event-driven flow.
2. Procedure logic cannot be embedded directly in interactables if it belongs in validators or managers.
3. Evaluation logic cannot depend on UI state.
4. XR prefabs must remain Quest-ready by default.
5. New systems must register through the shared runtime service layer.
6. Any scenario-specific logic must stay behind module or scenario boundaries.

## Delivery Rule

Every feature branch should answer four questions:

1. Which agent leads this change?
2. Which runtime systems are affected?
3. Which events are emitted or consumed?
4. How is the change validated in Editor and in Quest?

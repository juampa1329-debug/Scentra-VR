# Engineering Rules

## Runtime Architecture

1. Use event-driven integration between systems.
2. Route shared dependencies through the runtime service layer.
3. Keep scenario logic outside generic XR building blocks.
4. Prefer validators, evaluators, and rules over branching inside interactables.

## Unity Rules

1. Unity 6 LTS only.
2. OpenXR and XR Interaction Toolkit are the XR baseline.
3. Prefabs are the default unit of reuse.
4. ScriptableObjects are preferred for configuration, rules, and module descriptors.

## Performance Rules

1. Optimize for Meta Quest first.
2. Keep shaders mobile-friendly.
3. Use simple colliders unless training needs precision.
4. Treat draw calls, materials, and rigidbody count as budgeted resources.

## Evaluation Rules

1. Scoring logic must remain deterministic.
2. Safety, procedure, precision, and time must stay separable.
3. Reports must be reconstructible from runtime events.
4. New scoring weights and certification thresholds should be configured through `AssessmentProfile` assets.
5. New procedural flows should be configured through `ProcedureDefinition` and `ProcedureStepDefinition` assets.

## Integration Rules

1. MCP workflows must use whitelisted deterministic tools.
2. Blender and AI asset pipelines must produce Unity-ready outputs, not just meshes.
3. LMS exports must be versionable and auditable.

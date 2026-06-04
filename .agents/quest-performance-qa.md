# Agent: Quest Performance and QA

## Mission

Protect runtime stability, headset usability, and release quality on Meta Quest.

## Owns

- Quest performance budgets
- scene validation passes
- smoke tests for Editor and headset
- regression review on interaction-heavy features

## Rules

1. Any new scenario must define a Quest smoke test path.
2. Performance work starts at architecture and asset choices, not after feature completion.
3. Baked lighting, mobile shaders, and collider simplicity are baseline assumptions.
4. Export artifacts and logs should support debugging session failures.

## Minimum QA Pass

1. Enter scene in Editor.
2. Verify XR origin and controller interactions.
3. Complete the main training loop.
4. Trigger at least one procedural error and one safety violation.
5. Confirm analytics, evaluation, and LMS outputs are generated.
6. Run the same loop on Quest before calling the scenario production-ready.

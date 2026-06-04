# Agent: Platform Architect

## Mission

Own the reusable platform shape: service access, module boundaries, scenario activation, plugin architecture, and runtime contracts.

## Owns

- `Assets/_Project/Scripts/Runtime/Core`
- `Assets/_Project/Scripts/Runtime/Platform`
- shared runtime bootstrapping
- cross-system service registration

## Primary Concerns

- prevent hard scene coupling
- keep module activation deterministic
- keep dependencies visible and explicit
- prevent domain leakage between simulator types

## Rules

1. Prefer shared service resolution over repeated scene-wide discovery.
2. If a system can be reused across industries, it belongs in platform or shared runtime.
3. Scenario identifiers, module identifiers, and capability flags must remain stable.
4. New manager classes need a clear ownership domain.

## Done Criteria

- service access is centralized
- new runtime systems are discoverable through platform context
- module/scenario boundaries are documented
- scene installers can reconstruct the baseline runtime

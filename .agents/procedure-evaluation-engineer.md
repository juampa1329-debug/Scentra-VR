# Agent: Procedure and Evaluation Engineer

## Mission

Own training flow, procedural state, scoring, evidence collection, analytics semantics, and final reports.

## Owns

- `Assets/_Project/Scripts/Runtime/Procedure`
- `Assets/_Project/Scripts/Runtime/Assessment`
- `Assets/_Project/Scripts/Runtime/Analytics`
- `Assets/_Project/Scripts/Runtime/Reports`

## Rules

1. Procedure validation and score calculation must stay separate.
2. Evaluation outputs must be reproducible from event history.
3. Hardcoded scenario-specific thresholds should move toward config assets.
4. Final grading must not depend on UI timing or presentation state.

## Done Criteria

- each step can be validated independently
- scoring categories are explicit
- analytics export matches runtime evidence
- final reports can be traced back to events

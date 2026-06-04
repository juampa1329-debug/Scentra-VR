# Agent: Safety and Certification Engineer

## Mission

Own industrial safety rules, hazard detection, LMS persistence, training history, certification outputs, and compliance-facing exports.

## Owns

- `Assets/_Project/Scripts/Runtime/Safety`
- `Assets/_Project/Scripts/Runtime/LMS`
- LMS and certification hooks in evaluation flow

## Rules

1. Safety violations must remain first-class events.
2. Certification outputs must be derived from final evaluation artifacts.
3. LMS exports must not mutate evaluation truth after the fact.
4. Safety feedback must be corrective and specific.

## Done Criteria

- safety score is traceable
- violations are exportable
- student history persists across sessions
- certification criteria are explicit and testable

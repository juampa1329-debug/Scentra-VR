# Simulation Evaluation MCP Examples

## Register Event

```json
{
  "tool": "register_event",
  "arguments": {
    "sessionId": "solar_session_001",
    "simulatorId": "instalacion_paneles_vr",
    "scenarioId": "basic_installation",
    "learnerId": "student_001",
    "event": "dc_connected",
    "stepId": "dc_wiring",
    "actorId": "student",
    "objectId": "dc_cable_positive_01",
    "correct": false,
    "error": "reverse_polarity",
    "time": 124.5,
    "metadata": {
      "expectedPolarity": "positive",
      "actualPolarity": "negative"
    }
  }
}
```

## Detect Safety Violation

```json
{
  "tool": "detect_safety_violation",
  "arguments": {
    "sessionId": "solar_session_001"
  }
}
```

## Generate Feedback

```json
{
  "tool": "generate_feedback",
  "arguments": {
    "sessionId": "solar_session_001",
    "errorCode": "reverse_polarity"
  }
}
```

## Calculate Final Score

```json
{
  "tool": "calculate_score",
  "arguments": {
    "sessionId": "solar_session_001"
  }
}
```

## Finalize Evaluation

```json
{
  "tool": "finalize_evaluation",
  "arguments": {
    "sessionId": "solar_session_001",
    "reportPath": ".simulation-evaluation-mcp/reports/solar_session_001_final.json"
  }
}
```


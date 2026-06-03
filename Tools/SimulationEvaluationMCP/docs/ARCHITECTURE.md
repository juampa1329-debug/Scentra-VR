# Simulation Evaluation MCP Architecture

## Folder Structure

```text
Tools/SimulationEvaluationMCP/
  src/
    server.ts
    schemas/
      toolSchemas.ts
    models/
      types.ts
    storage/
      sessionStore.ts
      configLoader.ts
      safePaths.ts
    procedure/
      procedureEngine.ts
      errorDetection.ts
    scoring/
      scoringEngine.ts
    analytics/
      analyticsEngine.ts
    feedback/
      feedbackEngine.ts
    reports/
      reportGenerator.ts
    tools/
      registerTools.ts
    logging/
      logger.ts
  configs/
  docs/
  examples/
```

## Event Format

```json
{
  "eventId": "uuid",
  "sessionId": "solar_training_session_001",
  "event": "dc_connected",
  "correct": false,
  "error": "reverse_polarity",
  "time": 124.5,
  "actorId": "student",
  "objectId": "dc_cable_positive_01",
  "metadata": {
    "expectedPolarity": "positive",
    "actualPolarity": "negative"
  }
}
```

## Scoring

Weights are profile-driven:

```json
{
  "weights": {
    "safety": 0.4,
    "procedure": 0.3,
    "precision": 0.2,
    "time": 0.1
  }
}
```

The scoring engine calculates:

- safety score
- procedure score
- precision score
- time score
- final weighted score
- pass/fail
- error counts
- hints used

## Procedure Validation

Procedure definitions are JSON:

```json
{
  "stepId": "dc_wiring",
  "order": 5,
  "requiredEvents": ["dc_connected"],
  "dependsOn": ["panel_placement"],
  "safetyCritical": true
}
```

This allows multiple simulators and multiple scenarios without changing MCP code.

## Reporting Pipeline

```mermaid
sequenceDiagram
    participant Unity
    participant MCP
    participant Store
    participant Engine
    participant Report

    Unity->>MCP: register_event
    MCP->>Store: append event
    Unity->>MCP: detect_safety_violation
    MCP->>Engine: evaluate rules
    MCP->>Store: append errors
    Unity->>MCP: finalize_evaluation
    MCP->>Engine: calculate score
    MCP->>Report: write JSON report
```

## Offline Unity Queue

For simulator runtime use, Unity does not need a live stdio MCP process. The Unity bridge writes command envelopes:

```json
{
  "id": "command-guid",
  "action": "register_event",
  "createdAt": "2026-05-17T20:00:00.000Z",
  "protocolVersion": "simulation-evaluation-mcp.v1",
  "payload": {
    "sessionId": "solar_session_001",
    "event": "panel_placed",
    "correct": true,
    "time": 82.4
  }
}
```

Then run:

```bash
npm run process
```

This keeps runtime event capture decoupled from scoring execution and works well for offline Quest training sessions.

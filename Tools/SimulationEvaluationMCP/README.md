# Simulation Evaluation MCP

Professional MCP server for procedural evaluation, scoring, analytics, and reporting in industrial XR training simulators.

Target use:

- Unity XR training simulators
- Meta Quest industrial education
- automated scoring
- procedural validation
- safety violation tracking
- LMS and AI instructor integration boundaries

## Architecture

```mermaid
flowchart TD
    Unity["Unity XR Simulator"]
    MCP["Simulation Evaluation MCP"]
    Events["Session Event Store"]
    Procedure["Procedural Validation Engine"]
    Errors["Error Detection"]
    Score["Scoring Engine"]
    Feedback["Feedback Engine"]
    Analytics["Analytics Export"]
    Reports["Report Generator"]
    LMS["Future LMS Adapter"]
    AI["Future AI Instructor"]

    Unity --> MCP
    MCP --> Events
    Events --> Procedure
    Events --> Errors
    Procedure --> Score
    Errors --> Score
    Score --> Reports
    Events --> Analytics
    Errors --> Feedback
    Reports -.future.-> LMS
    Feedback -.future.-> AI
```

## Tools

- `register_event`
- `validate_step`
- `validate_procedure`
- `register_error`
- `calculate_score`
- `calculate_time_score`
- `calculate_safety_score`
- `generate_report`
- `export_analytics`
- `generate_session_log`
- `detect_procedural_error`
- `detect_safety_violation`
- `generate_feedback`
- `finalize_evaluation`

## Data-Driven Configs

Default configs are examples, not hardcoded logic:

- [default_scoring_profile.json](</C:/Scentra VR/Tools/SimulationEvaluationMCP/configs/default_scoring_profile.json>)
- [solar_installation_procedure.json](</C:/Scentra VR/Tools/SimulationEvaluationMCP/configs/solar_installation_procedure.json>)
- [default_error_rules.json](</C:/Scentra VR/Tools/SimulationEvaluationMCP/configs/default_error_rules.json>)

Each simulator can provide its own scoring profile, procedure definition, and error rules.

## Storage

```text
.simulation-evaluation-mcp/
  sessions/
  reports/
  analytics/
  logs/
```

## Unity Integration

Unity runtime bridge:

[SimulationEvaluationMcpBridge.cs](</C:/Scentra VR/Assets/_Project/Scripts/Runtime/Evaluation/SimulationEvaluationMcpBridge.cs>)

It subscribes to `SimulationEventBus` and writes commands to:

```text
.simulation-evaluation-mcp/commands
```

Process queued Unity events:

```bash
cd Tools/SimulationEvaluationMCP
npm run build
npm run process
```

The processor writes results to:

```text
.simulation-evaluation-mcp/results
```

## Development

```bash
npm install
npm run build
npm run start
```

Set `SIM_EVAL_PROJECT_ROOT` if launching outside the project root.

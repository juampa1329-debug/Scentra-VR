# Evaluation Architecture

The evaluation system listens to the simulation event stream and calculates learner performance without coupling scoring logic to XR interactables.

## Components

```text
EvaluationManager
  Runtime facade. Records events, registers errors, finalizes evaluation, writes reports and analytics.

ScoringEngine
  Calculates weighted final score from category evaluators.

SafetyEvaluator
  Scores safety from safety violations and critical errors.

ProcedureEvaluator
  Scores procedural progress and procedure errors.

PrecisionEvaluator
  Scores alignment/precision-related errors.

TimeEvaluator
  Scores completion time against target and maximum thresholds.

EvaluationReportGenerator
  Generates JSON report.

EvaluationAnalyticsExporter
  Exports analytics-compatible JSON.
```

## Score Categories

```text
Safety     40%
Procedure  30%
Precision  20%
Time       10%
```

Weights are configured in `AssessmentProfile`.

## Event Flow

```mermaid
flowchart TD
    XR["XR Interactions"]
    Bus["SimulationEventBus"]
    Evaluation["EvaluationManager"]
    Scoring["ScoringEngine"]
    Report["EvaluationReportGenerator"]
    Analytics["EvaluationAnalyticsExporter"]

    XR --> Bus
    Bus --> Evaluation
    Evaluation --> Scoring
    Scoring --> Report
    Scoring --> Analytics
```

## Report Output

Reports are written under:

```text
Application.persistentDataPath/EvaluationReports
```

Generated files:

```text
{sessionId}_report.json
{sessionId}_analytics.json
```

## Design Rules

```text
Interactables emit events only.
EvaluationManager observes events.
ScoringEngine owns score calculation.
Evaluators own one category each.
AssessmentProfile owns weights and penalties.
ReportGenerator owns JSON formatting.
```


using System.IO;
using Scentra.PanelesVR.Analytics;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Data;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Reports;
using UnityEngine;

namespace Scentra.PanelesVR.Assessment
{
    public sealed class EvaluationManager : MonoBehaviour
    {
        [SerializeField] private string sessionId = "local_vr_session";
        [SerializeField] private string simulatorId = "solar_installation_vr";
        [SerializeField] private string scenarioId = "panel_installation_mvp";
        [SerializeField] private AssessmentProfile profile;
        [SerializeField] private bool autoFinalizeOnSessionCompleted = true;
        [SerializeField] private string reportDirectory = "EvaluationReports";

        private readonly AssessmentEvidence _evidence = new();
        private readonly ScoringEngine _scoringEngine = new();
        private readonly FinalReportGenerator _finalReportGenerator = new();
        private readonly AnalyticsExporter _analyticsExporter = new();

        public AssessmentResult CurrentResult { get; private set; }

        private void OnEnable()
        {
            if (TrainingSessionRuntime.Instance != null)
                TrainingSessionRuntime.Instance.EventBus.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnDisable()
        {
            if (TrainingSessionRuntime.Instance != null)
                TrainingSessionRuntime.Instance.EventBus.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        public AssessmentResult FinalizeEvaluation()
        {
            EnsureProfile();
            CurrentResult = CalculateCurrentScore();
            ExportEvaluationPackage(CurrentResult);
            PublishFinalized(CurrentResult);
            Debug.Log(FormatFinalScore(CurrentResult));
            return CurrentResult;
        }

        public AssessmentResult CalculateCurrentScore()
        {
            EnsureProfile();
            CurrentResult = _scoringEngine.Calculate(_evidence, profile);
            return CurrentResult;
        }

        public void RegisterError(string errorCode, string eventType, string stepId, float time, string objectId, ErrorSeverity severity)
        {
            _evidence.RecordError(new ErrorRecord
            {
                ErrorCode = errorCode,
                EventType = eventType,
                StepId = stepId,
                Time = time,
                ObjectId = objectId,
                Severity = severity
            });
        }

        private void OnSimulationEvent(ISimulationEvent evt)
        {
            _evidence.RecordEvent(evt);

            if (!string.IsNullOrWhiteSpace(evt.ErrorCode) || evt.Correct == false)
            {
                RegisterError(
                    string.IsNullOrWhiteSpace(evt.ErrorCode) ? "incorrect_action" : evt.ErrorCode,
                    evt.EventType,
                    evt.StepId,
                    evt.Time,
                    evt.ObjectId,
                    SeverityFor(evt));
            }

            if (evt.EventType == SimulationEventTypes.SessionCompleted && autoFinalizeOnSessionCompleted)
                FinalizeEvaluation();
        }

        private void ExportEvaluationPackage(AssessmentResult result)
        {
            var directory = Path.Combine(Application.persistentDataPath, reportDirectory);
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, $"{sessionId}_final_report.json"), _finalReportGenerator.GenerateJson(result, _evidence, sessionId, simulatorId, scenarioId));
            File.WriteAllText(Path.Combine(directory, $"{sessionId}_analytics.json"), _analyticsExporter.ExportJson(result, _evidence, sessionId, simulatorId, scenarioId));
            File.WriteAllText(Path.Combine(directory, $"{sessionId}_session_log.json"), _finalReportGenerator.GenerateSessionLogJson(_evidence, sessionId));
            File.WriteAllText(Path.Combine(directory, $"{sessionId}_procedural_metrics.json"), _finalReportGenerator.GenerateProceduralMetricsJson(result, sessionId));
            File.WriteAllText(Path.Combine(directory, $"{sessionId}_error_report.json"), _finalReportGenerator.GenerateErrorReportJson(result, sessionId));
        }

        private void PublishFinalized(AssessmentResult result)
        {
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.EvaluationFinalized,
                "evaluation",
                result.Passed,
                result.Passed ? null : "final_score_below_passing",
                metadata: new System.Collections.Generic.Dictionary<string, string>
                {
                    { "safety_score", result.SafetyScore.ToString("0.0") },
                    { "procedure_score", result.ProcedureScore.ToString("0.0") },
                    { "precision_score", result.PrecisionScore.ToString("0.0") },
                    { "time_score", result.TimeScore.ToString("0.0") },
                    { "final_score", result.FinalScore.ToString("0.0") },
                    { "grade", result.Grade }
                }));
        }

        private static string FormatFinalScore(AssessmentResult result)
        {
            return $"Safety Score: {result.SafetyScore:0.0}\n" +
                   $"Procedure Score: {result.ProcedureScore:0.0}\n" +
                   $"Precision Score: {result.PrecisionScore:0.0}\n" +
                   $"Time Score: {result.TimeScore:0.0}\n" +
                   $"FINAL GRADE: {result.FinalScore:0.0}/100";
        }

        private void EnsureProfile()
        {
            if (profile != null)
                return;

            profile = ScriptableObject.CreateInstance<AssessmentProfile>();
        }

        private static ErrorSeverity SeverityFor(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.SafetyViolation || evt.EventType == SimulationEventTypes.PolarityError)
                return ErrorSeverity.Critical;

            if (evt.EventType == SimulationEventTypes.ProcedureError)
                return ErrorSeverity.Major;

            return ErrorSeverity.Minor;
        }
    }
}

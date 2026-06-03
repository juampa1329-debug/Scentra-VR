using System.Collections.Generic;
using System.IO;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Analytics
{
    public sealed class AnalyticsManager : MonoBehaviour
    {
        [SerializeField] private AnalyticsSchemaDefinition schema;
        [SerializeField] private string exportDirectory = "AnalyticsReports";
        [SerializeField] private bool exportOnSessionCompleted = true;

        private readonly SessionTracker _sessionTracker = new();
        private readonly ErrorAnalyticsSystem _errorAnalytics = new();
        private readonly PerformanceMetricsEngine _performanceMetrics = new();
        private readonly HeatmapGenerator _heatmap = new();
        private readonly AnalyticsExporter _exporter = new();
        private bool _exported;

        public AnalyticsSchemaDefinition Schema => schema;
        public AnalyticsSnapshot CurrentSnapshot => BuildSnapshot();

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

        private void OnSimulationEvent(ISimulationEvent simulationEvent)
        {
            _sessionTracker.Record(simulationEvent);
            _errorAnalytics.Record(simulationEvent);
            _performanceMetrics.Record(simulationEvent);
            _heatmap.Record(simulationEvent);

            if (simulationEvent.EventType == SimulationEventTypes.SessionCompleted && exportOnSessionCompleted)
                ExportAnalyticsPackage();
        }

        public void ExportAnalyticsPackage()
        {
            if (_exported)
                return;

            _exported = true;
            var snapshot = BuildSnapshot();
            var directory = Path.Combine(Application.persistentDataPath, exportDirectory);
            Directory.CreateDirectory(directory);

            File.WriteAllText(Path.Combine(directory, $"{snapshot.SessionId}_analytics_summary.json"), _exporter.ExportRuntimeSummaryJson(snapshot));
            File.WriteAllText(Path.Combine(directory, $"{snapshot.SessionId}_events.csv"), _exporter.ExportEventsCsv(snapshot));
            File.WriteAllText(Path.Combine(directory, $"{snapshot.SessionId}_summary.csv"), _exporter.ExportSummaryCsv(snapshot));
            File.WriteAllText(Path.Combine(directory, $"{snapshot.SessionId}_session_report.json"), _exporter.ExportRuntimeSummaryJson(snapshot));

            Debug.Log($"Analytics exported: {directory}");
        }

        private AnalyticsSnapshot BuildSnapshot()
        {
            var snapshot = new AnalyticsSnapshot
            {
                SessionId = _sessionTracker.SessionId,
                StartedAt = _sessionTracker.StartedAt,
                LastEventTime = _sessionTracker.LastEventTime,
                TotalEvents = _sessionTracker.TotalEvents,
                ErrorCount = _errorAnalytics.ErrorCount,
                CriticalErrorCount = _errorAnalytics.CriticalErrorCount,
                SafetyViolations = _errorAnalytics.SafetyViolations,
                ProceduralMistakes = _errorAnalytics.ProceduralMistakes,
                HintsUsed = _performanceMetrics.HintsUsed,
                CompletedSteps = _performanceMetrics.CompletedSteps,
                StartedSteps = _performanceMetrics.StartedSteps,
                CompletionRate = _performanceMetrics.CompletionRate,
                AverageTimeBetweenEvents = _performanceMetrics.AverageTimeBetweenEvents
            };

            snapshot.Events.AddRange(_sessionTracker.Events);
            Copy(_errorAnalytics.ErrorFrequency, snapshot.ErrorFrequency);
            Copy(_performanceMetrics.EventFrequency, snapshot.EventFrequency);
            Copy(_performanceMetrics.StepFrequency, snapshot.StepFrequency);
            foreach (var pair in _heatmap.Cells)
                snapshot.HeatmapCells[pair.Key] = pair.Value;

            return snapshot;
        }

        private static void Copy(Dictionary<string, int> source, Dictionary<string, int> target)
        {
            foreach (var pair in source)
                target[pair.Key] = pair.Value;
        }
    }
}

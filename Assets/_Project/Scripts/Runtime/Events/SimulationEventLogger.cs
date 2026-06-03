using System.IO;
using Scentra.PanelesVR.Core;
using UnityEngine;

namespace Scentra.PanelesVR.Events
{
    public sealed class SimulationEventLogger : MonoBehaviour
    {
        [SerializeField] private bool writeJsonLines = true;
        [SerializeField] private string relativeLogDirectory = "SimulationLogs";

        private string _logPath;

        private void OnEnable()
        {
            if (TrainingSessionRuntime.Instance != null)
                TrainingSessionRuntime.Instance.EventBus.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);

            if (writeJsonLines)
            {
                var directory = Path.Combine(Application.persistentDataPath, relativeLogDirectory);
                Directory.CreateDirectory(directory);
                _logPath = Path.Combine(directory, $"session_events_{System.DateTime.UtcNow:yyyyMMdd_HHmmss}.jsonl");
            }
        }

        private void OnDisable()
        {
            if (TrainingSessionRuntime.Instance != null)
                TrainingSessionRuntime.Instance.EventBus.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnSimulationEvent(ISimulationEvent evt)
        {
            var json = SimulationEventJson.ToAnalyticsJson(evt);
            Debug.Log(json);

            if (writeJsonLines && !string.IsNullOrWhiteSpace(_logPath))
                File.AppendAllText(_logPath, json + "\n");
        }
    }
}

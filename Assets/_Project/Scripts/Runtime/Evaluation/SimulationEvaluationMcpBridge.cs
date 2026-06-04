using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Evaluation
{
    public sealed class SimulationEvaluationMcpBridge : MonoBehaviour
    {
        [Header("Session")]
        [SerializeField] private string sessionId = "solar_session_001";
        [SerializeField] private string simulatorId = "instalacion_paneles_vr";
        [SerializeField] private string scenarioId = "basic_installation";
        [SerializeField] private string learnerId = "student_001";

        [Header("Evaluation")]
        [SerializeField] private bool detectProceduralErrors = true;
        [SerializeField] private bool detectSafetyViolations = true;
        [SerializeField] private bool finalizeOnApplicationQuit;
        [SerializeField] private bool enableInPlayerBuilds;

        private const string ProtocolVersion = "simulation-evaluation-mcp.v1";
        private int _sequence;
        private ISimulationEventBus _eventBus;

        private string ProjectRoot => Directory.GetParent(Application.dataPath)?.FullName;
        private string CommandDirectory => Path.Combine(ProjectRoot, ".simulation-evaluation-mcp", "commands");

        private void Start()
        {
            if (!Application.isEditor && !enableInPlayerBuilds)
            {
                Debug.Log("SimulationEvaluationMcpBridge disabled in player build. Runtime evaluation uses local systems.");
                enabled = false;
                return;
            }

            if (TrainingSessionRuntime.Instance == null)
            {
                Debug.LogWarning("SimulationEvaluationMcpBridge could not find TrainingSessionRuntime.");
                return;
            }

            _eventBus = TrainingSessionRuntime.Instance.EventBus;
            _eventBus.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);
            TryEnsureCommandDirectory();
        }

        private void OnDestroy()
        {
            _eventBus?.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnApplicationQuit()
        {
            if (finalizeOnApplicationQuit)
                QueueFinalizeEvaluation();
        }

        public void QueueFinalizeEvaluation()
        {
            QueueCommand("finalize_evaluation", new Dictionary<string, object>
            {
                { "sessionId", sessionId },
                { "reportPath", $".simulation-evaluation-mcp/reports/{sessionId}_final.json" }
            });
        }

        public void QueueGenerateReport()
        {
            QueueCommand("generate_report", new Dictionary<string, object>
            {
                { "sessionId", sessionId },
                { "outputPath", $".simulation-evaluation-mcp/reports/{sessionId}_report.json" }
            });
        }

        public void QueueExportAnalytics()
        {
            QueueCommand("export_analytics", new Dictionary<string, object>
            {
                { "sessionId", sessionId },
                { "outputPath", $".simulation-evaluation-mcp/analytics/{sessionId}_analytics.json" }
            });
        }

        private void OnSimulationEvent(ISimulationEvent evt)
        {
            QueueCommand("register_event", BuildRegisterEventPayload(evt));

            if (detectProceduralErrors)
                QueueCommand("detect_procedural_error", new Dictionary<string, object> { { "sessionId", sessionId } });

            if (detectSafetyViolations)
                QueueCommand("detect_safety_violation", new Dictionary<string, object> { { "sessionId", sessionId } });
        }

        private Dictionary<string, object> BuildRegisterEventPayload(ISimulationEvent evt)
        {
            var payload = new Dictionary<string, object>
            {
                { "sessionId", sessionId },
                { "simulatorId", simulatorId },
                { "scenarioId", scenarioId },
                { "learnerId", learnerId },
                { "event", evt.EventType },
                { "actorId", string.IsNullOrWhiteSpace(evt.ActorId) ? "student" : evt.ActorId },
                { "time", evt.Time },
                { "metadata", evt.Metadata }
            };

            if (!string.IsNullOrWhiteSpace(evt.ObjectId))
                payload["objectId"] = evt.ObjectId;

            if (!string.IsNullOrWhiteSpace(evt.StepId))
                payload["stepId"] = evt.StepId;

            if (evt.Correct.HasValue)
                payload["correct"] = evt.Correct.Value;

            if (!string.IsNullOrWhiteSpace(evt.ErrorCode))
                payload["error"] = evt.ErrorCode;

            return payload;
        }

        private void QueueCommand(string action, Dictionary<string, object> payload)
        {
            if (!TryEnsureCommandDirectory())
                return;

            var commandId = Guid.NewGuid().ToString("D");
            var envelope = new Dictionary<string, object>
            {
                { "id", commandId },
                { "action", action },
                { "createdAt", DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture) },
                { "protocolVersion", ProtocolVersion },
                { "payload", payload }
            };

            var orderedName = $"{DateTime.UtcNow.Ticks:D19}_{_sequence++:D6}_{action}_{commandId}.json";
            var path = Path.Combine(CommandDirectory, orderedName);
            try
            {
                File.WriteAllText(path, ToJson(envelope));
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"SimulationEvaluationMcpBridge could not write command '{action}': {exception.Message}");
            }
        }

        private bool TryEnsureCommandDirectory()
        {
            try
            {
                Directory.CreateDirectory(CommandDirectory);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"SimulationEvaluationMcpBridge command directory unavailable: {exception.Message}");
                return false;
            }
        }

        private static string ToJson(object value)
        {
            var builder = new StringBuilder();
            WriteJsonValue(builder, value);
            return builder.ToString();
        }

        private static void WriteJsonValue(StringBuilder builder, object value)
        {
            switch (value)
            {
                case null:
                    builder.Append("null");
                    break;
                case string text:
                    builder.Append('"').Append(Escape(text)).Append('"');
                    break;
                case bool boolean:
                    builder.Append(boolean ? "true" : "false");
                    break;
                case float number:
                    builder.Append(number.ToString(CultureInfo.InvariantCulture));
                    break;
                case double number:
                    builder.Append(number.ToString(CultureInfo.InvariantCulture));
                    break;
                case int number:
                    builder.Append(number.ToString(CultureInfo.InvariantCulture));
                    break;
                case IReadOnlyDictionary<string, string> stringDictionary:
                    WriteStringDictionary(builder, stringDictionary);
                    break;
                case Dictionary<string, object> objectDictionary:
                    WriteObjectDictionary(builder, objectDictionary);
                    break;
                default:
                    builder.Append('"').Append(Escape(value.ToString())).Append('"');
                    break;
            }
        }

        private static void WriteObjectDictionary(StringBuilder builder, Dictionary<string, object> dictionary)
        {
            builder.Append('{');
            var first = true;
            foreach (var pair in dictionary)
            {
                if (!first)
                    builder.Append(',');
                first = false;
                builder.Append('"').Append(Escape(pair.Key)).Append("\":");
                WriteJsonValue(builder, pair.Value);
            }
            builder.Append('}');
        }

        private static void WriteStringDictionary(StringBuilder builder, IReadOnlyDictionary<string, string> dictionary)
        {
            builder.Append('{');
            var first = true;
            foreach (var pair in dictionary)
            {
                if (!first)
                    builder.Append(',');
                first = false;
                builder.Append('"').Append(Escape(pair.Key)).Append("\":");
                builder.Append('"').Append(Escape(pair.Value)).Append('"');
            }
            builder.Append('}');
        }

        private static string Escape(string value)
        {
            return value
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");
        }
    }
}

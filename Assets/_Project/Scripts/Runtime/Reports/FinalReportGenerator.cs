using System.Globalization;
using System.Text;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.Data;
using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Reports
{
    public sealed class FinalReportGenerator
    {
        public string GenerateJson(AssessmentResult result, AssessmentEvidence evidence, string sessionId, string simulatorId, string scenarioId)
        {
            var builder = new StringBuilder(8192);
            builder.Append('{');
            WritePair(builder, "reportType", "final_evaluation_report", true);
            WritePair(builder, "sessionId", sessionId);
            WritePair(builder, "simulatorId", simulatorId);
            WritePair(builder, "scenarioId", scenarioId);
            WritePair(builder, "finalScore", result.FinalScore);
            WritePair(builder, "finalGrade", $"{result.FinalScore:0.0}/100");
            WritePair(builder, "letterGrade", result.Grade);
            WritePair(builder, "passed", result.Passed);

            builder.Append(",\"scores\":{");
            WritePair(builder, "safety", result.SafetyScore, true);
            WritePair(builder, "procedure", result.ProcedureScore);
            WritePair(builder, "precision", result.PrecisionScore);
            WritePair(builder, "time", result.TimeScore);
            builder.Append('}');

            builder.Append(",\"proceduralMetrics\":{");
            WritePair(builder, "completedSteps", result.CompletedProcedureSteps, true);
            WritePair(builder, "proceduralErrors", result.ProceduralErrors);
            WritePair(builder, "completionTimeSeconds", result.CompletionTimeSeconds);
            WritePair(builder, "hintsUsed", result.HintsUsed);
            builder.Append('}');

            builder.Append(",\"errorSummary\":{");
            WritePair(builder, "safetyViolations", result.SafetyViolations, true);
            WritePair(builder, "precisionErrors", result.PrecisionErrors);
            WritePair(builder, "electricalErrors", result.ElectricalErrors);
            WritePair(builder, "criticalErrors", result.CriticalErrors);
            builder.Append('}');

            AppendErrors(builder, result);
            AppendEvents(builder, evidence);
            builder.Append('}');
            return builder.ToString();
        }

        public string GenerateSessionLogJson(AssessmentEvidence evidence, string sessionId)
        {
            var builder = new StringBuilder(8192);
            builder.Append('{');
            WritePair(builder, "reportType", "session_log", true);
            WritePair(builder, "sessionId", sessionId);
            AppendEvents(builder, evidence);
            builder.Append('}');
            return builder.ToString();
        }

        public string GenerateErrorReportJson(AssessmentResult result, string sessionId)
        {
            var builder = new StringBuilder(4096);
            builder.Append('{');
            WritePair(builder, "reportType", "error_report", true);
            WritePair(builder, "sessionId", sessionId);
            WritePair(builder, "criticalErrors", result.CriticalErrors);
            WritePair(builder, "electricalErrors", result.ElectricalErrors);
            AppendErrors(builder, result);
            builder.Append('}');
            return builder.ToString();
        }

        public string GenerateProceduralMetricsJson(AssessmentResult result, string sessionId)
        {
            var builder = new StringBuilder(2048);
            builder.Append('{');
            WritePair(builder, "reportType", "procedural_metrics", true);
            WritePair(builder, "sessionId", sessionId);
            WritePair(builder, "completedSteps", result.CompletedProcedureSteps);
            WritePair(builder, "proceduralErrors", result.ProceduralErrors);
            WritePair(builder, "precisionErrors", result.PrecisionErrors);
            WritePair(builder, "hintsUsed", result.HintsUsed);
            WritePair(builder, "completionTimeSeconds", result.CompletionTimeSeconds);
            builder.Append('}');
            return builder.ToString();
        }

        private static void AppendEvents(StringBuilder builder, AssessmentEvidence evidence)
        {
            builder.Append(",\"events\":[");
            for (var i = 0; i < evidence.Events.Count; i++)
            {
                if (i > 0)
                    builder.Append(',');

                var evt = evidence.Events[i];
                builder.Append('{');
                WritePair(builder, "eventId", evt.EventId, true);
                WritePair(builder, "eventType", evt.EventType);
                WritePair(builder, "time", evt.Time);
                WritePair(builder, "actorId", evt.ActorId);
                WritePair(builder, "objectId", evt.ObjectId);
                WritePair(builder, "stepId", evt.StepId);
                if (evt.Correct.HasValue)
                    WritePair(builder, "correct", evt.Correct.Value);
                WritePair(builder, "errorCode", evt.ErrorCode);
                builder.Append(",\"metadata\":{");
                var first = true;
                foreach (var pair in evt.Metadata)
                {
                    WritePair(builder, pair.Key, pair.Value, first);
                    first = false;
                }
                builder.Append("}}");
            }
            builder.Append(']');
        }

        private static void AppendErrors(StringBuilder builder, AssessmentResult result)
        {
            builder.Append(",\"errors\":[");
            for (var i = 0; i < result.Errors.Count; i++)
            {
                if (i > 0)
                    builder.Append(',');

                var error = result.Errors[i];
                builder.Append('{');
                WritePair(builder, "errorCode", error.ErrorCode, true);
                WritePair(builder, "eventType", error.EventType);
                WritePair(builder, "stepId", error.StepId);
                WritePair(builder, "objectId", error.ObjectId);
                WritePair(builder, "time", error.Time);
                WritePair(builder, "severity", error.Severity.ToString());
                builder.Append('}');
            }
            builder.Append(']');
        }

        private static void WritePair(StringBuilder builder, string key, string value, bool first = false)
        {
            if (!first)
                builder.Append(',');
            builder.Append('"').Append(Escape(key)).Append("\":\"").Append(Escape(value)).Append('"');
        }

        private static void WritePair(StringBuilder builder, string key, float value, bool first = false)
        {
            if (!first)
                builder.Append(',');
            builder.Append('"').Append(Escape(key)).Append("\":").Append(value.ToString(CultureInfo.InvariantCulture));
        }

        private static void WritePair(StringBuilder builder, string key, int value, bool first = false)
        {
            if (!first)
                builder.Append(',');
            builder.Append('"').Append(Escape(key)).Append("\":").Append(value.ToString(CultureInfo.InvariantCulture));
        }

        private static void WritePair(StringBuilder builder, string key, bool value, bool first = false)
        {
            if (!first)
                builder.Append(',');
            builder.Append('"').Append(Escape(key)).Append("\":").Append(value ? "true" : "false");
        }

        private static string Escape(string value)
        {
            return (value ?? string.Empty)
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");
        }
    }
}

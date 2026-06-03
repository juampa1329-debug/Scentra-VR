using System.Globalization;
using System.Text;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.Data;

namespace Scentra.PanelesVR.Analytics
{
    public sealed class AnalyticsExporter
    {
        public string ExportJson(AssessmentResult result, AssessmentEvidence evidence, string sessionId, string simulatorId, string scenarioId)
        {
            var builder = new StringBuilder(2048);
            builder.Append('{');
            WritePair(builder, "reportType", "evaluation_analytics", true);
            WritePair(builder, "sessionId", sessionId);
            WritePair(builder, "simulatorId", simulatorId);
            WritePair(builder, "scenarioId", scenarioId);
            WritePair(builder, "finalScore", result.FinalScore);
            WritePair(builder, "safetyScore", result.SafetyScore);
            WritePair(builder, "procedureScore", result.ProcedureScore);
            WritePair(builder, "precisionScore", result.PrecisionScore);
            WritePair(builder, "timeScore", result.TimeScore);
            WritePair(builder, "passed", result.Passed);
            WritePair(builder, "totalEvents", result.TotalEvents);
            WritePair(builder, "errors", result.Errors.Count);
            WritePair(builder, "criticalErrors", result.CriticalErrors);
            WritePair(builder, "electricalErrors", result.ElectricalErrors);
            WritePair(builder, "hintsUsed", result.HintsUsed);
            WritePair(builder, "completionTimeSeconds", result.CompletionTimeSeconds);
            WritePair(builder, "eventDensityPerMinute", result.CompletionTimeSeconds <= 0f ? 0f : evidence.Events.Count / (result.CompletionTimeSeconds / 60f));
            builder.Append('}');
            return builder.ToString();
        }

        public string ExportRuntimeSummaryJson(AnalyticsSnapshot snapshot)
        {
            var builder = new StringBuilder(4096);
            builder.Append('{');
            WritePair(builder, "reportType", "xr_runtime_analytics", true);
            WritePair(builder, "sessionId", snapshot.SessionId);
            WritePair(builder, "totalEvents", snapshot.TotalEvents);
            WritePair(builder, "errorCount", snapshot.ErrorCount);
            WritePair(builder, "criticalErrorCount", snapshot.CriticalErrorCount);
            WritePair(builder, "safetyViolations", snapshot.SafetyViolations);
            WritePair(builder, "proceduralMistakes", snapshot.ProceduralMistakes);
            WritePair(builder, "hintsUsed", snapshot.HintsUsed);
            WritePair(builder, "completedSteps", snapshot.CompletedSteps);
            WritePair(builder, "startedSteps", snapshot.StartedSteps);
            WritePair(builder, "completionRate", snapshot.CompletionRate);
            WritePair(builder, "averageTimeBetweenEvents", snapshot.AverageTimeBetweenEvents);
            WriteDictionary(builder, "errorFrequency", snapshot.ErrorFrequency);
            WriteDictionary(builder, "eventFrequency", snapshot.EventFrequency);
            WriteDictionary(builder, "stepFrequency", snapshot.StepFrequency);
            WriteDictionary(builder, "heatmapCells", snapshot.HeatmapCells);
            builder.Append('}');
            return builder.ToString();
        }

        public string ExportEventsCsv(AnalyticsSnapshot snapshot)
        {
            var builder = new StringBuilder(4096);
            builder.AppendLine("event_id,time,event_type,object_id,step_id,correct,error_code");
            foreach (var evt in snapshot.Events)
            {
                builder.Append(EscapeCsv(evt.EventId)).Append(',');
                builder.Append(evt.Time.ToString(CultureInfo.InvariantCulture)).Append(',');
                builder.Append(EscapeCsv(evt.EventType)).Append(',');
                builder.Append(EscapeCsv(evt.ObjectId)).Append(',');
                builder.Append(EscapeCsv(evt.StepId)).Append(',');
                builder.Append(evt.Correct.HasValue ? evt.Correct.Value ? "true" : "false" : string.Empty).Append(',');
                builder.Append(EscapeCsv(evt.ErrorCode)).AppendLine();
            }

            return builder.ToString();
        }

        public string ExportSummaryCsv(AnalyticsSnapshot snapshot)
        {
            var builder = new StringBuilder(1024);
            builder.AppendLine("metric,value");
            WriteCsvMetric(builder, "sessionId", snapshot.SessionId);
            WriteCsvMetric(builder, "totalEvents", snapshot.TotalEvents);
            WriteCsvMetric(builder, "errorCount", snapshot.ErrorCount);
            WriteCsvMetric(builder, "criticalErrorCount", snapshot.CriticalErrorCount);
            WriteCsvMetric(builder, "safetyViolations", snapshot.SafetyViolations);
            WriteCsvMetric(builder, "proceduralMistakes", snapshot.ProceduralMistakes);
            WriteCsvMetric(builder, "hintsUsed", snapshot.HintsUsed);
            WriteCsvMetric(builder, "completedSteps", snapshot.CompletedSteps);
            WriteCsvMetric(builder, "completionRate", snapshot.CompletionRate);
            WriteCsvMetric(builder, "averageTimeBetweenEvents", snapshot.AverageTimeBetweenEvents);
            return builder.ToString();
        }

        private static void WritePair(StringBuilder builder, string key, string value, bool first = false)
        {
            if (!first)
                builder.Append(',');
            builder.Append('"').Append(key).Append("\":\"").Append(value ?? string.Empty).Append('"');
        }

        private static void WritePair(StringBuilder builder, string key, float value, bool first = false)
        {
            if (!first)
                builder.Append(',');
            builder.Append('"').Append(key).Append("\":").Append(value.ToString(CultureInfo.InvariantCulture));
        }

        private static void WritePair(StringBuilder builder, string key, int value, bool first = false)
        {
            if (!first)
                builder.Append(',');
            builder.Append('"').Append(key).Append("\":").Append(value.ToString(CultureInfo.InvariantCulture));
        }

        private static void WritePair(StringBuilder builder, string key, bool value, bool first = false)
        {
            if (!first)
                builder.Append(',');
            builder.Append('"').Append(key).Append("\":").Append(value ? "true" : "false");
        }

        private static void WriteDictionary(StringBuilder builder, string key, System.Collections.Generic.Dictionary<string, int> values)
        {
            builder.Append(",\"").Append(key).Append("\":{");
            var first = true;
            foreach (var pair in values)
            {
                if (!first)
                    builder.Append(',');
                builder.Append('"').Append(Escape(pair.Key)).Append("\":").Append(pair.Value.ToString(CultureInfo.InvariantCulture));
                first = false;
            }
            builder.Append('}');
        }

        private static void WriteCsvMetric(StringBuilder builder, string key, object value)
        {
            builder.Append(EscapeCsv(key)).Append(',').Append(EscapeCsv(value?.ToString())).AppendLine();
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        private static string Escape(string value)
        {
            return string.IsNullOrEmpty(value) ? string.Empty : value.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}

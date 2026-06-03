using System.Globalization;
using System.Text;
using Scentra.PanelesVR.Data;

namespace Scentra.PanelesVR.Reports
{
    public sealed class EvaluationReportGenerator
    {
        public string GenerateJson(AssessmentResult result, string sessionId)
        {
            var builder = new StringBuilder();
            builder.Append('{');
            WritePair(builder, "reportType", "evaluation_report", true);
            WritePair(builder, "sessionId", sessionId);
            WritePair(builder, "finalScore", result.FinalScore);
            WritePair(builder, "grade", result.Grade);
            WritePair(builder, "passed", result.Passed);
            WritePair(builder, "safetyScore", result.SafetyScore);
            WritePair(builder, "procedureScore", result.ProcedureScore);
            WritePair(builder, "precisionScore", result.PrecisionScore);
            WritePair(builder, "timeScore", result.TimeScore);
            WritePair(builder, "proceduralErrors", result.ProceduralErrors);
            WritePair(builder, "safetyViolations", result.SafetyViolations);
            WritePair(builder, "precisionErrors", result.PrecisionErrors);
            WritePair(builder, "criticalErrors", result.CriticalErrors);
            WritePair(builder, "hintsUsed", result.HintsUsed);
            WritePair(builder, "completionTimeSeconds", result.CompletionTimeSeconds);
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

            builder.Append("]}");
            return builder.ToString();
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

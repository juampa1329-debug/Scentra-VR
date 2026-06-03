using System.Globalization;
using System.Text;

namespace Scentra.PanelesVR.Events
{
    public static class SimulationEventJson
    {
        public static string ToAnalyticsJson(ISimulationEvent evt)
        {
            var builder = new StringBuilder();
            builder.Append('{');
            WritePair(builder, "eventId", evt.EventId, true);
            WritePair(builder, "event", evt.EventType);
            WritePair(builder, "actorId", evt.ActorId);
            WritePair(builder, "objectId", evt.ObjectId);
            WritePair(builder, "stepId", evt.StepId);
            WritePair(builder, "time", evt.Time.ToString(CultureInfo.InvariantCulture), raw: true);

            if (evt.Correct.HasValue)
                WritePair(builder, "correct", evt.Correct.Value ? "true" : "false", raw: true);

            WritePair(builder, "error", evt.ErrorCode);
            builder.Append(",\"metadata\":{");

            var first = true;
            foreach (var pair in evt.Metadata)
            {
                if (!first)
                    builder.Append(',');
                first = false;
                builder.Append('"').Append(Escape(pair.Key)).Append("\":\"").Append(Escape(pair.Value)).Append('"');
            }

            builder.Append("}}");
            return builder.ToString();
        }

        private static void WritePair(StringBuilder builder, string key, string value, bool first = false, bool raw = false)
        {
            if (!first)
                builder.Append(',');

            builder.Append('"').Append(Escape(key)).Append("\":");
            if (raw)
                builder.Append(string.IsNullOrWhiteSpace(value) ? "null" : value);
            else
                builder.Append('"').Append(Escape(value)).Append('"');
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

using System.Collections.Generic;
using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Analytics
{
    public sealed class ErrorAnalyticsSystem
    {
        public readonly Dictionary<string, int> ErrorFrequency = new();
        public int ErrorCount { get; private set; }
        public int CriticalErrorCount { get; private set; }
        public int SafetyViolations { get; private set; }
        public int ProceduralMistakes { get; private set; }

        public void Record(ISimulationEvent evt)
        {
            var isError = evt.Correct == false || !string.IsNullOrWhiteSpace(evt.ErrorCode);
            if (!isError)
                return;

            ErrorCount++;
            var key = string.IsNullOrWhiteSpace(evt.ErrorCode) ? evt.EventType : evt.ErrorCode;
            ErrorFrequency[key] = ErrorFrequency.TryGetValue(key, out var count) ? count + 1 : 1;

            if (evt.EventType == SimulationEventTypes.SafetyViolation || evt.Metadata.TryGetValue("critical", out var critical) && critical == "True")
            {
                SafetyViolations++;
                CriticalErrorCount++;
            }

            if (evt.EventType == SimulationEventTypes.ProcedureError)
                ProceduralMistakes++;
        }
    }
}

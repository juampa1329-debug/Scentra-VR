using System.Collections.Generic;
using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Analytics
{
    public sealed class AnalyticsSnapshot
    {
        public string SessionId;
        public float StartedAt;
        public float LastEventTime;
        public int TotalEvents;
        public int ErrorCount;
        public int CriticalErrorCount;
        public int SafetyViolations;
        public int ProceduralMistakes;
        public int HintsUsed;
        public int CompletedSteps;
        public int StartedSteps;
        public float CompletionRate;
        public float AverageTimeBetweenEvents;
        public readonly List<ISimulationEvent> Events = new();
        public readonly Dictionary<string, int> ErrorFrequency = new();
        public readonly Dictionary<string, int> EventFrequency = new();
        public readonly Dictionary<string, int> StepFrequency = new();
        public readonly Dictionary<string, int> HeatmapCells = new();
    }
}

using System.Collections.Generic;
using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Analytics
{
    public sealed class PerformanceMetricsEngine
    {
        public readonly Dictionary<string, int> EventFrequency = new();
        public readonly Dictionary<string, int> StepFrequency = new();
        public int HintsUsed { get; private set; }
        public int CompletedSteps { get; private set; }
        public int StartedSteps { get; private set; }
        public float AverageTimeBetweenEvents { get; private set; }
        public float CompletionRate => StartedSteps <= 0 ? 0f : CompletedSteps / (float)StartedSteps;

        private float _previousEventTime = -1f;
        private float _timeDeltaSum;
        private int _timeDeltaCount;

        public void Record(ISimulationEvent evt)
        {
            EventFrequency[evt.EventType] = EventFrequency.TryGetValue(evt.EventType, out var count) ? count + 1 : 1;

            if (!string.IsNullOrWhiteSpace(evt.StepId))
                StepFrequency[evt.StepId] = StepFrequency.TryGetValue(evt.StepId, out var stepCount) ? stepCount + 1 : 1;

            if (evt.EventType == SimulationEventTypes.HintRequested)
                HintsUsed++;
            else if (evt.EventType == SimulationEventTypes.ProcedureStepStarted)
                StartedSteps++;
            else if (evt.EventType == SimulationEventTypes.ProcedureStepCompleted)
                CompletedSteps++;

            if (_previousEventTime >= 0f)
            {
                _timeDeltaSum += UnityEngine.Mathf.Max(0f, evt.Time - _previousEventTime);
                _timeDeltaCount++;
                AverageTimeBetweenEvents = _timeDeltaCount <= 0 ? 0f : _timeDeltaSum / _timeDeltaCount;
            }

            _previousEventTime = evt.Time;
        }
    }
}

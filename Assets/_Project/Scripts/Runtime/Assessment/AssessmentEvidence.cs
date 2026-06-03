using System.Collections.Generic;
using Scentra.PanelesVR.Data;
using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Assessment
{
    public sealed class AssessmentEvidence
    {
        public readonly List<ISimulationEvent> Events = new();
        public readonly List<ErrorRecord> Errors = new();
        public int HintsUsed { get; private set; }
        public float CompletionTimeSeconds { get; private set; }

        public void RecordEvent(ISimulationEvent evt)
        {
            Events.Add(evt);
            if (evt.Time > CompletionTimeSeconds)
                CompletionTimeSeconds = evt.Time;

            if (evt.EventType == SimulationEventTypes.HintRequested)
                HintsUsed++;
        }

        public void RecordError(ErrorRecord error)
        {
            Errors.Add(error);
        }
    }
}

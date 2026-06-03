using System.Collections.Generic;
using Scentra.PanelesVR.Core;

namespace Scentra.PanelesVR.Events
{
    public static class SimulationEventFactory
    {
        public static SimulationEvent Create(
            string eventType,
            string objectId,
            bool? correct = null,
            string errorCode = null,
            string actorId = "student",
            string stepId = null,
            Dictionary<string, string> metadata = null)
        {
            var runtime = TrainingSessionRuntime.Instance;
            var time = runtime != null && runtime.Clock != null ? runtime.Clock.ElapsedSeconds : 0f;

            return new SimulationEvent(
                eventType,
                time,
                actorId,
                objectId,
                correct,
                errorCode,
                metadata,
                stepId);
        }
    }
}

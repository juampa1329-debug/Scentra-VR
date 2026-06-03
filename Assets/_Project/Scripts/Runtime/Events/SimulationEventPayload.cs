using System;
using System.Collections.Generic;

namespace Scentra.PanelesVR.Events
{
    [Serializable]
    public sealed class SimulationEventPayload
    {
        public string EventType;
        public float Time;
        public string ActorId = "student";
        public string ObjectId;
        public string StepId;
        public bool? Correct;
        public string ErrorCode;
        public Dictionary<string, string> Metadata = new();
    }
}

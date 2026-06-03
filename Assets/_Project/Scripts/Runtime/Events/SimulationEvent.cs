using System;
using System.Collections.Generic;

namespace Scentra.PanelesVR.Events
{
    [Serializable]
    public sealed class SimulationEvent : ISimulationEvent
    {
        public string EventId { get; }
        public string EventType { get; }
        public float Time { get; }
        public string ActorId { get; }
        public string ObjectId { get; }
        public string StepId { get; }
        public bool? Correct { get; }
        public string ErrorCode { get; }
        public IReadOnlyDictionary<string, string> Metadata => _metadata;

        private readonly Dictionary<string, string> _metadata;

        public SimulationEvent(
            string eventType,
            float time,
            string actorId,
            string objectId,
            bool? correct = null,
            string errorCode = null,
            Dictionary<string, string> metadata = null,
            string stepId = null)
        {
            EventId = Guid.NewGuid().ToString("N");
            EventType = eventType;
            Time = time;
            ActorId = actorId;
            ObjectId = objectId;
            StepId = stepId;
            Correct = correct;
            ErrorCode = errorCode;
            _metadata = metadata ?? new Dictionary<string, string>();
        }

        public SimulationEvent(SimulationEventPayload payload)
            : this(
                payload.EventType,
                payload.Time,
                payload.ActorId,
                payload.ObjectId,
                payload.Correct,
                payload.ErrorCode,
                payload.Metadata,
                payload.StepId)
        {
        }
    }
}

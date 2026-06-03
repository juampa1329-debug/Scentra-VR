using System.Collections.Generic;

namespace Scentra.PanelesVR.Events
{
    public interface ISimulationEvent
    {
        string EventId { get; }
        string EventType { get; }
        float Time { get; }
        string ActorId { get; }
        string ObjectId { get; }
        string StepId { get; }
        bool? Correct { get; }
        string ErrorCode { get; }
        IReadOnlyDictionary<string, string> Metadata { get; }
    }
}

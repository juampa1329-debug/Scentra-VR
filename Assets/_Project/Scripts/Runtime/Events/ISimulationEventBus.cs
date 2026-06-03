using System;

namespace Scentra.PanelesVR.Events
{
    public interface ISimulationEventBus
    {
        void Publish(ISimulationEvent simulationEvent);
        void Subscribe(string eventType, Action<ISimulationEvent> handler);
        void Unsubscribe(string eventType, Action<ISimulationEvent> handler);
    }
}

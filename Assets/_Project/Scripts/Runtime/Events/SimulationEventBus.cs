using System;
using System.Collections.Generic;

namespace Scentra.PanelesVR.Events
{
    public sealed class SimulationEventBus : ISimulationEventBus
    {
        private readonly Dictionary<string, Action<ISimulationEvent>> _handlers = new();

        public void Publish(ISimulationEvent simulationEvent)
        {
            if (_handlers.TryGetValue(simulationEvent.EventType, out var typedHandler))
                typedHandler.Invoke(simulationEvent);

            if (_handlers.TryGetValue(SimulationEventTypes.Any, out var anyHandler))
                anyHandler.Invoke(simulationEvent);
        }

        public void Subscribe(string eventType, Action<ISimulationEvent> handler)
        {
            if (!_handlers.ContainsKey(eventType))
                _handlers[eventType] = delegate { };

            _handlers[eventType] += handler;
        }

        public void Unsubscribe(string eventType, Action<ISimulationEvent> handler)
        {
            if (_handlers.ContainsKey(eventType))
                _handlers[eventType] -= handler;
        }
    }
}

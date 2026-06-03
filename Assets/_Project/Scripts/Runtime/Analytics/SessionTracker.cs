using System;
using System.Collections.Generic;
using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Analytics
{
    public sealed class SessionTracker
    {
        private readonly List<ISimulationEvent> _events = new();

        public string SessionId { get; } = $"xr_session_{DateTime.UtcNow:yyyyMMdd_HHmmss}";
        public float StartedAt { get; private set; }
        public float LastEventTime { get; private set; }
        public IReadOnlyList<ISimulationEvent> Events => _events;
        public int TotalEvents => _events.Count;
        public float CompletionTimeSeconds => LastEventTime - StartedAt;

        public void Record(ISimulationEvent evt)
        {
            if (_events.Count == 0)
                StartedAt = evt.Time;

            _events.Add(evt);
            LastEventTime = evt.Time;
        }
    }
}

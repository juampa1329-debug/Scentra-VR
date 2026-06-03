using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Core
{
    public sealed class TrainingSessionRuntime : MonoBehaviour
    {
        public static TrainingSessionRuntime Instance { get; private set; }

        public ISimulationEventBus EventBus { get; private set; }
        public SimulationClock Clock { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            EventBus = new SimulationEventBus();
            Clock = GetComponent<SimulationClock>();
            EventBus.Subscribe(SimulationEventTypes.Any, LogEvent);
        }

        private static void LogEvent(ISimulationEvent evt)
        {
            Debug.Log($"{{\"event\":\"{evt.EventType}\",\"objectId\":\"{evt.ObjectId}\",\"time\":{evt.Time:0.00}}}");
        }
    }
}

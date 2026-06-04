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
            ServiceRegistry.Register(this);
            ServiceRegistry.Register<ISimulationEventBus>(EventBus);
            if (Clock != null)
                ServiceRegistry.Register(Clock);
            EventBus.Subscribe(SimulationEventTypes.Any, LogEvent);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private static void LogEvent(ISimulationEvent evt)
        {
            Debug.Log($"{{\"event\":\"{evt.EventType}\",\"objectId\":\"{evt.ObjectId}\",\"time\":{evt.Time:0.00}}}");
        }
    }
}

using Scentra.PanelesVR.Core;
using UnityEngine;

namespace Scentra.PanelesVR.Events
{
    public sealed class SimulationEventListener : MonoBehaviour
    {
        [SerializeField] private string eventType = SimulationEventTypes.Any;
        [SerializeField] private bool logReceivedEvents;
        [SerializeField] private SimulationEventUnityEvent onEventReceived = new();

        public string EventType => eventType;

        private void OnEnable()
        {
            if (TrainingSessionRuntime.Instance != null)
                TrainingSessionRuntime.Instance.EventBus.Subscribe(eventType, OnSimulationEvent);
        }

        private void OnDisable()
        {
            if (TrainingSessionRuntime.Instance != null)
                TrainingSessionRuntime.Instance.EventBus.Unsubscribe(eventType, OnSimulationEvent);
        }

        private void OnSimulationEvent(ISimulationEvent evt)
        {
            if (logReceivedEvents)
                Debug.Log(SimulationEventJson.ToAnalyticsJson(evt));

            onEventReceived.Invoke(evt);
        }
    }
}

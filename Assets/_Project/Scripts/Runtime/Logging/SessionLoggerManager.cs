using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Logging
{
    public sealed class SessionLoggerManager : MonoBehaviour
    {
        private void OnEnable()
        {
            if (TrainingSessionRuntime.Instance != null)
                TrainingSessionRuntime.Instance.EventBus.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnDisable()
        {
            if (TrainingSessionRuntime.Instance != null)
                TrainingSessionRuntime.Instance.EventBus.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnSimulationEvent(ISimulationEvent simulationEvent)
        {
            // Architecture hook: persistent session log receives events here.
        }
    }
}

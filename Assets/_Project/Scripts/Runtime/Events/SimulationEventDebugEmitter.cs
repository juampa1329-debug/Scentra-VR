using Scentra.PanelesVR.Core;
using UnityEngine;

namespace Scentra.PanelesVR.Events
{
    public sealed class SimulationEventDebugEmitter : MonoBehaviour
    {
        [SerializeField] private string eventType = SimulationEventTypes.ObjectGrabbed;
        [SerializeField] private string objectId = "debug_object";
        [SerializeField] private bool correct = true;

        [ContextMenu("Emit Debug Event")]
        public void Emit()
        {
            if (TrainingSessionRuntime.Instance == null)
            {
                Debug.LogWarning("Cannot emit debug event because TrainingSessionRuntime is missing.");
                return;
            }

            TrainingSessionRuntime.Instance.EventBus.Publish(
                SimulationEventFactory.Create(eventType, objectId, correct));
        }
    }
}

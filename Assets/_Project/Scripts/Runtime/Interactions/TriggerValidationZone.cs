using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Interactions
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class TriggerValidationZone : MonoBehaviour
    {
        [SerializeField] private string zoneId = "validation_zone";
        [SerializeField] private string emittedEventType = "validation_zone_entered";
        [SerializeField] private string expectedObjectId = "";
        [SerializeField] private bool safetyCritical;

        private void Reset()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            var trainingObject = other.GetComponentInParent<TrainingObject>();
            var objectId = trainingObject != null ? trainingObject.ObjectId : other.name;
            var correct = string.IsNullOrWhiteSpace(expectedObjectId) || objectId == expectedObjectId;
            var eventType = safetyCritical && !correct ? SimulationEventTypes.SafetyViolation : emittedEventType;

            var runtime = TrainingSessionRuntime.Instance;
            if (runtime == null)
                return;

            runtime.EventBus.Publish(SimulationEventFactory.Create(
                eventType,
                objectId,
                correct,
                correct ? null : "validation_zone_failed",
                metadata: new Dictionary<string, string>
                {
                    { "zone_id", zoneId },
                    { "expected_object_id", expectedObjectId },
                    { "safety_critical", safetyCritical.ToString() }
                }));
        }
    }
}

using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Interactions;
using UnityEngine;

namespace Scentra.PanelesVR.XR.MCP
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class McpSnapZone : MonoBehaviour
    {
        [SerializeField] private string zoneId = "snap_zone";
        [SerializeField] private string acceptedObjectId = "training_object";
        [SerializeField] private float maxPositionErrorMeters = 0.03f;
        [SerializeField] private float maxAngleErrorDegrees = 5f;

        private void Reset()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            var trainingObject = other.GetComponentInParent<TrainingObject>();
            if (trainingObject == null)
                return;

            var positionError = Vector3.Distance(transform.position, trainingObject.transform.position);
            var angleError = Quaternion.Angle(transform.rotation, trainingObject.transform.rotation);
            var correct = trainingObject.ObjectId == acceptedObjectId &&
                          positionError <= maxPositionErrorMeters &&
                          angleError <= maxAngleErrorDegrees;

            Publish(correct, trainingObject.ObjectId, correct ? null : "snap_validation_failed");
        }

        private void Publish(bool correct, string objectId, string errorCode)
        {
            var runtime = TrainingSessionRuntime.Instance;
            if (runtime == null)
                return;

            runtime.EventBus.Publish(new SimulationEvent(
                "object_snapped",
                runtime.Clock.ElapsedSeconds,
                "student",
                objectId,
                correct,
                errorCode,
                new()
                {
                    { "zone_id", zoneId },
                    { "accepted_object_id", acceptedObjectId }
                }));
        }
    }
}

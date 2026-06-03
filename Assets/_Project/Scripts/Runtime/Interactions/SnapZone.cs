using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Interactions
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class SnapZone : MonoBehaviour
    {
        [SerializeField] private string snapZoneId = "snap_zone";
        [SerializeField] private string acceptedObjectId = "training_object";
        [SerializeField] private float maxPositionErrorMeters = 0.03f;
        [SerializeField] private float maxAngleErrorDegrees = 5f;
        [SerializeField] private bool moveObjectToZone;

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

            if (correct && moveObjectToZone)
            {
                trainingObject.transform.SetPositionAndRotation(transform.position, transform.rotation);
            }

            Publish(trainingObject.ObjectId, correct, correct ? null : "snap_validation_failed", positionError, angleError);
        }

        private void Publish(string objectId, bool correct, string errorCode, float positionError, float angleError)
        {
            var runtime = TrainingSessionRuntime.Instance;
            if (runtime == null)
                return;

            runtime.EventBus.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.ObjectSnapped,
                objectId,
                correct,
                errorCode,
                metadata: new Dictionary<string, string>
                {
                    { "snap_zone_id", snapZoneId },
                    { "accepted_object_id", acceptedObjectId },
                    { "position_error_m", positionError.ToString("0.000") },
                    { "angle_error_deg", angleError.ToString("0.0") }
                }));
        }
    }
}

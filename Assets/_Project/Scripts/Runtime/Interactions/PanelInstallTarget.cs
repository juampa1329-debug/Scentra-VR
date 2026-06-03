using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Interactions
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class PanelInstallTarget : MonoBehaviour
    {
        [SerializeField] private string targetId = "panel_install_target";
        [SerializeField] private string acceptedPanelObjectId = "solar_panel";
        [SerializeField] private float maxPositionErrorMeters = 0.04f;
        [SerializeField] private float maxAngleErrorDegrees = 5f;
        [SerializeField] private bool snapPanelWhenInstalled = true;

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
            var correctPanel = trainingObject.ObjectId == acceptedPanelObjectId;
            var aligned = positionError <= maxPositionErrorMeters && angleError <= maxAngleErrorDegrees;
            var correct = correctPanel && aligned;

            if (correct && snapPanelWhenInstalled)
                trainingObject.transform.SetPositionAndRotation(transform.position, transform.rotation);

            Publish(trainingObject.ObjectId, correct, aligned, positionError, angleError);
        }

        private void Publish(string objectId, bool correct, bool aligned, float positionError, float angleError)
        {
            var runtime = TrainingSessionRuntime.Instance;
            if (runtime == null)
                return;

            runtime.EventBus.Publish(SimulationEventFactory.Create(
                correct ? SimulationEventTypes.PanelInstalled : SimulationEventTypes.PanelMisaligned,
                objectId,
                correct,
                correct ? null : "incorrect_panel_installation",
                metadata: new Dictionary<string, string>
                {
                    { "target_id", targetId },
                    { "accepted_panel_object_id", acceptedPanelObjectId },
                    { "aligned", aligned.ToString() },
                    { "position_error_m", positionError.ToString("0.000") },
                    { "angle_error_deg", angleError.ToString("0.0") }
                }));
        }
    }
}

using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Scentra.PanelesVR.Interactions
{
    [RequireComponent(typeof(XRGrabInteractable))]
    [RequireComponent(typeof(TrainingObject))]
    public sealed class XRGrabEventBridge : MonoBehaviour
    {
        private XRGrabInteractable _grabInteractable;
        private TrainingObject _trainingObject;

        private void Awake()
        {
            _grabInteractable = GetComponent<XRGrabInteractable>();
            _trainingObject = GetComponent<TrainingObject>();
        }

        private void OnEnable()
        {
            _grabInteractable.selectEntered.AddListener(OnGrabbed);
            _grabInteractable.selectExited.AddListener(OnReleased);
        }

        private void OnDisable()
        {
            _grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            _grabInteractable.selectExited.RemoveListener(OnReleased);
        }

        private void OnGrabbed(SelectEnterEventArgs args)
        {
            Publish(SimulationEventTypes.ObjectGrabbed);
        }

        private void OnReleased(SelectExitEventArgs args)
        {
            Publish(SimulationEventTypes.ObjectReleased);
        }

        private void Publish(string eventType)
        {
            var runtime = TrainingSessionRuntime.Instance;
            if (runtime == null)
                return;

            runtime.EventBus.Publish(SimulationEventFactory.Create(
                eventType,
                _trainingObject.ObjectId,
                true));
        }
    }
}

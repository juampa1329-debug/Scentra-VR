using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Scentra.PanelesVR.Interactions
{
    [RequireComponent(typeof(XRSocketInteractor))]
    public sealed class TrainingSocketInteractor : MonoBehaviour
    {
        [SerializeField] private string socketId = "socket";
        [SerializeField] private string acceptedObjectId = "";

        private XRSocketInteractor _socket;

        private void Awake()
        {
            _socket = GetComponent<XRSocketInteractor>();
        }

        private void OnEnable()
        {
            _socket.selectEntered.AddListener(OnSocketed);
            _socket.selectExited.AddListener(OnUnsocketed);
        }

        private void OnDisable()
        {
            _socket.selectEntered.RemoveListener(OnSocketed);
            _socket.selectExited.RemoveListener(OnUnsocketed);
        }

        private void OnSocketed(SelectEnterEventArgs args)
        {
            var trainingObject = args.interactableObject.transform.GetComponentInParent<TrainingObject>();
            if (trainingObject == null)
                return;

            var correct = string.IsNullOrWhiteSpace(acceptedObjectId) || trainingObject.ObjectId == acceptedObjectId;
            Publish(SimulationEventTypes.ObjectSocketed, trainingObject.ObjectId, correct, correct ? null : "wrong_socket_object");
        }

        private void OnUnsocketed(SelectExitEventArgs args)
        {
            var trainingObject = args.interactableObject.transform.GetComponentInParent<TrainingObject>();
            if (trainingObject == null)
                return;

            Publish(SimulationEventTypes.ObjectUnsocketed, trainingObject.ObjectId, true, null);
        }

        private void Publish(string eventType, string objectId, bool correct, string errorCode)
        {
            var runtime = TrainingSessionRuntime.Instance;
            if (runtime == null)
                return;

            runtime.EventBus.Publish(SimulationEventFactory.Create(
                eventType,
                objectId,
                correct,
                errorCode,
                metadata: new Dictionary<string, string>
                {
                    { "socket_id", socketId },
                    { "accepted_object_id", acceptedObjectId }
                }));
        }
    }
}

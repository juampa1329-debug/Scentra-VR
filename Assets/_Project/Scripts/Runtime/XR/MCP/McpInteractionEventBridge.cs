using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Interactions;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Scentra.PanelesVR.XR.MCP
{
    [RequireComponent(typeof(TrainingObject))]
    public sealed class McpInteractionEventBridge : MonoBehaviour
    {
        [SerializeField] private string simulationEvent = "interaction_event";
        [SerializeField] private bool correctByDefault = true;

        private XRGrabInteractable _grabInteractable;
        private TrainingObject _trainingObject;

        private void Awake()
        {
            _grabInteractable = GetComponent<XRGrabInteractable>();
            _trainingObject = GetComponent<TrainingObject>();
        }

        private void OnEnable()
        {
            if (_grabInteractable == null)
                return;

            _grabInteractable.selectEntered.AddListener(OnSelectEntered);
            _grabInteractable.selectExited.AddListener(OnSelectExited);
        }

        private void OnDisable()
        {
            if (_grabInteractable == null)
                return;

            _grabInteractable.selectEntered.RemoveListener(OnSelectEntered);
            _grabInteractable.selectExited.RemoveListener(OnSelectExited);
        }

        private void OnSelectEntered(SelectEnterEventArgs args)
        {
            Publish($"{simulationEvent}_grabbed");
        }

        private void OnSelectExited(SelectExitEventArgs args)
        {
            Publish($"{simulationEvent}_released");
        }

        private void Publish(string eventType)
        {
            var runtime = TrainingSessionRuntime.Instance;
            if (runtime == null)
                return;

            runtime.EventBus.Publish(new SimulationEvent(
                eventType,
                runtime.Clock.ElapsedSeconds,
                "student",
                _trainingObject.ObjectId,
                correctByDefault));
        }
    }
}

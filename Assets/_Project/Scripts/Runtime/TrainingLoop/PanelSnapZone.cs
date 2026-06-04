using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Interactions;
using Scentra.PanelesVR.Procedure;
using UnityEngine;

namespace Scentra.PanelesVR.TrainingLoop
{
    [RequireComponent(typeof(SphereCollider))]
    [RequireComponent(typeof(SnapPoint))]
    public sealed class PanelSnapZone : MonoBehaviour
    {
        [SerializeField] private bool snapPanelWhenValid = true;

        private SnapPoint _snapPoint;
        private PanelPlacementValidator _validator;
        private ProcedureProgressTracker _progressTracker;
        private MultiStepProcedureManager _multiStepProcedure;

        private void Awake()
        {
            _snapPoint = GetComponent<SnapPoint>();
            _validator = RuntimeServices.Resolve<PanelPlacementValidator>();
            _progressTracker = RuntimeServices.Resolve<ProcedureProgressTracker>();
            _multiStepProcedure = RuntimeServices.Resolve<MultiStepProcedureManager>();

            var trigger = GetComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = Mathf.Max(trigger.radius, 0.65f);
        }

        private void OnTriggerEnter(Collider other)
        {
            var panel = other.GetComponentInParent<SolarPanelInteractable>();
            if (panel != null)
                panel.EnterSnapZone(this);
        }

        private void OnTriggerExit(Collider other)
        {
            var panel = other.GetComponentInParent<SolarPanelInteractable>();
            if (panel != null)
                panel.ExitSnapZone(this);
        }

        public PlacementEvent ValidateAndPublish(SolarPanelInteractable panel)
        {
            var trainingObject = panel != null ? panel.TrainingObject : null;
            var sequenceValid = _multiStepProcedure != null
                ? _multiStepProcedure.CanPerformStep(ProcedureStepIds.InstallPanel)
                : _progressTracker == null || _progressTracker.ValidatePlacementSequence(trainingObject != null ? trainingObject.ObjectId : string.Empty);
            var placement = _validator != null
                ? _validator.Validate(trainingObject, _snapPoint, sequenceValid)
                : new PlacementEvent { PanelObjectId = trainingObject != null ? trainingObject.ObjectId : string.Empty, SnapZoneId = _snapPoint.SnapPointId, Correct = sequenceValid, SequenceValid = sequenceValid };

            if (placement.Correct && snapPanelWhenValid && trainingObject != null)
            {
                trainingObject.transform.SetPositionAndRotation(_snapPoint.transform.position, _snapPoint.transform.rotation);
                LockInstalledPanel(trainingObject);
            }

            PublishPlacement(placement);
            return placement;
        }

        private static void LockInstalledPanel(TrainingObject trainingObject)
        {
            if (trainingObject == null || !trainingObject.TryGetComponent<Rigidbody>(out var body))
                return;

            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.useGravity = false;
            body.isKinematic = true;

            if (trainingObject.TryGetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>(out var grabInteractable))
                grabInteractable.enabled = false;

            if (trainingObject.TryGetComponent<XRGrabEventBridge>(out var eventBridge))
                eventBridge.enabled = false;

            if (trainingObject.TryGetComponent<QuestReadyGrabInteractable>(out var questGrab))
                questGrab.enabled = false;
        }

        private static void PublishPlacement(PlacementEvent placement)
        {
            var eventBus = RuntimeServices.EventBus;
            if (eventBus == null)
                return;

            var eventType = placement.Correct ? SimulationEventTypes.PanelInstalled : SimulationEventTypes.PanelMisaligned;
            eventBus.Publish(SimulationEventFactory.Create(
                eventType,
                placement.PanelObjectId,
                placement.Correct,
                placement.ErrorCode,
                stepId: "panel_install",
                metadata: placement.ToMetadata()));
        }
    }
}

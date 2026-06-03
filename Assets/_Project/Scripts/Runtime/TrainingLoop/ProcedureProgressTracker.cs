using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.TrainingLoop
{
    public sealed class ProcedureProgressTracker : MonoBehaviour
    {
        private const string StepGrabPanel = "panel_grab";
        private const string StepMovePanel = "panel_move";
        private const string StepInstallPanel = "panel_install";
        private const string StepConnectPositive = "connect_positive";
        private const string StepConnectNegative = "connect_negative";
        private const int TotalSteps = 5;

        [SerializeField] private string panelObjectId = "xr_solarpanel_blender";
        [SerializeField] private bool disableWhenMultiStepManagerExists = true;

        private bool _disabledByMultiStepManager;
        public int CurrentStepIndex { get; private set; }
        public string CurrentStepId { get; private set; } = StepGrabPanel;
        public bool PanelGrabbed { get; private set; }
        public bool PanelMoved { get; private set; }
        public bool PanelInstalled { get; private set; }
        public bool PositiveCableConnected { get; private set; }
        public bool NegativeCableConnected { get; private set; }
        public float Progress01 => Mathf.Clamp01(CurrentStepIndex / (float)TotalSteps);
        public bool CanPlacePanel => PanelGrabbed && PanelMoved && !PanelInstalled;
        public bool CanConnectCables => PanelInstalled;

        private void OnEnable()
        {
            _disabledByMultiStepManager = disableWhenMultiStepManagerExists && FindFirstObjectByType<Procedure.MultiStepProcedureManager>() != null;
            if (_disabledByMultiStepManager)
                return;

            TrainingSessionRuntime.Instance?.EventBus.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);
            PublishStepStarted(StepGrabPanel);
        }

        private void OnDisable()
        {
            if (_disabledByMultiStepManager)
                return;

            TrainingSessionRuntime.Instance?.EventBus.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnSimulationEvent(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.CableConnected && evt.Correct == true)
            {
                TrackCableConnection(evt);
                return;
            }

            if ((evt.EventType == SimulationEventTypes.PolarityError ||
                 evt.EventType == SimulationEventTypes.WrongSocket ||
                 evt.EventType == SimulationEventTypes.CableMismatch ||
                 evt.EventType == SimulationEventTypes.ElectricalConnectionIncomplete) && !CanConnectCables)
            {
                PublishProcedureError(evt.ObjectId, "panel_must_be_installed_before_wiring");
                return;
            }

            if (evt.ObjectId != panelObjectId)
                return;

            if (evt.EventType == SimulationEventTypes.ObjectGrabbed && !PanelGrabbed)
            {
                PanelGrabbed = true;
                CurrentStepIndex = 1;
                PublishStepCompleted(StepGrabPanel);
                PublishStepStarted(StepMovePanel);
            }
            else if (evt.EventType == SimulationEventTypes.ObjectMoved && !PanelMoved)
            {
                PanelMoved = true;
                CurrentStepIndex = 2;
                PublishStepCompleted(StepMovePanel);
                PublishStepStarted(StepInstallPanel);
            }
            else if (evt.EventType == SimulationEventTypes.PanelInstalled && evt.Correct == true)
            {
                PanelInstalled = true;
                CurrentStepIndex = 3;
                CurrentStepId = StepInstallPanel;
                PublishStepCompleted(StepInstallPanel);
                PublishStepStarted(StepConnectPositive);
            }
        }

        public bool ValidatePlacementSequence(string objectId)
        {
            if (objectId == panelObjectId && CanPlacePanel)
                return true;

            PublishProcedureError(objectId, "incorrect_installation_sequence");
            return false;
        }

        private void TrackCableConnection(ISimulationEvent evt)
        {
            if (!CanConnectCables)
            {
                PublishProcedureError(evt.ObjectId, "panel_must_be_installed_before_wiring");
                return;
            }

            if (!evt.Metadata.TryGetValue("actual_polarity", out var polarity))
                return;

            if (polarity == "Positive" && !PositiveCableConnected)
            {
                PositiveCableConnected = true;
                CurrentStepIndex = Mathf.Max(CurrentStepIndex, 4);
                PublishStepCompleted(StepConnectPositive);

                if (!NegativeCableConnected)
                    PublishStepStarted(StepConnectNegative);
            }
            else if (polarity == "Negative" && !NegativeCableConnected)
            {
                if (!PositiveCableConnected)
                {
                    PublishProcedureError(evt.ObjectId, "positive_cable_required_before_negative");
                    return;
                }

                NegativeCableConnected = true;
                CurrentStepIndex = Mathf.Max(CurrentStepIndex, 5);
                PublishStepCompleted(StepConnectNegative);
            }
        }

        private void PublishStepStarted(string stepId)
        {
            CurrentStepId = stepId;
            Publish(SimulationEventTypes.ProcedureStepStarted, stepId, true, null);
        }

        private void PublishStepCompleted(string stepId)
        {
            Publish(SimulationEventTypes.ProcedureStepCompleted, stepId, true, null);
        }

        private void PublishProcedureError(string objectId, string errorCode)
        {
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.ProcedureError,
                objectId,
                false,
                errorCode,
                stepId: CurrentStepId));
        }

        private static void Publish(string eventType, string stepId, bool correct, string errorCode)
        {
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                eventType,
                "procedure",
                correct,
                errorCode,
                stepId: stepId));
        }
    }
}

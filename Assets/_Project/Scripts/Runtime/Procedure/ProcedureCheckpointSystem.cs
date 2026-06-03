using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Procedure
{
    [RequireComponent(typeof(Collider))]
    public sealed class ProcedureCheckpointSystem : MonoBehaviour
    {
        [SerializeField] private string stepId;
        [SerializeField] private string checkpointId = "procedure_checkpoint";
        [SerializeField] private bool completeOnTriggerEnter = true;
        [SerializeField] private bool singleUse = true;

        private MultiStepProcedureManager _procedureManager;
        private bool _used;

        public string StepId => stepId;
        public string CheckpointId => checkpointId;

        private void Awake()
        {
            _procedureManager = FindFirstObjectByType<MultiStepProcedureManager>();
            var trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!completeOnTriggerEnter || _used && singleUse)
                return;

            CompleteCheckpoint();
        }

        public void CompleteCheckpoint()
        {
            if (_used && singleUse)
                return;

            _used = true;

            if (_procedureManager != null)
            {
                _procedureManager.PublishCheckpoint(stepId, checkpointId);
                return;
            }

            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                ResolveEventType(stepId),
                checkpointId,
                true,
                stepId: stepId));
        }

        private static string ResolveEventType(string id)
        {
            return id switch
            {
                ProcedureStepIds.VerifyPpe => SimulationEventTypes.PpeVerified,
                ProcedureStepIds.VerifyStructure => SimulationEventTypes.StructureVerified,
                ProcedureStepIds.InstallSupport => SimulationEventTypes.SupportInstalled,
                ProcedureStepIds.FixSupport => SimulationEventTypes.SupportFixed,
                ProcedureStepIds.ValidatePolarity => SimulationEventTypes.PolarityVerified,
                ProcedureStepIds.VerifyConnections => SimulationEventTypes.ConnectionsVerified,
                ProcedureStepIds.ActivateSystem => SimulationEventTypes.SystemActivated,
                _ => SimulationEventTypes.ProcedureStepCompleted
            };
        }
    }
}

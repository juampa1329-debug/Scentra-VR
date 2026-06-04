using System.Collections.Generic;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Procedure
{
    public sealed class MultiStepProcedureManager : MonoBehaviour
    {
        [SerializeField] private bool publishSessionCompletedOnFinalStep = true;
        [SerializeField] private string procedureId = "solar_installation_full";
        [SerializeField] private ProcedureDefinition procedureDefinition;

        private StepProgressTracker _progress;
        private ProcedureSequenceValidator _sequenceValidator;
        private SafetyProcedureValidator _safetyValidator;

        public ProcedureDefinition Definition => procedureDefinition;
        public AssessmentProfile AssessmentProfile => procedureDefinition != null ? procedureDefinition.AssessmentProfile : null;
        public StepProgressTracker Progress => _progress;
        public string CurrentStepId => _progress?.CurrentStep?.StepId ?? string.Empty;
        public string CurrentStepName => _progress?.CurrentStep?.DisplayName ?? "Procedimiento completado";
        public float Progress01 => _progress?.Progress01 ?? 0f;

        private void Awake()
        {
            if (procedureDefinition != null && !string.IsNullOrWhiteSpace(procedureDefinition.ProcedureId))
                procedureId = procedureDefinition.ProcedureId;

            _progress = new StepProgressTracker(CreateRuntimeSteps());
            _sequenceValidator = new ProcedureSequenceValidator(_progress);
            _safetyValidator = new SafetyProcedureValidator(_progress);
            ServiceRegistry.Register(this);
        }

        private void OnEnable()
        {
            RuntimeServices.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);
            PublishStepStarted(_progress.CurrentStep);
        }

        private void OnDisable()
        {
            RuntimeServices.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        public bool CanPerformStep(string stepId)
        {
            return _progress?.CurrentStep != null && _progress.CurrentStep.StepId == stepId;
        }

        public void PublishCheckpoint(string stepId, string objectId)
        {
            var step = _progress.FindById(stepId);
            if (step == null)
                return;

            RuntimeServices.Publish(SimulationEventFactory.Create(
                step.ExpectedEventType,
                string.IsNullOrWhiteSpace(objectId) ? step.StepId : objectId,
                true,
                stepId: step.StepId,
                metadata: BuildMetadata(step)));
        }

        private void OnSimulationEvent(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.ProcedureStepStarted ||
                evt.EventType == SimulationEventTypes.ProcedureStepCompleted ||
                evt.EventType == SimulationEventTypes.ProcedureError ||
                evt.EventType == SimulationEventTypes.ScoreUpdated ||
                evt.EventType == SimulationEventTypes.EvaluationFinalized ||
                evt.EventType == SimulationEventTypes.SessionCompleted)
                return;

            var safety = _safetyValidator.Validate(evt);
            if (!safety.Valid)
            {
                PublishProcedureError(evt, safety);
                return;
            }

            var sequence = _sequenceValidator.Validate(evt);
            if (!sequence.Valid)
            {
                PublishProcedureError(evt, sequence);
                return;
            }

            if (sequence.Step == null)
                return;

            CompleteStep(sequence.Step);
        }

        private void CompleteStep(ProcedureStepRuntime step)
        {
            if (step == null || step.Completed)
                return;

            step.Completed = true;
            step.CompletedAt = RuntimeServices.Clock?.ElapsedSeconds ?? Time.time;

            RuntimeServices.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.ProcedureStepCompleted,
                "procedure",
                true,
                stepId: step.StepId,
                metadata: BuildMetadata(step)));

            if (_progress.Complete)
            {
                if (publishSessionCompletedOnFinalStep)
                    PublishSessionCompleted();
                return;
            }

            PublishStepStarted(_progress.CurrentStep);
        }

        private void PublishStepStarted(ProcedureStepRuntime step)
        {
            if (step == null)
                return;

            step.StartedAt = RuntimeServices.Clock?.ElapsedSeconds ?? Time.time;
            RuntimeServices.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.ProcedureStepStarted,
                "procedure",
                true,
                stepId: step.StepId,
                metadata: BuildMetadata(step)));
        }

        private void PublishProcedureError(ISimulationEvent source, ProcedureValidationResult result)
        {
            RuntimeServices.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.ProcedureError,
                source.ObjectId,
                false,
                result.ErrorCode,
                stepId: result.Step != null ? result.Step.StepId : CurrentStepId,
                metadata: new Dictionary<string, string>
                {
                    { "procedure_id", procedureId },
                    { "current_step", CurrentStepId },
                    { "attempted_event", source.EventType },
                    { "message", result.Message ?? string.Empty },
                    { "progress", Progress01.ToString("0.00") }
                }));
        }

        private void PublishSessionCompleted()
        {
            RuntimeServices.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.SessionCompleted,
                procedureId,
                true,
                stepId: ProcedureStepIds.ActivateSystem,
                metadata: new Dictionary<string, string>
                {
                    { "procedure_id", procedureId },
                    { "completed_steps", _progress.CompletedCount.ToString() },
                    { "total_steps", _progress.TotalCount.ToString() },
                    { "progress", "1.00" }
                }));
        }

        private List<ProcedureStepRuntime> CreateRuntimeSteps()
        {
            var configured = procedureDefinition != null ? procedureDefinition.CreateRuntimeSteps() : null;
            return configured != null && configured.Count > 0 ? configured : CreateDefaultSteps();
        }

        private Dictionary<string, string> BuildMetadata(ProcedureStepRuntime step)
        {
            return new Dictionary<string, string>
            {
                { "procedure_id", procedureId },
                { "step_id", step.StepId },
                { "step_name", step.DisplayName },
                { "step_index", step.OrderIndex.ToString() },
                { "completed_steps", _progress.CompletedCount.ToString() },
                { "total_steps", _progress.TotalCount.ToString() },
                { "progress", _progress.Progress01.ToString("0.00") },
                { "safety_critical", step.SafetyCritical.ToString() }
            };
        }

        private static List<ProcedureStepRuntime> CreateDefaultSteps()
        {
            return new List<ProcedureStepRuntime>
            {
                Step(ProcedureStepIds.VerifyPpe, "Verificar EPP", SimulationEventTypes.PpeVerified, 1, true),
                Step(ProcedureStepIds.VerifyStructure, "Verificar estructura", SimulationEventTypes.StructureVerified, 2, true, ProcedureStepIds.VerifyPpe),
                Step(ProcedureStepIds.InstallSupport, "Instalar soporte", SimulationEventTypes.SupportInstalled, 3, false, ProcedureStepIds.VerifyStructure),
                Step(ProcedureStepIds.FixSupport, "Fijar soporte", SimulationEventTypes.SupportFixed, 4, true, ProcedureStepIds.InstallSupport),
                Step(ProcedureStepIds.InstallPanel, "Instalar panel", SimulationEventTypes.PanelInstalled, 5, false, ProcedureStepIds.FixSupport),
                Step(ProcedureStepIds.ConnectPositive, "Conectar positivo", SimulationEventTypes.CableConnected, 6, true, ProcedureStepIds.InstallPanel),
                Step(ProcedureStepIds.ConnectNegative, "Conectar negativo", SimulationEventTypes.CableConnected, 7, true, ProcedureStepIds.ConnectPositive),
                Step(ProcedureStepIds.ValidatePolarity, "Validar polaridad", SimulationEventTypes.PolarityVerified, 8, true, ProcedureStepIds.ConnectNegative),
                Step(ProcedureStepIds.VerifyConnections, "Verificar conexiones", SimulationEventTypes.ConnectionsVerified, 9, true, ProcedureStepIds.ValidatePolarity),
                Step(ProcedureStepIds.ActivateSystem, "Activar sistema", SimulationEventTypes.SystemActivated, 10, true, ProcedureStepIds.VerifyConnections)
            };
        }

        private static ProcedureStepRuntime Step(string id, string name, string expectedEvent, int order, bool safetyCritical, params string[] required)
        {
            return new ProcedureStepRuntime
            {
                StepId = id,
                DisplayName = name,
                ExpectedEventType = expectedEvent,
                OrderIndex = order,
                SafetyCritical = safetyCritical,
                RequiredPreviousStepIds = new List<string>(required)
            };
        }
    }
}

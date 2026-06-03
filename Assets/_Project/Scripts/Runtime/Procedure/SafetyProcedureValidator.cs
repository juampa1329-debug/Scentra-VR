using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Procedure
{
    public sealed class SafetyProcedureValidator
    {
        private readonly StepProgressTracker _progress;

        public SafetyProcedureValidator(StepProgressTracker progress)
        {
            _progress = progress;
        }

        public ProcedureValidationResult Validate(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.DangerousConnection ||
                evt.EventType == SimulationEventTypes.SafetyViolation)
            {
                return new ProcedureValidationResult(false, _progress.CurrentStep, "safety_violation", "Accion insegura detectada.");
            }

            if ((evt.EventType == SimulationEventTypes.CableConnected ||
                 evt.EventType == SimulationEventTypes.PolarityError) &&
                !_progress.IsCompleted(ProcedureStepIds.InstallPanel))
            {
                return new ProcedureValidationResult(false, _progress.FindById(ProcedureStepIds.InstallPanel), "panel_required_before_wiring", "El panel debe instalarse antes del cableado.");
            }

            if (evt.EventType == SimulationEventTypes.SystemActivated &&
                (!_progress.IsCompleted(ProcedureStepIds.ValidatePolarity) ||
                 !_progress.IsCompleted(ProcedureStepIds.VerifyConnections)))
            {
                return new ProcedureValidationResult(false, _progress.FindById(ProcedureStepIds.ActivateSystem), "activation_before_electrical_validation", "No se puede activar sin validar polaridad y conexiones.");
            }

            return new ProcedureValidationResult(true, null, null, null);
        }
    }
}

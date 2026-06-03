using System.Linq;
using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Procedure
{
    public sealed class ProcedureSequenceValidator
    {
        private readonly StepProgressTracker _progress;

        public ProcedureSequenceValidator(StepProgressTracker progress)
        {
            _progress = progress;
        }

        public ProcedureValidationResult Validate(ISimulationEvent evt)
        {
            var targetStep = ResolveTargetStep(evt);
            if (targetStep == null)
                return new ProcedureValidationResult(true, null, null, null);

            if (targetStep.Completed)
                return new ProcedureValidationResult(false, targetStep, "duplicate_step", "Este paso ya fue completado.");

            if (targetStep.RequiredPreviousStepIds.Any(required => !_progress.IsCompleted(required)))
                return new ProcedureValidationResult(false, targetStep, "missing_required_previous_step", "Hay pasos previos obligatorios sin completar.");

            if (_progress.HasSkippedStepsBefore(targetStep))
                return new ProcedureValidationResult(false, targetStep, "step_skipped", "El procedimiento debe completarse en orden.");

            if (evt.Correct == false)
                return new ProcedureValidationResult(false, targetStep, string.IsNullOrWhiteSpace(evt.ErrorCode) ? "incorrect_step_action" : evt.ErrorCode, "La accion no cumple el criterio del paso.");

            return new ProcedureValidationResult(true, targetStep, null, null);
        }

        private ProcedureStepRuntime ResolveTargetStep(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.CableConnected &&
                evt.Metadata.TryGetValue("actual_polarity", out var polarity))
            {
                return _progress.FindById(polarity == "Positive"
                    ? ProcedureStepIds.ConnectPositive
                    : ProcedureStepIds.ConnectNegative);
            }

            return _progress.FindByEvent(evt.EventType);
        }
    }
}

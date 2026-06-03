using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;

namespace Scentra.PanelesVR.AIInstructor
{
    public sealed class ProceduralGuidanceEngine
    {
        public InstructorResponse Evaluate(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.ProcedureStepStarted)
            {
                var stepName = evt.Metadata.TryGetValue("step_name", out var value) ? value : evt.StepId;
                return new InstructorResponse(true, FeedbackType.Procedural, $"Siguiente paso: {stepName}.", "Explica brevemente el objetivo del paso.", false);
            }

            if (evt.EventType != SimulationEventTypes.ProcedureError)
                return InstructorResponse.None;

            return evt.ErrorCode switch
            {
                "missing_required_previous_step" or "step_skipped" =>
                    new InstructorResponse(true, FeedbackType.Corrective, "Hay un paso previo sin completar. Vuelve a la guia y completa la secuencia.", "Corrige omision procedural.", false),
                "panel_required_before_wiring" or "panel_must_be_installed_before_wiring" =>
                    new InstructorResponse(true, FeedbackType.Corrective, "Debes instalar y asegurar el panel antes de iniciar el cableado.", "Refuerza orden mecanico antes de DC.", false),
                "positive_cable_required_before_negative" =>
                    new InstructorResponse(true, FeedbackType.Corrective, "Conecta primero el cable positivo y luego el negativo.", "Refuerza secuencia segura de cableado.", false),
                "activation_before_electrical_validation" =>
                    new InstructorResponse(true, FeedbackType.Safety, "Debes validar polaridad y conexiones antes de activar el sistema.", "Bloquea activacion insegura.", true),
                _ =>
                    new InstructorResponse(true, FeedbackType.Corrective, "Debes completar el procedimiento en el orden indicado.", "Correccion procedural general.", false)
            };
        }
    }
}

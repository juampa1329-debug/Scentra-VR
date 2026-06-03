using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;

namespace Scentra.PanelesVR.AIInstructor
{
    public sealed class SafetyInstructionSystem
    {
        public InstructorResponse Evaluate(ISimulationEvent evt)
        {
            if (evt.EventType != SimulationEventTypes.SafetyViolation && evt.EventType != SimulationEventTypes.DangerousConnection)
                return InstructorResponse.None;

            if (evt.ErrorCode == "dangerous_energized_connection")
                return new InstructorResponse(true, FeedbackType.Safety, "Debes apagar el breaker primero. No conectes componentes energizados.", "Explica riesgo de arco electrico y bloqueo de energia.", true);

            if (evt.ErrorCode == "missing_ppe")
                return new InstructorResponse(true, FeedbackType.Safety, "Verifica el EPP antes de manipular herramientas o conexiones.", "Refuerza casco, guantes, gafas y control previo.", true);

            if (evt.ErrorCode == "activation_without_electrical_checks")
                return new InstructorResponse(true, FeedbackType.Safety, "No actives el sistema sin comprobar polaridad y conexiones.", "Refuerza verificacion electrica previa.", true);

            var message = evt.Metadata.TryGetValue("safety_message", out var text) ? text : "Riesgo de seguridad detectado.";
            return new InstructorResponse(true, FeedbackType.Safety, message, "Deten la accion y corrige el riesgo antes de continuar.", true);
        }
    }
}

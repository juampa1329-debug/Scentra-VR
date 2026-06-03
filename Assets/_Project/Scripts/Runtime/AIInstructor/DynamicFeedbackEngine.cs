using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;

namespace Scentra.PanelesVR.AIInstructor
{
    public sealed class DynamicFeedbackEngine
    {
        public InstructorResponse Evaluate(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.PanelInstalled && evt.Correct == true)
                return new InstructorResponse(true, FeedbackType.Success, "Bien. El panel quedo instalado; ahora continua con el cableado en secuencia.", "Refuerzo positivo y transicion.", false);

            if (evt.EventType == SimulationEventTypes.SupportFixed && evt.Correct == true)
                return new InstructorResponse(true, FeedbackType.Success, "Soporte asegurado. Ya puedes instalar el panel sobre la estructura.", "Confirma prerequisito mecanico.", false);

            if (evt.EventType == SimulationEventTypes.PolarityError)
                return new InstructorResponse(true, FeedbackType.Corrective, "La polaridad esta invertida. Revisa los simbolos antes de conectar.", "Correccion tecnica de DC.", false);

            if (evt.EventType == SimulationEventTypes.CableConnected && evt.Correct == true)
                return new InstructorResponse(true, FeedbackType.Success, "Conexion correcta. Mantente atento al siguiente punto electrico.", "Refuerzo electrico.", false);

            if (evt.EventType == SimulationEventTypes.WrongToolUsed)
                return new InstructorResponse(true, FeedbackType.Corrective, "Esa herramienta no corresponde a este paso.", "Sugiere cambiar de herramienta.", false);

            return InstructorResponse.None;
        }
    }
}

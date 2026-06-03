using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;

namespace Scentra.PanelesVR.AIInstructor
{
    public sealed class ContextualHintSystem
    {
        public InstructorResponse CreateHint(ISimulationEvent context)
        {
            if (context == null)
                return new InstructorResponse(true, FeedbackType.Hint, "Observa la guia visual y realiza el siguiente paso del procedimiento.", "Pista generica por falta de contexto.", false);

            if (context.EventType == SimulationEventTypes.PolarityError)
                return new InstructorResponse(true, FeedbackType.Hint, "La polaridad esta invertida. Conecta positivo con positivo y negativo con negativo.", "Explica polaridad DC antes de repetir la conexion.", false);

            if (context.EventType == SimulationEventTypes.PanelMisaligned)
                return new InstructorResponse(true, FeedbackType.Hint, "Alinea el marco del panel con la zona marcada antes de soltarlo.", "Refuerza precision y control de manipulacion.", false);

            if (context.EventType == SimulationEventTypes.WrongToolUsed)
                return new InstructorResponse(true, FeedbackType.Hint, "Selecciona la herramienta indicada para el paso actual.", "Guia al estudiante hacia la herramienta correcta.", false);

            return new InstructorResponse(true, FeedbackType.Hint, "Compara tu accion con el paso actual y continua cuando la guia este en verde.", "Pista contextual de avance.", false);
        }
    }
}

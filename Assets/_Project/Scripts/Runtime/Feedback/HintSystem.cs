using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Feedback
{
    public sealed class HintSystem : MonoBehaviour
    {
        [SerializeField] private float hintCooldownSeconds = 4f;

        private ISimulationEvent _lastContext;
        private float _lastHintTime = -10f;

        public void SetContext(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.HintRequested || evt.EventType == SimulationEventTypes.ScoreUpdated)
                return;

            _lastContext = evt;
        }

        public void RequestHint()
        {
            if (Time.unscaledTime - _lastHintTime < hintCooldownSeconds)
                return;

            _lastHintTime = Time.unscaledTime;
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.HintRequested,
                "hint_system",
                true,
                metadata: new Dictionary<string, string>
                {
                    { "context_event", _lastContext?.EventType ?? string.Empty },
                    { "context_error", _lastContext?.ErrorCode ?? string.Empty }
                }));
        }

        public FeedbackMessage CreateContextualHint(ISimulationEvent hintEvent)
        {
            var message = MessageFor(_lastContext);
            return new FeedbackMessage(
                FeedbackType.Hint,
                message,
                "Entrega una pista breve y accionable.",
                hintEvent,
                false,
                null,
                new Color(0.25f, 0.58f, 1f),
                5f);
        }

        private static string MessageFor(ISimulationEvent context)
        {
            if (context == null)
                return "Sigue la guia visual y completa el siguiente paso del procedimiento.";

            if (context.EventType == SimulationEventTypes.PanelMisaligned)
                return "Alinea el marco del panel con la zona marcada antes de soltarlo.";
            if (context.EventType == SimulationEventTypes.PolarityError)
                return "Verifica el color y simbolo del conector antes de realizar la conexion.";
            if (context.EventType == SimulationEventTypes.ProcedureError)
            {
                if (context.ErrorCode == "panel_must_be_installed_before_wiring")
                    return "Completa la instalacion mecanica del panel antes de iniciar el cableado DC.";
                if (context.ErrorCode == "positive_cable_required_before_negative")
                    return "Conecta primero positivo con positivo; despues conecta negativo con negativo.";

                return "Revisa el orden: primero soporte, luego panel, despues cableado.";
            }
            if (context.EventType == SimulationEventTypes.SafetyViolation)
                return "Deten la accion, desenergiza el sistema y vuelve a validar seguridad.";
            if (context.EventType == SimulationEventTypes.ObjectGrabbed)
                return "Mueve el objeto lentamente y orientalo hacia su zona de instalacion.";

            return "Observa la zona resaltada y compara tu accion con el paso actual.";
        }
    }
}

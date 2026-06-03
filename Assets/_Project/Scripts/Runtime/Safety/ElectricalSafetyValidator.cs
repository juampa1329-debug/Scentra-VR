using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Safety
{
    public sealed class ElectricalSafetyValidator
    {
        private bool _polarityVerified;
        private bool _connectionsVerified;

        public void Track(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.PolarityVerified && evt.Correct != false)
                _polarityVerified = true;
            else if (evt.EventType == SimulationEventTypes.ConnectionsVerified && evt.Correct != false)
                _connectionsVerified = true;
        }

        public SafetyValidationResult Validate(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.DangerousConnection ||
                evt.ErrorCode == "dangerous_energized_connection")
            {
                return new SafetyValidationResult(
                    false,
                    "dangerous_energized_connection",
                    "Conexion energizada peligrosa detectada.",
                    "Desenergiza el circuito y repite la conexion siguiendo bloqueo/etiquetado.",
                    true);
            }

            if (evt.EventType == SimulationEventTypes.PolarityError)
            {
                return new SafetyValidationResult(
                    false,
                    "electrical_reverse_polarity_risk",
                    "Riesgo electrico por polaridad invertida.",
                    "Verifica positivo/negativo antes de continuar.",
                    true);
            }

            if (evt.EventType == SimulationEventTypes.SystemActivated && (!_polarityVerified || !_connectionsVerified))
            {
                return new SafetyValidationResult(
                    false,
                    "activation_without_electrical_checks",
                    "Activacion insegura sin validaciones electricas completas.",
                    "Valida polaridad y continuidad de conexiones antes de activar.",
                    true);
            }

            return SafetyValidationResult.Ok;
        }
    }
}

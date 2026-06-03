using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Safety
{
    public sealed class PPEValidator
    {
        public bool PpeVerified { get; private set; }

        public void Track(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.PpeVerified && evt.Correct != false)
                PpeVerified = true;
        }

        public SafetyValidationResult Validate(ISimulationEvent evt)
        {
            if (PpeVerified || !RequiresPpe(evt.EventType))
                return SafetyValidationResult.Ok;

            return new SafetyValidationResult(
                false,
                "missing_ppe",
                "EPP no verificado antes de una accion industrial.",
                "Completa la inspeccion de EPP antes de manipular equipos, herramientas o conexiones.",
                true);
        }

        private static bool RequiresPpe(string eventType)
        {
            return eventType == SimulationEventTypes.ToolUsed ||
                   eventType == SimulationEventTypes.WrongToolUsed ||
                   eventType == SimulationEventTypes.SupportInstalled ||
                   eventType == SimulationEventTypes.SupportFixed ||
                   eventType == SimulationEventTypes.PanelInstalled ||
                   eventType == SimulationEventTypes.CableConnected ||
                   eventType == SimulationEventTypes.PolarityVerified ||
                   eventType == SimulationEventTypes.ConnectionsVerified ||
                   eventType == SimulationEventTypes.SystemActivated;
        }
    }
}

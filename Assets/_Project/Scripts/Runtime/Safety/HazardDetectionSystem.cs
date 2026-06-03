using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Safety
{
    public sealed class HazardDetectionSystem
    {
        public SafetyValidationResult Validate(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.ObjectDropped)
            {
                return new SafetyValidationResult(
                    false,
                    "unsafe_object_handling",
                    "Manipulacion insegura: objeto o herramienta soltada.",
                    "Sujeta el objeto con control y evita caidas en zona de trabajo.",
                    false);
            }

            if (evt.EventType == SimulationEventTypes.WrongToolUsed)
            {
                return new SafetyValidationResult(
                    false,
                    "wrong_tool_safety_risk",
                    "Herramienta incorrecta aplicada al componente.",
                    "Selecciona la herramienta indicada para evitar dano o accidente.",
                    false);
            }

            if (evt.Metadata.TryGetValue("hazard_zone", out var hazardZone) && hazardZone == "true")
            {
                return new SafetyValidationResult(
                    false,
                    evt.Metadata.TryGetValue("hazard_code", out var code) ? code : "hazard_zone_entry",
                    "Ingreso a zona peligrosa.",
                    "Retira la mano o herramienta de la zona marcada y revisa el procedimiento.",
                    true);
            }

            return SafetyValidationResult.Ok;
        }
    }
}

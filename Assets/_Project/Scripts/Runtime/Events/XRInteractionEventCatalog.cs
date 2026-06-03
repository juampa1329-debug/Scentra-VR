using UnityEngine;

namespace Scentra.PanelesVR.Events
{
    [CreateAssetMenu(menuName = "Scentra/Events/XR Interaction Event Catalog")]
    public sealed class XRInteractionEventCatalog : ScriptableObject
    {
        public string[] EventTypes =
        {
            SimulationEventTypes.ObjectGrabbed,
            SimulationEventTypes.ObjectReleased,
            SimulationEventTypes.ObjectDropped,
            SimulationEventTypes.ToolUsed,
            SimulationEventTypes.PanelInstalled,
            SimulationEventTypes.CableConnected,
            SimulationEventTypes.PolarityError,
            SimulationEventTypes.SafetyViolation
        };
    }
}

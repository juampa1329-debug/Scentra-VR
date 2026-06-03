using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Interactions;
using UnityEngine;

namespace Scentra.PanelesVR.Electrical
{
    public sealed class PolarityValidator : MonoBehaviour
    {
        public ElectricalConnectionResult Validate(CablePolarity expected, CablePolarity actual)
        {
            if (expected == CablePolarity.Unknown || actual == CablePolarity.Unknown || expected == actual)
                return new ElectricalConnectionResult(true, SimulationEventTypes.PolarityVerified, null, false);

            return new ElectricalConnectionResult(false, SimulationEventTypes.PolarityError, "reverse_polarity", false);
        }
    }
}

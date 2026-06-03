using System;
using UnityEngine.Events;

namespace Scentra.PanelesVR.Events
{
    [Serializable]
    public sealed class SimulationEventUnityEvent : UnityEvent<ISimulationEvent>
    {
    }
}

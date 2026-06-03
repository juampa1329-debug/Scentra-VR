using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Interactions;
using UnityEngine;

namespace Scentra.PanelesVR.Electrical
{
    public sealed class ElectricalEventSystem : MonoBehaviour
    {
        public void PublishConnectionAttempt(ElectricalCable cable, ElectricalSocket socket)
        {
            Publish(SimulationEventTypes.ElectricalConnectionStarted, cable, socket, true, null, false);
        }

        public void PublishConnectionResult(ElectricalCable cable, ElectricalSocket socket, ElectricalConnectionResult result)
        {
            var eventType = result.EventType;
            if (result.Correct)
                eventType = SimulationEventTypes.CableConnected;
            else if (result.SafetyCritical)
                eventType = SimulationEventTypes.SafetyViolation;

            Publish(eventType, cable, socket, result.Correct, result.ErrorCode, result.SafetyCritical);
        }

        public void PublishDisconnected(CableConnector connector, ElectricalSocket socket)
        {
            var cable = connector != null ? connector.GetComponent<ElectricalCable>() : null;
            Publish(SimulationEventTypes.CableDisconnected, cable, socket, true, null, false);
        }

        private static void Publish(string eventType, ElectricalCable cable, ElectricalSocket socket, bool correct, string errorCode, bool safetyCritical)
        {
            var runtime = TrainingSessionRuntime.Instance;
            if (runtime == null)
                return;

            runtime.EventBus.Publish(SimulationEventFactory.Create(
                eventType,
                cable != null ? cable.CableId : "electrical_cable",
                correct,
                errorCode,
                stepId: "dc_wiring",
                metadata: new Dictionary<string, string>
                {
                    { "socket_id", socket != null ? socket.SocketId : string.Empty },
                    { "expected_polarity", socket != null ? socket.ExpectedPolarity.ToString() : CablePolarity.Unknown.ToString() },
                    { "actual_polarity", cable != null ? cable.Polarity.ToString() : CablePolarity.Unknown.ToString() },
                    { "cable_family", cable != null ? cable.CableFamily : string.Empty },
                    { "required_cable_family", socket != null ? socket.RequiredCableFamily : string.Empty },
                    { "safety_critical", safetyCritical.ToString() }
                }));
        }
    }
}

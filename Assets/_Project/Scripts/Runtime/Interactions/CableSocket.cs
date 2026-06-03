using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Electrical;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Interactions
{
    [RequireComponent(typeof(Collider))]
    public sealed class CableSocket : MonoBehaviour
    {
        [SerializeField] private string socketId = "cable_socket";
        [SerializeField] private CablePolarity expectedPolarity = CablePolarity.Unknown;
        [SerializeField] private bool lockConnectorOnCorrectConnection;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (TryGetComponent<ElectricalSocket>(out _))
                return;

            var connector = other.GetComponentInParent<CableConnector>();
            if (connector == null)
                return;

            var correct = expectedPolarity == CablePolarity.Unknown || connector.Polarity == expectedPolarity;
            var eventType = correct ? SimulationEventTypes.CableConnected : SimulationEventTypes.PolarityError;
            var errorCode = correct ? null : "reverse_polarity";

            if (correct && lockConnectorOnCorrectConnection)
                connector.transform.SetPositionAndRotation(transform.position, transform.rotation);

            Publish(eventType, connector, correct, errorCode);
        }

        private void Publish(string eventType, CableConnector connector, bool correct, string errorCode)
        {
            var runtime = TrainingSessionRuntime.Instance;
            if (runtime == null)
                return;

            runtime.EventBus.Publish(SimulationEventFactory.Create(
                eventType,
                connector.ConnectorId,
                correct,
                errorCode,
                metadata: new Dictionary<string, string>
                {
                    { "socket_id", socketId },
                    { "expected_polarity", expectedPolarity.ToString() },
                    { "actual_polarity", connector.Polarity.ToString() }
                }));
        }
    }
}

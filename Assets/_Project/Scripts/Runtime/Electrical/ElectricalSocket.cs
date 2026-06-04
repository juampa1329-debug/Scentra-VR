using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Interactions;
using UnityEngine;

namespace Scentra.PanelesVR.Electrical
{
    [RequireComponent(typeof(Collider))]
    public sealed class ElectricalSocket : MonoBehaviour
    {
        [SerializeField] private string socketId = "electrical_socket";
        [SerializeField] private CablePolarity expectedPolarity = CablePolarity.Unknown;
        [SerializeField] private string requiredCableFamily = "dc";
        [SerializeField] private bool lockConnectorOnCorrectConnection = true;
        [SerializeField] private bool requiresDeEnergizedConnection = true;

        private ConnectionValidator _connectionValidator;
        private ElectricalEventSystem _eventSystem;
        private CableConnector _connectedConnector;

        public string SocketId => socketId;
        public CablePolarity ExpectedPolarity => expectedPolarity;
        public string RequiredCableFamily => requiredCableFamily;
        public bool RequiresDeEnergizedConnection => requiresDeEnergizedConnection;
        public bool IsConnected => _connectedConnector != null;

        private void Awake()
        {
            var trigger = GetComponent<Collider>();
            trigger.isTrigger = true;

            _connectionValidator = RuntimeServices.Resolve<ConnectionValidator>();
            _eventSystem = RuntimeServices.Resolve<ElectricalEventSystem>();
        }

        private void OnTriggerEnter(Collider other)
        {
            var connector = other.GetComponentInParent<CableConnector>();
            if (connector == null)
                return;

            TryConnect(connector);
        }

        private void OnTriggerExit(Collider other)
        {
            var connector = other.GetComponentInParent<CableConnector>();
            if (connector == null || connector != _connectedConnector)
                return;

            connector.MarkDisconnected();
            _connectedConnector = null;
            _eventSystem?.PublishDisconnected(connector, this);
        }

        public bool TryConnect(CableConnector connector)
        {
            if (connector == null)
                return false;

            var cable = connector.GetComponent<ElectricalCable>();
            _eventSystem?.PublishConnectionAttempt(cable, this);

            var result = _connectionValidator != null
                ? _connectionValidator.Validate(cable, this)
                : new ElectricalConnectionResult(true, Events.SimulationEventTypes.ElectricalConnectionCompleted, null, false);

            if (result.Correct)
            {
                _connectedConnector = connector;
                connector.MarkConnected(socketId, lockConnectorOnCorrectConnection, transform);
            }

            _eventSystem?.PublishConnectionResult(cable, this, result);
            return result.Correct;
        }

        public bool Accepts(CableConnector connector)
        {
            if (connector == null)
                return false;

            return !IsConnected || _connectedConnector == connector;
        }
    }
}

using UnityEngine;

namespace Scentra.PanelesVR.Interactions
{
    [RequireComponent(typeof(QuestReadyGrabInteractable))]
    public sealed class CableConnector : MonoBehaviour
    {
        [SerializeField] private string connectorId = "cable_connector";
        [SerializeField] private CablePolarity polarity = CablePolarity.Unknown;
        [SerializeField] private string connectorFamily = "dc";
        [SerializeField] private bool energized;

        public string ConnectorId => connectorId;
        public CablePolarity Polarity => polarity;
        public string ConnectorFamily => connectorFamily;
        public bool Energized => energized;
        public bool IsConnected { get; private set; }
        public string ConnectedSocketId { get; private set; }

        public void MarkConnected(string socketId, bool lockTransform, Transform socketTransform)
        {
            IsConnected = true;
            ConnectedSocketId = socketId;

            if (lockTransform && socketTransform != null)
                transform.SetPositionAndRotation(socketTransform.position, socketTransform.rotation);

            if (TryGetComponent<Rigidbody>(out var body))
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
        }

        public void MarkDisconnected()
        {
            IsConnected = false;
            ConnectedSocketId = string.Empty;
        }
    }
}

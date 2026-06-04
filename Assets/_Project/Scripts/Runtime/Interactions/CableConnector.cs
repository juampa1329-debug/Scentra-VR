using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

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
                if (lockTransform)
                {
                    body.isKinematic = true;
                    body.useGravity = false;
                    SetGrabEnabled(false);
                }
            }
        }

        public void MarkDisconnected()
        {
            IsConnected = false;
            ConnectedSocketId = string.Empty;

            if (TryGetComponent<Rigidbody>(out var body))
            {
                body.isKinematic = false;
                body.useGravity = true;
                SetGrabEnabled(true);
            }
        }

        private void SetGrabEnabled(bool enabled)
        {
            if (TryGetComponent<XRGrabInteractable>(out var grabInteractable))
                grabInteractable.enabled = enabled;

            if (TryGetComponent<XRGrabEventBridge>(out var eventBridge))
                eventBridge.enabled = enabled;

            if (TryGetComponent<QuestReadyGrabInteractable>(out var questGrab))
                questGrab.enabled = enabled;
        }
    }
}

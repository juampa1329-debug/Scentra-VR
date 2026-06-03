using Scentra.PanelesVR.Interactions;
using UnityEngine;

namespace Scentra.PanelesVR.Electrical
{
    [RequireComponent(typeof(CableConnector))]
    public sealed class ElectricalCable : MonoBehaviour
    {
        [SerializeField] private string cableId = "electrical_cable";
        [SerializeField] private CablePolarity polarity = CablePolarity.Unknown;
        [SerializeField] private string cableFamily = "dc";
        [SerializeField] private bool energized;

        private CableConnector _connector;

        public string CableId => cableId;
        public CablePolarity Polarity => polarity == CablePolarity.Unknown && _connector != null ? _connector.Polarity : polarity;
        public string CableFamily => string.IsNullOrWhiteSpace(cableFamily) && _connector != null ? _connector.ConnectorFamily : cableFamily;
        public bool Energized => energized || (_connector != null && _connector.Energized);
        public CableConnector Connector => _connector;

        private void Awake()
        {
            _connector = GetComponent<CableConnector>();
            if (cableId == "electrical_cable" && _connector != null)
                cableId = _connector.ConnectorId;
        }
    }
}

using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Interactions;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Scentra.PanelesVR.TrainingLoop
{
    [RequireComponent(typeof(TrainingObject))]
    [RequireComponent(typeof(XRGrabInteractable))]
    public sealed class SolarPanelInteractable : MonoBehaviour
    {
        [SerializeField] private float movedThresholdMeters = 0.08f;

        private XRGrabInteractable _grabInteractable;
        private Vector3 _grabStartPosition;
        private bool _isGrabbed;
        private bool _movedEventPublished;
        private PanelSnapZone _currentSnapZone;

        public TrainingObject TrainingObject { get; private set; }

        private void Awake()
        {
            TrainingObject = GetComponent<TrainingObject>();
            _grabInteractable = GetComponent<XRGrabInteractable>();
        }

        private void OnEnable()
        {
            _grabInteractable.selectEntered.AddListener(OnGrabbed);
            _grabInteractable.selectExited.AddListener(OnReleased);
        }

        private void OnDisable()
        {
            _grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            _grabInteractable.selectExited.RemoveListener(OnReleased);
        }

        private void Update()
        {
            if (!_isGrabbed || _movedEventPublished)
                return;

            if (Vector3.Distance(_grabStartPosition, transform.position) < movedThresholdMeters)
                return;

            _movedEventPublished = true;
            Publish(SimulationEventTypes.ObjectMoved, true, null, new Dictionary<string, string>
            {
                { "moved_distance_m", Vector3.Distance(_grabStartPosition, transform.position).ToString("0.000") }
            });
        }

        public void EnterSnapZone(PanelSnapZone zone)
        {
            _currentSnapZone = zone;
        }

        public void ExitSnapZone(PanelSnapZone zone)
        {
            if (_currentSnapZone == zone)
                _currentSnapZone = null;
        }

        private void OnGrabbed(SelectEnterEventArgs args)
        {
            _isGrabbed = true;
            _grabStartPosition = transform.position;
            _movedEventPublished = false;
        }

        private void OnReleased(SelectExitEventArgs args)
        {
            _isGrabbed = false;

            if (_currentSnapZone != null)
            {
                _currentSnapZone.ValidateAndPublish(this);
                return;
            }

            Publish(SimulationEventTypes.PanelPlaced, false, "panel_outside_zone", new Dictionary<string, string>
            {
                { "snap_zone_id", string.Empty },
                { "position_error_m", "NaN" },
                { "angle_error_deg", "NaN" }
            });
        }

        private void Publish(string eventType, bool correct, string errorCode, Dictionary<string, string> metadata)
        {
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                eventType,
                TrainingObject.ObjectId,
                correct,
                errorCode,
                metadata: metadata));
        }
    }
}

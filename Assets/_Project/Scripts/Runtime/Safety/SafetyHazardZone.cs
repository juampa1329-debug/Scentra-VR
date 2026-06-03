using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Safety
{
    [RequireComponent(typeof(Collider))]
    public sealed class SafetyHazardZone : MonoBehaviour
    {
        [SerializeField] private string hazardId = "hazard_zone";
        [SerializeField] private string hazardCode = "hazard_zone_entry";
        [SerializeField] private string learnerMessage = "Zona peligrosa detectada.";

        private void Awake()
        {
            var trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.SafetyViolation,
                hazardId,
                false,
                hazardCode,
                metadata: new Dictionary<string, string>
                {
                    { "hazard_zone", "true" },
                    { "hazard_id", hazardId },
                    { "hazard_code", hazardCode },
                    { "safety_message", learnerMessage },
                    { "recommendation", "Retira el objeto de la zona peligrosa y continua desde el area segura." },
                    { "trigger_object", other.name }
                }));
        }
    }
}

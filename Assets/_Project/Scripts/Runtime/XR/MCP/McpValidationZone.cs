using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.XR.MCP
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class McpValidationZone : MonoBehaviour
    {
        [SerializeField] private string zoneId = "validation_zone";
        [SerializeField] private string validationType = "procedure";

        private void Reset()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            var runtime = TrainingSessionRuntime.Instance;
            if (runtime == null)
                return;

            runtime.EventBus.Publish(new SimulationEvent(
                "validation_zone_entered",
                runtime.Clock.ElapsedSeconds,
                "student",
                zoneId,
                true,
                null,
                new()
                {
                    { "validation_type", validationType },
                    { "collider", other.name }
                }));
        }
    }
}

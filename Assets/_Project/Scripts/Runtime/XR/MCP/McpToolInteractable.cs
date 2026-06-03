using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.XR.MCP
{
    public sealed class McpToolInteractable : MonoBehaviour
    {
        [SerializeField] private string toolId = "tool";
        [SerializeField] private string toolType = "generic";
        [SerializeField] private string validTargetTag = "TrainingTarget";

        private void OnCollisionEnter(Collision collision)
        {
            if (!collision.collider.CompareTag(validTargetTag))
                return;

            var runtime = TrainingSessionRuntime.Instance;
            if (runtime == null)
                return;

            runtime.EventBus.Publish(new SimulationEvent(
                "tool_used",
                runtime.Clock.ElapsedSeconds,
                "student",
                toolId,
                true,
                null,
                new()
                {
                    { "tool_type", toolType },
                    { "target", collision.collider.name }
                }));
        }
    }
}

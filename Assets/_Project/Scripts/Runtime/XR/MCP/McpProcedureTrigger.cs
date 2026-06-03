using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.XR.MCP
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class McpProcedureTrigger : MonoBehaviour
    {
        [SerializeField] private string triggerId = "procedure_trigger";
        [SerializeField] private string stepId = "step";
        [SerializeField] private string requiredEvent = "procedure_triggered";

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
                requiredEvent,
                runtime.Clock.ElapsedSeconds,
                "student",
                triggerId,
                true,
                null,
                new()
                {
                    { "step_id", stepId },
                    { "trigger_object", other.name }
                }));
        }
    }
}

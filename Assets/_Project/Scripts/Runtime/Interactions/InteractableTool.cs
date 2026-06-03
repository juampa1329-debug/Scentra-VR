using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Interactions
{
    [RequireComponent(typeof(QuestReadyGrabInteractable))]
    public sealed class InteractableTool : MonoBehaviour
    {
        [SerializeField] private string toolType = "generic_tool";
        [SerializeField] private string validTargetTag = "TrainingTarget";

        private TrainingObject _trainingObject;

        private void Awake()
        {
            _trainingObject = GetComponent<TrainingObject>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!collision.collider.CompareTag(validTargetTag))
                return;

            Publish(SimulationEventTypes.ToolUsed, collision.collider.name, true, null);
        }

        public void PublishWrongToolUse(string targetId)
        {
            Publish(SimulationEventTypes.WrongToolUsed, targetId, false, "wrong_tool_usage");
        }

        private void Publish(string eventType, string targetId, bool correct, string errorCode)
        {
            var runtime = TrainingSessionRuntime.Instance;
            if (runtime == null)
                return;

            runtime.EventBus.Publish(SimulationEventFactory.Create(
                eventType,
                _trainingObject.ObjectId,
                correct,
                errorCode,
                metadata: new Dictionary<string, string>
                {
                    { "tool_type", toolType },
                    { "target_id", targetId }
                }));
        }
    }
}

using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Interactions;
using UnityEngine;

namespace Scentra.PanelesVR.Tools
{
    [RequireComponent(typeof(QuestReadyGrabInteractable))]
    [RequireComponent(typeof(TrainingObject))]
    public sealed class ToolInteractionSystem : MonoBehaviour
    {
        [SerializeField] private XRToolType toolType = XRToolType.Unknown;
        [SerializeField] private string toolId = "xr_tool";
        [SerializeField] private float minimumSecondsBetweenUses = 0.45f;

        private TrainingObject _trainingObject;
        private ToolValidationSystem _validator;
        private float _lastUseTime = -10f;

        public XRToolType ToolType => toolType;
        public string ToolId => string.IsNullOrWhiteSpace(toolId) && _trainingObject != null ? _trainingObject.ObjectId : toolId;

        private void Awake()
        {
            _trainingObject = GetComponent<TrainingObject>();
            _validator = FindFirstObjectByType<ToolValidationSystem>();
            if (string.IsNullOrWhiteSpace(toolId))
                toolId = _trainingObject.ObjectId;
        }

        private void OnTriggerEnter(Collider other)
        {
            var target = other.GetComponentInParent<ToolTargetZone>();
            if (target == null)
                return;

            TryUse(target);
        }

        public void TryUse(ToolTargetZone target)
        {
            if (Time.unscaledTime - _lastUseTime < minimumSecondsBetweenUses)
                return;

            _lastUseTime = Time.unscaledTime;
            var result = _validator != null
                ? _validator.Validate(this, target)
                : new ToolUseResult(true, SimulationEventTypes.ToolUsed, null, "Herramienta usada.");

            PublishToolEvent(result, target);
        }

        private void PublishToolEvent(ToolUseResult result, ToolTargetZone target)
        {
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                result.EventType,
                ToolId,
                result.Correct,
                result.ErrorCode,
                stepId: target != null ? target.StepId : null,
                metadata: new Dictionary<string, string>
                {
                    { "tool_id", ToolId },
                    { "tool_type", toolType.ToString() },
                    { "target_id", target != null ? target.TargetId : string.Empty },
                    { "required_tool", target != null ? target.RequiredTool.ToString() : XRToolType.Unknown.ToString() },
                    { "tool_message", result.Message ?? string.Empty },
                    { "safety_critical", target != null && target.SafetyCritical ? "true" : "false" }
                }));
        }
    }
}

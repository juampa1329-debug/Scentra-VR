using UnityEngine;

namespace Scentra.PanelesVR.Tools
{
    [RequireComponent(typeof(Collider))]
    public sealed class ToolTargetZone : MonoBehaviour
    {
        [SerializeField] private string targetId = "tool_target";
        [SerializeField] private XRToolType requiredTool = XRToolType.Unknown;
        [SerializeField] private string emitsEventType;
        [SerializeField] private string stepId;
        [SerializeField] private bool safetyCritical;

        public string TargetId => targetId;
        public XRToolType RequiredTool => requiredTool;
        public string EmitsEventType => emitsEventType;
        public string StepId => stepId;
        public bool SafetyCritical => safetyCritical;

        private void Awake()
        {
            var trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }
    }
}

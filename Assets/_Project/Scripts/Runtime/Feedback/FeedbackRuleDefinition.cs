using UnityEngine;

namespace Scentra.PanelesVR.Feedback
{
    [CreateAssetMenu(menuName = "Scentra/Feedback/Feedback Rule")]
    public sealed class FeedbackRuleDefinition : ScriptableObject
    {
        public string RuleId;
        public string EventType;
        public string ErrorCode;
        public FeedbackType Type = FeedbackType.Procedural;
        public string LearnerMessage;
        public string InstructorMessage;
        public bool SafetyCritical;
        public AudioClip AudioClip;
        public Color IndicatorColor = Color.white;
        [Range(0.5f, 10f)] public float DurationSeconds = 3f;
    }
}

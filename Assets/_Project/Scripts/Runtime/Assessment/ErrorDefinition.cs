using Scentra.PanelesVR.Data;
using UnityEngine;

namespace Scentra.PanelesVR.Assessment
{
    [CreateAssetMenu(menuName = "Scentra/Assessment/Error Definition")]
    public sealed class ErrorDefinition : ScriptableObject
    {
        public string ErrorCode;
        public ErrorSeverity Severity;
        public string LearnerMessage;
        public string InstructorMessage;
        public float ScorePenalty;
        public bool BlocksProgression;
    }
}

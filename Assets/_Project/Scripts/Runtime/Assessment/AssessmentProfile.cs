using UnityEngine;

namespace Scentra.PanelesVR.Assessment
{
    [CreateAssetMenu(menuName = "Scentra/Assessment/Assessment Profile")]
    public sealed class AssessmentProfile : ScriptableObject
    {
        [Range(0f, 1f)] public float SafetyWeight = 0.4f;
        [Range(0f, 1f)] public float ProcedureWeight = 0.3f;
        [Range(0f, 1f)] public float PrecisionWeight = 0.2f;
        [Range(0f, 1f)] public float TimeWeight = 0.1f;
        public float TargetCompletionSeconds = 600f;
        public float MaximumCompletionSeconds = 900f;
        public int ExpectedProcedureSteps = 0;
        public float PassingScore = 75f;
        public int MaxHintsBeforePenalty = 3;
        public float HintPenalty = 2f;
        public float MinorErrorPenalty = 2f;
        public float MajorErrorPenalty = 8f;
        public float CriticalErrorPenalty = 20f;
    }
}

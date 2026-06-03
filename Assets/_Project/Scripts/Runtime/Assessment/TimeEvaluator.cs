namespace Scentra.PanelesVR.Assessment
{
    public sealed class TimeEvaluator : IEvaluationCategoryEvaluator
    {
        public float Evaluate(AssessmentEvidence evidence, AssessmentProfile profile)
        {
            if (evidence.CompletionTimeSeconds <= profile.TargetCompletionSeconds)
                return 100f;

            if (evidence.CompletionTimeSeconds >= profile.MaximumCompletionSeconds)
                return 0f;

            var range = profile.MaximumCompletionSeconds - profile.TargetCompletionSeconds;
            var overTarget = evidence.CompletionTimeSeconds - profile.TargetCompletionSeconds;
            return ScoreMath.ClampScore(100f - (overTarget / range) * 100f);
        }
    }
}

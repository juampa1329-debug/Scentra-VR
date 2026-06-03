using System.Linq;
using Scentra.PanelesVR.Data;
using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Assessment
{
    public sealed class SafetyEvaluator : IEvaluationCategoryEvaluator
    {
        public float Evaluate(AssessmentEvidence evidence, AssessmentProfile profile)
        {
            var penalty = evidence.Errors
                .Where(error => error.Severity == ErrorSeverity.Critical || error.EventType == SimulationEventTypes.SafetyViolation)
                .Sum(error => PenaltyFor(error.Severity, profile));

            return ScoreMath.ClampScore(100f - penalty);
        }

        private static float PenaltyFor(ErrorSeverity severity, AssessmentProfile profile)
        {
            return severity switch
            {
                ErrorSeverity.Critical => profile.CriticalErrorPenalty,
                ErrorSeverity.Major => profile.MajorErrorPenalty,
                ErrorSeverity.Minor => profile.MinorErrorPenalty,
                _ => 0f
            };
        }
    }
}

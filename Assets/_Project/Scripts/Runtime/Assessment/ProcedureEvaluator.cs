using System.Linq;
using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Assessment
{
    public sealed class ProcedureEvaluator : IEvaluationCategoryEvaluator
    {
        public float Evaluate(AssessmentEvidence evidence, AssessmentProfile profile)
        {
            var procedureErrors = evidence.Events.Count(evt => evt.EventType == SimulationEventTypes.ProcedureError);
            var completedSteps = evidence.Events.Count(evt => evt.EventType == SimulationEventTypes.ProcedureStepCompleted);
            var expectedSteps = profile.ExpectedProcedureSteps <= 0 ? completedSteps : profile.ExpectedProcedureSteps;
            var completionScore = expectedSteps <= 0 ? 100f : (completedSteps / (float)expectedSteps) * 100f;
            var penalty = procedureErrors * profile.MajorErrorPenalty;

            return ScoreMath.ClampScore(completionScore - penalty);
        }
    }
}

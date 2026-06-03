using System.Linq;
using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Assessment
{
    public sealed class PrecisionEvaluator : IEvaluationCategoryEvaluator
    {
        public float Evaluate(AssessmentEvidence evidence, AssessmentProfile profile)
        {
            var precisionErrors = evidence.Events.Count(evt =>
                evt.EventType == SimulationEventTypes.PanelMisaligned ||
                evt.ErrorCode == "incorrect_alignment" ||
                evt.ErrorCode == "missing_screws");

            return ScoreMath.ClampScore(100f - precisionErrors * profile.MinorErrorPenalty);
        }
    }
}

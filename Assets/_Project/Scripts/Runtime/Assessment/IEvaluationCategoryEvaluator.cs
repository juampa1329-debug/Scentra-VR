namespace Scentra.PanelesVR.Assessment
{
    public interface IEvaluationCategoryEvaluator
    {
        float Evaluate(AssessmentEvidence evidence, AssessmentProfile profile);
    }
}

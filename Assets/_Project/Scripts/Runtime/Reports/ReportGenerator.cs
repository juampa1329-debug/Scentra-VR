using Scentra.PanelesVR.Data;

namespace Scentra.PanelesVR.Reports
{
    public sealed class ReportGenerator
    {
        private readonly EvaluationReportGenerator _evaluationReportGenerator = new();

        public string GenerateJson(AssessmentResult result, string sessionId)
        {
            return _evaluationReportGenerator.GenerateJson(result, sessionId);
        }
    }
}

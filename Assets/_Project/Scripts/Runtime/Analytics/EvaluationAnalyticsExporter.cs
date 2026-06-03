using Scentra.PanelesVR.Data;
using Scentra.PanelesVR.Reports;

namespace Scentra.PanelesVR.Analytics
{
    public sealed class EvaluationAnalyticsExporter
    {
        private readonly EvaluationReportGenerator _reportGenerator = new();

        public string ExportJson(AssessmentResult result, string sessionId)
        {
            return _reportGenerator.GenerateJson(result, sessionId);
        }
    }
}

using Scentra.PanelesVR.Analytics;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.Feedback;
using Scentra.PanelesVR.Logging;
using Scentra.PanelesVR.Procedure;
using Scentra.PanelesVR.Reports;
using Scentra.PanelesVR.XR;
using UnityEngine;

namespace Scentra.PanelesVR.Core
{
    public sealed class AppBootstrapper : MonoBehaviour
    {
        [SerializeField] private TrainingSessionRuntime sessionRuntime;
        [SerializeField] private XRInteractionLayerManager xrInteractionLayer;
        [SerializeField] private ProcedureManager procedureManager;
        [SerializeField] private AssessmentManager assessmentManager;
        [SerializeField] private FeedbackManager feedbackManager;
        [SerializeField] private SessionLoggerManager sessionLogger;
        [SerializeField] private AnalyticsManager analyticsManager;
        [SerializeField] private ReportManager reportManager;

        private void Awake()
        {
            ServiceRegistry.Clear();
            RegisterIfPresent(sessionRuntime);
            RegisterIfPresent(xrInteractionLayer);
            RegisterIfPresent(procedureManager);
            RegisterIfPresent(assessmentManager);
            RegisterIfPresent(feedbackManager);
            RegisterIfPresent(sessionLogger);
            RegisterIfPresent(analyticsManager);
            RegisterIfPresent(reportManager);
        }

        private static void RegisterIfPresent<TService>(TService service) where TService : Object
        {
            if (service != null)
                ServiceRegistry.Register(service);
        }
    }
}

using Scentra.PanelesVR.Analytics;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.AIInstructor;
using Scentra.PanelesVR.Electrical;
using Scentra.PanelesVR.Feedback;
using Scentra.PanelesVR.Logging;
using Scentra.PanelesVR.LMS;
using Scentra.PanelesVR.Platform;
using Scentra.PanelesVR.Procedure;
using Scentra.PanelesVR.Reports;
using Scentra.PanelesVR.Safety;
using Scentra.PanelesVR.Tools;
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
        [SerializeField] private XRIndustrialPlatformRuntime platformRuntime;
        [SerializeField] private PlatformServiceHub platformServiceHub;
        [SerializeField] private MultiStepProcedureManager multiStepProcedureManager;
        [SerializeField] private EvaluationManager evaluationManager;
        [SerializeField] private SafetyManager safetyManager;
        [SerializeField] private XRToolManager toolManager;
        [SerializeField] private AIInstructorManager aiInstructorManager;
        [SerializeField] private LMSIntegrationManager lmsIntegrationManager;
        [SerializeField] private ElectricalEventSystem electricalEventSystem;
        [SerializeField] private ConnectionValidator connectionValidator;

        private void Awake()
        {
            ServiceRegistry.Clear();
            RegisterSessionRuntime();
            RegisterSceneService(ref xrInteractionLayer);
            RegisterSceneService(ref procedureManager);
            RegisterSceneService(ref assessmentManager);
            RegisterSceneService(ref feedbackManager);
            RegisterSceneService(ref sessionLogger);
            RegisterSceneService(ref analyticsManager);
            RegisterSceneService(ref reportManager);
            RegisterSceneService(ref platformRuntime);
            RegisterSceneService(ref platformServiceHub);
            RegisterSceneService(ref multiStepProcedureManager);
            RegisterSceneService(ref evaluationManager);
            RegisterSceneService(ref safetyManager);
            RegisterSceneService(ref toolManager);
            RegisterSceneService(ref aiInstructorManager);
            RegisterSceneService(ref lmsIntegrationManager);
            RegisterSceneService(ref electricalEventSystem);
            RegisterSceneService(ref connectionValidator);
        }

        private static void RegisterIfPresent<TService>(TService service) where TService : Object
        {
            if (service != null)
                ServiceRegistry.Register(service);
        }

        private void RegisterSessionRuntime()
        {
            sessionRuntime = sessionRuntime != null ? sessionRuntime : ServiceRegistry.GetOrResolve<TrainingSessionRuntime>();
            RegisterIfPresent(sessionRuntime);
            if (sessionRuntime?.EventBus != null)
                ServiceRegistry.Register<Scentra.PanelesVR.Events.ISimulationEventBus>(sessionRuntime.EventBus);
            if (sessionRuntime?.Clock != null)
                ServiceRegistry.Register(sessionRuntime.Clock);
        }

        private static void RegisterSceneService<TService>(ref TService service) where TService : Object
        {
            service = service != null ? service : ServiceRegistry.GetOrResolve<TService>();
            RegisterIfPresent(service);
        }
    }
}

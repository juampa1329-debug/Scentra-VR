using Scentra.PanelesVR.AIInstructor;
using Scentra.PanelesVR.Analytics;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;
using Scentra.PanelesVR.LMS;
using Scentra.PanelesVR.Procedure;
using Scentra.PanelesVR.Safety;
using Scentra.PanelesVR.Tools;
using Scentra.PanelesVR.XR;
using UnityEngine;

namespace Scentra.PanelesVR.Platform
{
    public sealed class PlatformServiceHub : MonoBehaviour
    {
        public ISimulationEventBus EventBus { get; private set; }
        public XRInteractionLayerManager XR { get; private set; }
        public MultiStepProcedureManager Procedure { get; private set; }
        public EvaluationManager Evaluation { get; private set; }
        public AnalyticsManager Analytics { get; private set; }
        public FeedbackManager Feedback { get; private set; }
        public SafetyManager Safety { get; private set; }
        public XRToolManager Tools { get; private set; }
        public AIInstructorManager Instructor { get; private set; }
        public LMSIntegrationManager LMS { get; private set; }

        private void Awake()
        {
            EventBus = Core.TrainingSessionRuntime.Instance?.EventBus;
            XR = FindFirstObjectByType<XRInteractionLayerManager>();
            Procedure = FindFirstObjectByType<MultiStepProcedureManager>();
            Evaluation = FindFirstObjectByType<EvaluationManager>();
            Analytics = FindFirstObjectByType<AnalyticsManager>();
            Feedback = FindFirstObjectByType<FeedbackManager>();
            Safety = FindFirstObjectByType<SafetyManager>();
            Tools = FindFirstObjectByType<XRToolManager>();
            Instructor = FindFirstObjectByType<AIInstructorManager>();
            LMS = FindFirstObjectByType<LMSIntegrationManager>();
        }
    }
}

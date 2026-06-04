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
            EventBus = Core.RuntimeServices.EventBus;
            XR = Core.RuntimeServices.Resolve<XRInteractionLayerManager>();
            Procedure = Core.RuntimeServices.Resolve<MultiStepProcedureManager>();
            Evaluation = Core.RuntimeServices.Resolve<EvaluationManager>();
            Analytics = Core.RuntimeServices.Resolve<AnalyticsManager>();
            Feedback = Core.RuntimeServices.Resolve<FeedbackManager>();
            Safety = Core.RuntimeServices.Resolve<SafetyManager>();
            Tools = Core.RuntimeServices.Resolve<XRToolManager>();
            Instructor = Core.RuntimeServices.Resolve<AIInstructorManager>();
            LMS = Core.RuntimeServices.Resolve<LMSIntegrationManager>();
            Core.ServiceRegistry.Register(this);
        }
    }
}

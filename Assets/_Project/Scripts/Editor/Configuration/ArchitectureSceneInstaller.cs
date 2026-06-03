using Scentra.PanelesVR.Analytics;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Evaluation;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;
using Scentra.PanelesVR.Logging;
using Scentra.PanelesVR.Procedure;
using Scentra.PanelesVR.Reports;
using Scentra.PanelesVR.XR;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.Configuration
{
    public static class ArchitectureSceneInstaller
    {
        [MenuItem("Scentra/Project Setup/Add Core Architecture Managers")]
        public static void AddCoreArchitectureManagers()
        {
            var root = GameObject.Find("SYS_TrainingSessionRuntime");
            if (root == null)
                root = new GameObject("SYS_TrainingSessionRuntime");

            AddIfMissing<SimulationClock>(root);
            AddIfMissing<TrainingSessionRuntime>(root);
            AddIfMissing<SimulationEventLogger>(root);
            AddIfMissing<AppBootstrapper>(root);
            AddIfMissing<XRInteractionLayerManager>(root);
            AddIfMissing<ProcedureManager>(root);
            AddIfMissing<AssessmentManager>(root);
            AddIfMissing<EvaluationManager>(root);
            AddIfMissing<FeedbackManager>(root);
            AddIfMissing<SessionLoggerManager>(root);
            AddIfMissing<AnalyticsManager>(root);
            AddIfMissing<ReportManager>(root);
            AddIfMissing<SimulationEvaluationMcpBridge>(root);

            EditorUtility.SetDirty(root);
            Selection.activeGameObject = root;
        }

        private static void AddIfMissing<TComponent>(GameObject target) where TComponent : Component
        {
            if (target.GetComponent<TComponent>() == null)
                target.AddComponent<TComponent>();
        }
    }
}

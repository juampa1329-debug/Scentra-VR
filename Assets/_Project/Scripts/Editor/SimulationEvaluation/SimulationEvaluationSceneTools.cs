using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Evaluation;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.SimulationEvaluation
{
    public static class SimulationEvaluationSceneTools
    {
        [MenuItem("Scentra/Simulation Evaluation/Add Evaluation MCP Bridge")]
        public static void AddEvaluationBridge()
        {
            var runtime = Object.FindObjectOfType<TrainingSessionRuntime>();
            if (runtime == null)
            {
                var runtimeObject = new GameObject("SYS_TrainingSessionRuntime");
                runtimeObject.AddComponent<SimulationClock>();
                runtime = runtimeObject.AddComponent<TrainingSessionRuntime>();
            }

            var bridge = Object.FindObjectOfType<SimulationEvaluationMcpBridge>();
            if (bridge == null)
            {
                bridge = runtime.gameObject.AddComponent<SimulationEvaluationMcpBridge>();
                EditorUtility.SetDirty(runtime.gameObject);
            }

            Selection.activeObject = bridge.gameObject;
        }
    }
}

using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.Events
{
    public static class SimulationEventArchitectureInstaller
    {
        [MenuItem("Scentra/Events/Add Event Logger And Debug Emitter")]
        public static void AddEventTools()
        {
            var root = GameObject.Find("SYS_TrainingSessionRuntime");
            if (root == null)
            {
                root = new GameObject("SYS_TrainingSessionRuntime");
                root.AddComponent<SimulationClock>();
                root.AddComponent<TrainingSessionRuntime>();
            }

            if (root.GetComponent<SimulationEventLogger>() == null)
                root.AddComponent<SimulationEventLogger>();

            if (root.GetComponent<SimulationEventDebugEmitter>() == null)
                root.AddComponent<SimulationEventDebugEmitter>();

            EditorUtility.SetDirty(root);
            Selection.activeGameObject = root;
        }
    }
}

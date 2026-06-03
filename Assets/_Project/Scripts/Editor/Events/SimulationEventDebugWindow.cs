using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.Events
{
    public sealed class SimulationEventDebugWindow : EditorWindow
    {
        private string _eventType = SimulationEventTypes.ObjectGrabbed;
        private string _objectId = "debug_object";
        private string _actorId = "student";
        private string _stepId = "";
        private bool _correct = true;
        private string _errorCode = "";

        [MenuItem("Scentra/Events/Event Debug Tools")]
        public static void Open()
        {
            GetWindow<SimulationEventDebugWindow>("Event Debug Tools");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Emit Simulation Event", EditorStyles.boldLabel);
            _eventType = EditorGUILayout.TextField("Event Type", _eventType);
            _objectId = EditorGUILayout.TextField("Object Id", _objectId);
            _actorId = EditorGUILayout.TextField("Actor Id", _actorId);
            _stepId = EditorGUILayout.TextField("Step Id", _stepId);
            _correct = EditorGUILayout.Toggle("Correct", _correct);
            _errorCode = EditorGUILayout.TextField("Error Code", _errorCode);

            EditorGUILayout.Space();

            using (new EditorGUI.DisabledScope(!Application.isPlaying))
            {
                if (GUILayout.Button("Emit Event"))
                    EmitEvent();
            }

            if (!Application.isPlaying)
                EditorGUILayout.HelpBox("Enter Play Mode to emit events through TrainingSessionRuntime.", MessageType.Info);
        }

        private void EmitEvent()
        {
            if (TrainingSessionRuntime.Instance == null)
            {
                Debug.LogWarning("TrainingSessionRuntime is not available.");
                return;
            }

            var evt = SimulationEventFactory.Create(
                _eventType,
                _objectId,
                _correct,
                string.IsNullOrWhiteSpace(_errorCode) ? null : _errorCode,
                _actorId,
                string.IsNullOrWhiteSpace(_stepId) ? null : _stepId);

            TrainingSessionRuntime.Instance.EventBus.Publish(evt);
        }
    }
}

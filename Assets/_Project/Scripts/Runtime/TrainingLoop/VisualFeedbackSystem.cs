using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Scentra.PanelesVR.TrainingLoop
{
    public sealed class VisualFeedbackSystem : MonoBehaviour
    {
        [SerializeField] private Text feedbackText;
        [SerializeField] private Renderer[] feedbackRenderers;
        [SerializeField] private Color correctColor = new(0.1f, 0.75f, 0.28f, 1f);
        [SerializeField] private Color errorColor = new(0.9f, 0.16f, 0.1f, 1f);
        [SerializeField] private Color progressColor = new(0.12f, 0.45f, 0.95f, 1f);

        public string LastMessage { get; private set; }

        private void OnEnable()
        {
            TrainingSessionRuntime.Instance?.EventBus.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnDisable()
        {
            TrainingSessionRuntime.Instance?.EventBus.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnSimulationEvent(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.PanelInstalled && evt.Correct == true)
                Show("Instalacion correcta", correctColor);
            else if (evt.EventType == SimulationEventTypes.PanelMisaligned)
                Show("Panel mal alineado", errorColor);
            else if (evt.EventType == SimulationEventTypes.PanelPlaced && evt.Correct == false)
                Show("Panel fuera de zona", errorColor);
            else if (evt.EventType == SimulationEventTypes.ProcedureError)
                Show("Error procedural", errorColor);
            else if (evt.EventType == SimulationEventTypes.ProcedureStepCompleted)
                Show($"Progreso: {evt.StepId}", progressColor);
            else if (evt.EventType == SimulationEventTypes.ScoreUpdated && evt.Metadata.TryGetValue("final_score", out var score))
                Show($"Score: {score}", progressColor);
        }

        private void Show(string message, Color color)
        {
            LastMessage = message;
            if (feedbackText != null)
                feedbackText.text = message;

            foreach (var target in feedbackRenderers)
            {
                if (target != null && target.material != null)
                    target.material.color = color;
            }

            Debug.Log($"Training feedback: {message}");
        }
    }
}

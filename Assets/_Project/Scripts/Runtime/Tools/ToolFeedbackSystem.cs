using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;
using UnityEngine;

namespace Scentra.PanelesVR.Tools
{
    [RequireComponent(typeof(FeedbackManager))]
    public sealed class ToolFeedbackSystem : MonoBehaviour
    {
        private FeedbackManager _feedbackManager;

        private void Awake()
        {
            _feedbackManager = GetComponent<FeedbackManager>();
        }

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
            if (_feedbackManager == null)
                return;

            if (evt.EventType == SimulationEventTypes.ToolUsed ||
                evt.EventType == SimulationEventTypes.SupportInstalled ||
                evt.EventType == SimulationEventTypes.SupportFixed ||
                evt.EventType == SimulationEventTypes.PolarityVerified ||
                evt.EventType == SimulationEventTypes.ConnectionsVerified)
            {
                var message = evt.Metadata.TryGetValue("tool_message", out var text) && !string.IsNullOrWhiteSpace(text)
                    ? text
                    : "Herramienta usada correctamente.";

                _feedbackManager.Show(new FeedbackMessage(
                    FeedbackType.Success,
                    message,
                    "Refuerza uso correcto de herramienta.",
                    evt,
                    false,
                    null,
                    new Color(0.12f, 0.78f, 0.34f),
                    2.5f));
            }
            else if (evt.EventType == SimulationEventTypes.WrongToolUsed)
            {
                _feedbackManager.Show(new FeedbackMessage(
                    FeedbackType.Corrective,
                    "Herramienta incorrecta o fuera de secuencia.",
                    "Indica al estudiante seleccionar la herramienta correcta para el paso actual.",
                    evt,
                    false,
                    null,
                    new Color(1f, 0.48f, 0.08f),
                    4f));
            }
        }
    }
}

using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;
using UnityEngine;

namespace Scentra.PanelesVR.Procedure
{
    [RequireComponent(typeof(FeedbackManager))]
    public sealed class ProceduralFeedbackManager : MonoBehaviour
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

            if (evt.EventType == SimulationEventTypes.ProcedureStepStarted)
            {
                var name = evt.Metadata.TryGetValue("step_name", out var stepName) ? stepName : evt.StepId;
                _feedbackManager.Show(new FeedbackMessage(
                    FeedbackType.Procedural,
                    $"Paso actual: {name}.",
                    "Muestra el siguiente objetivo sin interrumpir.",
                    evt,
                    false,
                    null,
                    new Color(0.25f, 0.58f, 1f),
                    3f));
            }
            else if (evt.EventType == SimulationEventTypes.ProcedureError)
            {
                var message = evt.Metadata.TryGetValue("message", out var text) && !string.IsNullOrWhiteSpace(text)
                    ? text
                    : "Orden procedural incorrecto.";

                _feedbackManager.Show(new FeedbackMessage(
                    FeedbackType.Corrective,
                    message,
                    "Corrige el orden procedural antes de avanzar.",
                    evt,
                    false,
                    null,
                    new Color(1f, 0.48f, 0.08f),
                    4f));
            }
        }
    }
}

using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;
using UnityEngine;

namespace Scentra.PanelesVR.Safety
{
    [RequireComponent(typeof(FeedbackManager))]
    public sealed class IndustrialSafetyFeedback : MonoBehaviour
    {
        [SerializeField] private bool showSafetyScoreMessages = true;

        private FeedbackManager _feedbackManager;

        private void Awake()
        {
            _feedbackManager = GetComponent<FeedbackManager>();
        }

        private void OnEnable()
        {
            TrainingSessionRuntime.Instance?.EventBus.Subscribe(SimulationEventTypes.SafetyViolation, OnSafetyViolation);
        }

        private void OnDisable()
        {
            TrainingSessionRuntime.Instance?.EventBus.Unsubscribe(SimulationEventTypes.SafetyViolation, OnSafetyViolation);
        }

        private void OnSafetyViolation(ISimulationEvent evt)
        {
            if (_feedbackManager == null)
                return;

            var message = evt.Metadata.TryGetValue("safety_message", out var text)
                ? text
                : "Riesgo de seguridad detectado.";
            var recommendation = evt.Metadata.TryGetValue("recommendation", out var hint)
                ? hint
                : "Corrige la accion antes de continuar.";

            if (showSafetyScoreMessages && evt.Metadata.TryGetValue("safety_score", out var score))
                recommendation = $"{recommendation} Safety score: {score}/100.";

            _feedbackManager.Show(new FeedbackMessage(
                FeedbackType.Safety,
                message,
                recommendation,
                evt,
                true,
                null,
                new Color(1f, 0.08f, 0.04f),
                5f));
        }
    }
}

using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Feedback
{
    public sealed class SafetyFeedbackSystem : MonoBehaviour
    {
        [SerializeField] private bool pauseOnCriticalSafetyFeedback;
        [SerializeField] private float safetyPulseSeconds = 1.2f;

        public void ShowSafetyFeedback(FeedbackMessage feedback)
        {
            Debug.LogWarning($"Safety feedback: {feedback.LearnerMessage}");

            if (pauseOnCriticalSafetyFeedback)
                Time.timeScale = 0f;
        }

        public void ResumeTraining()
        {
            Time.timeScale = 1f;
        }

        public void EmitSafetyViolation(string objectId, string errorCode)
        {
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.SafetyViolation,
                objectId,
                false,
                errorCode,
                metadata: new System.Collections.Generic.Dictionary<string, string>
                {
                    { "safety_pulse_seconds", safetyPulseSeconds.ToString("0.0") }
                }));
        }
    }
}

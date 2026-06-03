using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Feedback
{
    public readonly struct FeedbackMessage
    {
        public readonly FeedbackType Type;
        public readonly string LearnerMessage;
        public readonly string InstructorMessage;
        public readonly string SourceEventType;
        public readonly string ErrorCode;
        public readonly bool SafetyCritical;
        public readonly AudioClip AudioClip;
        public readonly Color IndicatorColor;
        public readonly float DurationSeconds;

        public FeedbackMessage(
            FeedbackType type,
            string learnerMessage,
            string instructorMessage,
            ISimulationEvent sourceEvent,
            bool safetyCritical,
            AudioClip audioClip,
            Color indicatorColor,
            float durationSeconds)
        {
            Type = type;
            LearnerMessage = learnerMessage;
            InstructorMessage = instructorMessage;
            SourceEventType = sourceEvent?.EventType ?? string.Empty;
            ErrorCode = sourceEvent?.ErrorCode ?? string.Empty;
            SafetyCritical = safetyCritical;
            AudioClip = audioClip;
            IndicatorColor = indicatorColor;
            DurationSeconds = Mathf.Max(0.5f, durationSeconds);
        }
    }
}

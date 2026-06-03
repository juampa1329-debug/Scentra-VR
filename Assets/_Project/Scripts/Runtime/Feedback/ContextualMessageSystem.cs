using UnityEngine;

namespace Scentra.PanelesVR.Feedback
{
    public sealed class ContextualMessageSystem : MonoBehaviour
    {
        [SerializeField] private bool logInstructorMessages = true;

        public FeedbackMessage LastMessage { get; private set; }

        public void Show(FeedbackMessage feedback)
        {
            LastMessage = feedback;
            Debug.Log($"Educational feedback [{feedback.Type}]: {feedback.LearnerMessage}");

            if (logInstructorMessages && !string.IsNullOrWhiteSpace(feedback.InstructorMessage))
                Debug.Log($"Instructor note: {feedback.InstructorMessage}");
        }
    }
}

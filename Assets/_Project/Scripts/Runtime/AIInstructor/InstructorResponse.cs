using Scentra.PanelesVR.Feedback;

namespace Scentra.PanelesVR.AIInstructor
{
    public readonly struct InstructorResponse
    {
        public InstructorResponse(bool hasMessage, FeedbackType type, string learnerMessage, string instructorNote, bool safetyCritical)
        {
            HasMessage = hasMessage;
            Type = type;
            LearnerMessage = learnerMessage;
            InstructorNote = instructorNote;
            SafetyCritical = safetyCritical;
        }

        public bool HasMessage { get; }
        public FeedbackType Type { get; }
        public string LearnerMessage { get; }
        public string InstructorNote { get; }
        public bool SafetyCritical { get; }

        public static InstructorResponse None => new(false, FeedbackType.Procedural, null, null, false);
    }
}

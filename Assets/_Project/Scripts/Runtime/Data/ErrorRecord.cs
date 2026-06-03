using System;

namespace Scentra.PanelesVR.Data
{
    [Serializable]
    public sealed class ErrorRecord
    {
        public string ErrorCode;
        public string EventType;
        public string StepId;
        public float Time;
        public string ObjectId;
        public ErrorSeverity Severity;
    }

    public enum ErrorSeverity
    {
        Info,
        Minor,
        Major,
        Critical
    }
}

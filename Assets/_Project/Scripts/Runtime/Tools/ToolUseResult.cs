namespace Scentra.PanelesVR.Tools
{
    public readonly struct ToolUseResult
    {
        public ToolUseResult(bool correct, string eventType, string errorCode, string message)
        {
            Correct = correct;
            EventType = eventType;
            ErrorCode = errorCode;
            Message = message;
        }

        public bool Correct { get; }
        public string EventType { get; }
        public string ErrorCode { get; }
        public string Message { get; }
    }
}

namespace Scentra.PanelesVR.Electrical
{
    public readonly struct ElectricalConnectionResult
    {
        public readonly bool Correct;
        public readonly string EventType;
        public readonly string ErrorCode;
        public readonly bool SafetyCritical;

        public ElectricalConnectionResult(bool correct, string eventType, string errorCode, bool safetyCritical)
        {
            Correct = correct;
            EventType = eventType;
            ErrorCode = errorCode;
            SafetyCritical = safetyCritical;
        }
    }
}

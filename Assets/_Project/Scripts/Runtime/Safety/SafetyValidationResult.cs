namespace Scentra.PanelesVR.Safety
{
    public readonly struct SafetyValidationResult
    {
        public SafetyValidationResult(bool safe, string errorCode, string message, string recommendation, bool critical)
        {
            Safe = safe;
            ErrorCode = errorCode;
            Message = message;
            Recommendation = recommendation;
            Critical = critical;
        }

        public bool Safe { get; }
        public string ErrorCode { get; }
        public string Message { get; }
        public string Recommendation { get; }
        public bool Critical { get; }

        public static SafetyValidationResult Ok => new(true, null, null, null, false);
    }
}

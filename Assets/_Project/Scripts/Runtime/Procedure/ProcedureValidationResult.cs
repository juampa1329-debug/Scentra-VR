namespace Scentra.PanelesVR.Procedure
{
    public readonly struct ProcedureValidationResult
    {
        public ProcedureValidationResult(bool valid, ProcedureStepRuntime step, string errorCode, string message)
        {
            Valid = valid;
            Step = step;
            ErrorCode = errorCode;
            Message = message;
        }

        public bool Valid { get; }
        public ProcedureStepRuntime Step { get; }
        public string ErrorCode { get; }
        public string Message { get; }
    }
}

using System;
using System.Collections.Generic;

namespace Scentra.PanelesVR.Data
{
    [Serializable]
    public sealed class AssessmentResult
    {
        public float FinalScore;
        public float SafetyScore;
        public float ProcedureScore;
        public float PrecisionScore;
        public float TimeScore;
        public string Grade;
        public bool Passed;
        public int ProceduralErrors;
        public int SafetyViolations;
        public int PrecisionErrors;
        public int CriticalErrors;
        public int ElectricalErrors;
        public int CompletedProcedureSteps;
        public int TotalEvents;
        public int HintsUsed;
        public float CompletionTimeSeconds;
        public List<ErrorRecord> Errors = new();
    }
}

using System;

namespace Scentra.PanelesVR.LMS
{
    [Serializable]
    public sealed class TrainingEvaluationRecord
    {
        public string SessionId;
        public string StudentId;
        public string ScenarioId;
        public string CompletedAtUtc;
        public float FinalScore;
        public float SafetyScore;
        public float ProcedureScore;
        public float PrecisionScore;
        public float TimeScore;
        public string Grade;
        public bool Passed;
        public bool CertificateIssued;
        public string CertificateId;
    }
}

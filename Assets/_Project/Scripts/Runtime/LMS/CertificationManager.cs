using System;
using Scentra.PanelesVR.Data;

namespace Scentra.PanelesVR.LMS
{
    public sealed class CertificationManager
    {
        private readonly float _minimumCertificationScore;

        public CertificationManager(float minimumCertificationScore = 80f)
        {
            _minimumCertificationScore = minimumCertificationScore;
        }

        public bool IsEligible(AssessmentResult result)
        {
            return result != null && result.Passed && result.FinalScore >= _minimumCertificationScore && result.SafetyScore >= 75f;
        }

        public CertificationRecord Issue(StudentProfile profile, AssessmentResult result, string scenarioId)
        {
            return new CertificationRecord
            {
                CertificateId = $"CERT-{profile.StudentId}-{DateTime.UtcNow:yyyyMMddHHmmss}",
                StudentId = profile.StudentId,
                StudentName = profile.DisplayName,
                ScenarioId = scenarioId,
                IssuedAtUtc = DateTime.UtcNow.ToString("O"),
                FinalScore = result.FinalScore,
                Grade = result.Grade,
                Valid = true
            };
        }
    }
}

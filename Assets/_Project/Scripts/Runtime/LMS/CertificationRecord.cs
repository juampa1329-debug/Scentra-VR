using System;

namespace Scentra.PanelesVR.LMS
{
    [Serializable]
    public sealed class CertificationRecord
    {
        public string CertificateId;
        public string StudentId;
        public string StudentName;
        public string ScenarioId;
        public string IssuedAtUtc;
        public float FinalScore;
        public string Grade;
        public bool Valid;
    }
}

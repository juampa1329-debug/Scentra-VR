using System;

namespace Scentra.PanelesVR.LMS
{
    [Serializable]
    public sealed class StudentProfile
    {
        public string StudentId = "local_student";
        public string DisplayName = "Estudiante local";
        public string CohortId = "default_cohort";
        public string OrganizationId = "scentra_training";
        public string Email = "student@example.com";
    }
}

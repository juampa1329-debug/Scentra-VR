using System.Collections.Generic;
using Scentra.PanelesVR.Assessment;
using UnityEngine;

namespace Scentra.PanelesVR.Procedure
{
    [CreateAssetMenu(menuName = "Scentra/Procedure/Training Module")]
    public sealed class TrainingModuleDefinition : ScriptableObject
    {
        public string ModuleId;
        public string DisplayName;
        public List<ProcedureStepDefinition> Steps = new();
        public AssessmentProfile AssessmentProfile;
    }
}

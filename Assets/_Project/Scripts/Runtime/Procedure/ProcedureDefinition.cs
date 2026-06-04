using System.Collections.Generic;
using System.Linq;
using Scentra.PanelesVR.Assessment;
using UnityEngine;

namespace Scentra.PanelesVR.Procedure
{
    [CreateAssetMenu(menuName = "Scentra/Procedure/Procedure Definition")]
    public sealed class ProcedureDefinition : ScriptableObject
    {
        public string ProcedureId = "procedure";
        public string DisplayName = "Procedure";
        public AssessmentProfile AssessmentProfile;
        public List<ProcedureStepDefinition> Steps = new();

        public List<ProcedureStepRuntime> CreateRuntimeSteps()
        {
            return Steps
                .Where(step => step != null)
                .OrderBy(step => step.OrderIndex)
                .Select(step => step.ToRuntimeStep())
                .ToList();
        }
    }
}

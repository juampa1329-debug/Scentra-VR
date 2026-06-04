using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Scentra.PanelesVR.Procedure
{
    [CreateAssetMenu(menuName = "Scentra/Procedure/Procedure Step")]
    public sealed class ProcedureStepDefinition : ScriptableObject
    {
        public string StepId;
        public string DisplayName;
        public string ExpectedEventType;
        public int OrderIndex;
        public bool SafetyCritical;
        public List<string> RequiredEventTypes = new();
        public List<string> ForbiddenEventTypes = new();
        public List<string> RequiredPreviousStepIds = new();

        public ProcedureStepRuntime ToRuntimeStep()
        {
            return new ProcedureStepRuntime
            {
                StepId = StepId,
                DisplayName = DisplayName,
                ExpectedEventType = ResolveExpectedEventType(),
                OrderIndex = OrderIndex,
                SafetyCritical = SafetyCritical,
                RequiredPreviousStepIds = new List<string>(RequiredPreviousStepIds)
            };
        }

        private string ResolveExpectedEventType()
        {
            return !string.IsNullOrWhiteSpace(ExpectedEventType)
                ? ExpectedEventType
                : RequiredEventTypes.FirstOrDefault();
        }
    }
}

using System;
using System.Collections.Generic;

namespace Scentra.PanelesVR.Procedure
{
    [Serializable]
    public sealed class ProcedureStepRuntime
    {
        public string StepId;
        public string DisplayName;
        public string ExpectedEventType;
        public int OrderIndex;
        public bool SafetyCritical;
        public bool Completed;
        public float StartedAt;
        public float CompletedAt;
        public List<string> RequiredPreviousStepIds = new();
    }
}

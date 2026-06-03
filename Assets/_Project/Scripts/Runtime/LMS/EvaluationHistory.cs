using System;
using System.Collections.Generic;

namespace Scentra.PanelesVR.LMS
{
    [Serializable]
    public sealed class EvaluationHistory
    {
        public List<TrainingEvaluationRecord> Records = new();
    }
}

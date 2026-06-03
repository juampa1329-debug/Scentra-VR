using System.Collections.Generic;
using System.Linq;

namespace Scentra.PanelesVR.Procedure
{
    public sealed class StepProgressTracker
    {
        private readonly List<ProcedureStepRuntime> _steps;

        public StepProgressTracker(List<ProcedureStepRuntime> steps)
        {
            _steps = steps;
        }

        public IReadOnlyList<ProcedureStepRuntime> Steps => _steps;
        public ProcedureStepRuntime CurrentStep => _steps.FirstOrDefault(step => !step.Completed);
        public int CompletedCount => _steps.Count(step => step.Completed);
        public int TotalCount => _steps.Count;
        public float Progress01 => TotalCount == 0 ? 0f : CompletedCount / (float)TotalCount;
        public bool Complete => TotalCount > 0 && CompletedCount == TotalCount;

        public ProcedureStepRuntime FindById(string stepId)
        {
            return _steps.FirstOrDefault(step => step.StepId == stepId);
        }

        public ProcedureStepRuntime FindByEvent(string eventType)
        {
            return _steps.FirstOrDefault(step => step.ExpectedEventType == eventType);
        }

        public bool IsCompleted(string stepId)
        {
            var step = FindById(stepId);
            return step != null && step.Completed;
        }

        public bool HasSkippedStepsBefore(ProcedureStepRuntime target)
        {
            return target != null && _steps.Any(step => step.OrderIndex < target.OrderIndex && !step.Completed);
        }
    }
}

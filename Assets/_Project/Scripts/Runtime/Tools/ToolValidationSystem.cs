using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Procedure;
using UnityEngine;

namespace Scentra.PanelesVR.Tools
{
    public sealed class ToolValidationSystem : MonoBehaviour
    {
        private MultiStepProcedureManager _procedureManager;

        private void Awake()
        {
            _procedureManager = RuntimeServices.Resolve<MultiStepProcedureManager>();
        }

        public ToolUseResult Validate(ToolInteractionSystem tool, ToolTargetZone target)
        {
            if (tool == null || target == null)
                return new ToolUseResult(false, SimulationEventTypes.WrongToolUsed, "invalid_tool_target", "Objetivo de herramienta invalido.");

            if (target.RequiredTool != XRToolType.Unknown && tool.ToolType != target.RequiredTool)
                return new ToolUseResult(false, SimulationEventTypes.WrongToolUsed, "wrong_tool_usage", "Herramienta incorrecta para este punto de trabajo.");

            if (_procedureManager != null && !string.IsNullOrWhiteSpace(target.StepId) && !_procedureManager.CanPerformStep(target.StepId))
                return new ToolUseResult(false, SimulationEventTypes.WrongToolUsed, "tool_used_out_of_sequence", "Herramienta usada fuera de secuencia procedural.");

            return new ToolUseResult(true, string.IsNullOrWhiteSpace(target.EmitsEventType) ? SimulationEventTypes.ToolUsed : target.EmitsEventType, null, "Herramienta usada correctamente.");
        }
    }
}

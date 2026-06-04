using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Interactions;
using Scentra.PanelesVR.Procedure;
using UnityEngine;

namespace Scentra.PanelesVR.Electrical
{
    public sealed class ConnectionValidator : MonoBehaviour
    {
        [SerializeField] private PolarityValidator polarityValidator;

        private void Awake()
        {
            if (polarityValidator == null)
                polarityValidator = RuntimeServices.Resolve<PolarityValidator>();
        }

        public ElectricalConnectionResult Validate(ElectricalCable cable, ElectricalSocket socket)
        {
            if (cable == null || socket == null)
                return new ElectricalConnectionResult(false, SimulationEventTypes.ElectricalConnectionIncomplete, "incomplete_connection", false);

            var procedure = RuntimeServices.Resolve<MultiStepProcedureManager>();
            if (procedure != null && cable.Polarity == CablePolarity.Positive && !procedure.CanPerformStep(ProcedureStepIds.ConnectPositive))
                return new ElectricalConnectionResult(false, SimulationEventTypes.ElectricalConnectionIncomplete, "wrong_procedure_step", false);

            if (procedure != null && cable.Polarity == CablePolarity.Negative && !procedure.CanPerformStep(ProcedureStepIds.ConnectNegative))
                return new ElectricalConnectionResult(false, SimulationEventTypes.ElectricalConnectionIncomplete, "wrong_procedure_step", false);

            if (socket.RequiresDeEnergizedConnection && cable.Energized)
                return new ElectricalConnectionResult(false, SimulationEventTypes.DangerousConnection, "dangerous_energized_connection", true);

            if (!string.IsNullOrWhiteSpace(socket.RequiredCableFamily) &&
                !string.IsNullOrWhiteSpace(cable.CableFamily) &&
                socket.RequiredCableFamily != cable.CableFamily)
                return new ElectricalConnectionResult(false, SimulationEventTypes.CableMismatch, "cable_mismatch", false);

            var polarity = (polarityValidator != null ? polarityValidator : gameObject.AddComponent<PolarityValidator>())
                .Validate(socket.ExpectedPolarity, cable.Polarity);

            if (!polarity.Correct)
                return polarity;

            if (!socket.Accepts(cable.Connector))
                return new ElectricalConnectionResult(false, SimulationEventTypes.WrongSocket, "wrong_socket", false);

            return new ElectricalConnectionResult(true, SimulationEventTypes.ElectricalConnectionCompleted, null, false);
        }
    }
}

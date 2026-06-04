using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Procedure
{
    public sealed class ProcedureManager : MonoBehaviour
    {
        [SerializeField] private TrainingModuleDefinition activeModule;

        public TrainingModuleDefinition ActiveModule => activeModule;

        private void OnEnable()
        {
            RuntimeServices.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnDisable()
        {
            RuntimeServices.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnSimulationEvent(ISimulationEvent simulationEvent)
        {
            // Architecture hook: procedural rules consume events here.
        }
    }
}

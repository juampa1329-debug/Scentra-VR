using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Assessment
{
    public sealed class AssessmentManager : MonoBehaviour
    {
        [SerializeField] private AssessmentProfile profile;
        [SerializeField] private EvaluationManager evaluationManager;

        public AssessmentProfile Profile => profile;
        public EvaluationManager EvaluationManager => evaluationManager;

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
            // Compatibility hook. EvaluationManager owns concrete scoring.
        }
    }
}

using System.Collections.Generic;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.TrainingLoop
{
    public sealed class ScoreUpdateTrigger : MonoBehaviour
    {
        [SerializeField] private EvaluationManager evaluationManager;

        private void Awake()
        {
            if (evaluationManager == null)
                evaluationManager = FindFirstObjectByType<EvaluationManager>();
        }

        private void OnEnable()
        {
            TrainingSessionRuntime.Instance?.EventBus.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnDisable()
        {
            TrainingSessionRuntime.Instance?.EventBus.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnSimulationEvent(ISimulationEvent evt)
        {
            if (evt.EventType != SimulationEventTypes.PanelInstalled &&
                evt.EventType != SimulationEventTypes.PanelMisaligned &&
                evt.EventType != SimulationEventTypes.PanelPlaced &&
                evt.EventType != SimulationEventTypes.ProcedureStepCompleted &&
                evt.EventType != SimulationEventTypes.ProcedureError &&
                evt.EventType != SimulationEventTypes.CableConnected &&
                evt.EventType != SimulationEventTypes.PolarityError &&
                evt.EventType != SimulationEventTypes.WrongSocket &&
                evt.EventType != SimulationEventTypes.CableMismatch &&
                evt.EventType != SimulationEventTypes.ElectricalConnectionIncomplete &&
                evt.EventType != SimulationEventTypes.PpeVerified &&
                evt.EventType != SimulationEventTypes.StructureVerified &&
                evt.EventType != SimulationEventTypes.SupportInstalled &&
                evt.EventType != SimulationEventTypes.SupportFixed &&
                evt.EventType != SimulationEventTypes.PolarityVerified &&
                evt.EventType != SimulationEventTypes.ConnectionsVerified &&
                evt.EventType != SimulationEventTypes.SystemActivated &&
                evt.EventType != SimulationEventTypes.WrongToolUsed &&
                evt.EventType != SimulationEventTypes.ObjectDropped &&
                evt.EventType != SimulationEventTypes.DangerousConnection &&
                evt.EventType != SimulationEventTypes.SafetyViolation)
                return;

            if (evaluationManager == null)
                return;

            var result = evaluationManager.CalculateCurrentScore();
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.ScoreUpdated,
                "assessment",
                true,
                metadata: new Dictionary<string, string>
                {
                    { "safety_score", result.SafetyScore.ToString("0.0") },
                    { "time_score", result.TimeScore.ToString("0.0") },
                    { "final_score", result.FinalScore.ToString("0.0") },
                    { "procedure_score", result.ProcedureScore.ToString("0.0") },
                    { "precision_score", result.PrecisionScore.ToString("0.0") },
                    { "grade", result.Grade }
                }));
        }
    }
}

using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Interactions;
using UnityEngine;

namespace Scentra.PanelesVR.Tools
{
    public sealed class XRToolManager : MonoBehaviour
    {
        private readonly ToolUsageEvaluator _evaluator = new();
        private bool _publishingScore;

        public float ToolScore => _evaluator.ToolScore;

        private void Awake()
        {
            if (GetComponent<ToolValidationSystem>() == null)
                gameObject.AddComponent<ToolValidationSystem>();
            if (GetComponent<ToolFeedbackSystem>() == null)
                gameObject.AddComponent<ToolFeedbackSystem>();
        }

        private void Start()
        {
            ConfigureSceneTools();
        }

        private void OnEnable()
        {
            TrainingSessionRuntime.Instance?.EventBus.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnDisable()
        {
            TrainingSessionRuntime.Instance?.EventBus.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void ConfigureSceneTools()
        {
            foreach (var trainingObject in FindObjectsByType<TrainingObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (trainingObject.Category != TrainingObjectCategory.Tool)
                    continue;

                if (trainingObject.GetComponent<QuestReadyGrabInteractable>() == null)
                    trainingObject.gameObject.AddComponent<QuestReadyGrabInteractable>();

                var tool = trainingObject.GetComponent<ToolInteractionSystem>();
                if (tool == null)
                    tool = trainingObject.gameObject.AddComponent<ToolInteractionSystem>();
            }
        }

        private void OnSimulationEvent(ISimulationEvent evt)
        {
            if (_publishingScore)
                return;

            if (evt.EventType == SimulationEventTypes.WrongToolUsed)
            {
                _evaluator.RegisterToolUse(false);
                PublishToolScore(evt);
            }
            else if (evt.EventType == SimulationEventTypes.ToolUsed ||
                     evt.EventType == SimulationEventTypes.SupportInstalled ||
                     evt.EventType == SimulationEventTypes.SupportFixed ||
                     evt.EventType == SimulationEventTypes.PolarityVerified ||
                     evt.EventType == SimulationEventTypes.ConnectionsVerified)
            {
                if (evt.Metadata.ContainsKey("tool_type"))
                {
                    _evaluator.RegisterToolUse(true);
                    PublishToolScore(evt);
                }
            }
            else if (evt.EventType == SimulationEventTypes.ObjectDropped && evt.Metadata.ContainsKey("tool_type"))
            {
                _evaluator.RegisterUnsafeHandling();
                PublishToolScore(evt);
            }
        }

        private void PublishToolScore(ISimulationEvent source)
        {
            _publishingScore = true;
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.ScoreUpdated,
                "tool_usage",
                true,
                stepId: source.StepId,
                metadata: new System.Collections.Generic.Dictionary<string, string>
                {
                    { "tool_score", _evaluator.ToolScore.ToString("0.0") },
                    { "correct_tool_uses", _evaluator.CorrectUses.ToString() },
                    { "incorrect_tool_uses", _evaluator.IncorrectUses.ToString() },
                    { "unsafe_tool_uses", _evaluator.UnsafeUses.ToString() }
                }));
            _publishingScore = false;
        }
    }
}

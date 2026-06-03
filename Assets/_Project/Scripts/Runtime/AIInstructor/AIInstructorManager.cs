using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;
using UnityEngine;

namespace Scentra.PanelesVR.AIInstructor
{
    [RequireComponent(typeof(FeedbackManager))]
    public sealed class AIInstructorManager : MonoBehaviour
    {
        [SerializeField] private float minimumSecondsBetweenInstructorMessages = 1.2f;
        [SerializeField] private bool publishInstructorEvents = true;

        private readonly ContextualHintSystem _hintSystem = new();
        private readonly ProceduralGuidanceEngine _guidanceEngine = new();
        private readonly SafetyInstructionSystem _safetySystem = new();
        private readonly DynamicFeedbackEngine _dynamicFeedbackEngine = new();

        private FeedbackManager _feedbackManager;
        private ISimulationEvent _lastContext;
        private float _lastMessageTime = -10f;

        private void Awake()
        {
            _feedbackManager = GetComponent<FeedbackManager>();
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
            if (evt.EventType == SimulationEventTypes.AIInstructorMessage ||
                evt.EventType == SimulationEventTypes.ScoreUpdated ||
                evt.EventType == SimulationEventTypes.EvaluationFinalized)
                return;

            if (evt.EventType != SimulationEventTypes.HintRequested)
                _lastContext = evt;

            var response = Resolve(evt);
            if (!response.HasMessage)
                return;

            Show(response, evt);
        }

        public void RequestContextualHint()
        {
            Show(_hintSystem.CreateHint(_lastContext), _lastContext);
        }

        private InstructorResponse Resolve(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.HintRequested)
                return _hintSystem.CreateHint(_lastContext);

            var safety = _safetySystem.Evaluate(evt);
            if (safety.HasMessage)
                return safety;

            var procedural = _guidanceEngine.Evaluate(evt);
            if (procedural.HasMessage)
                return procedural;

            return _dynamicFeedbackEngine.Evaluate(evt);
        }

        private void Show(InstructorResponse response, ISimulationEvent source)
        {
            if (!response.SafetyCritical && Time.unscaledTime - _lastMessageTime < minimumSecondsBetweenInstructorMessages)
                return;

            _lastMessageTime = Time.unscaledTime;
            var feedback = new FeedbackMessage(
                response.Type,
                response.LearnerMessage,
                response.InstructorNote,
                source,
                response.SafetyCritical,
                null,
                response.SafetyCritical ? new Color(1f, 0.08f, 0.04f) : new Color(0.25f, 0.58f, 1f),
                response.SafetyCritical ? 5f : 4f);

            _feedbackManager?.Show(feedback);

            if (publishInstructorEvents)
                PublishInstructorEvent(response, source);
        }

        private static void PublishInstructorEvent(InstructorResponse response, ISimulationEvent source)
        {
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.AIInstructorMessage,
                "ai_instructor",
                true,
                stepId: source?.StepId,
                metadata: new Dictionary<string, string>
                {
                    { "source_event", source?.EventType ?? string.Empty },
                    { "source_error", source?.ErrorCode ?? string.Empty },
                    { "message", response.LearnerMessage ?? string.Empty },
                    { "feedback_type", response.Type.ToString() },
                    { "safety_critical", response.SafetyCritical.ToString() }
                }));
        }
    }
}

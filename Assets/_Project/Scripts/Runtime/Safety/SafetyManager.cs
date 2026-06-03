using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Safety
{
    public sealed class SafetyManager : MonoBehaviour
    {
        [SerializeField] private bool enforcePpeBeforeIndustrialActions = true;
        [SerializeField] private bool enforceElectricalSafety = true;
        [SerializeField] private bool enforceHazardDetection = true;

        private PPEValidator _ppeValidator;
        private HazardDetectionSystem _hazardDetectionSystem;
        private ElectricalSafetyValidator _electricalSafetyValidator;
        private SafetyScoringEngine _safetyScoringEngine;
        private bool _publishingViolation;

        public float SafetyScore => _safetyScoringEngine?.CurrentScore ?? 100f;
        public int SafetyViolations => _safetyScoringEngine?.ViolationCount ?? 0;
        public int CriticalSafetyViolations => _safetyScoringEngine?.CriticalViolationCount ?? 0;

        private void Awake()
        {
            _ppeValidator = new PPEValidator();
            _hazardDetectionSystem = new HazardDetectionSystem();
            _electricalSafetyValidator = new ElectricalSafetyValidator();
            _safetyScoringEngine = new SafetyScoringEngine();

            if (GetComponent<IndustrialSafetyFeedback>() == null)
                gameObject.AddComponent<IndustrialSafetyFeedback>();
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
            if (_publishingViolation || evt.EventType == SimulationEventTypes.SafetyViolation)
                return;

            _ppeValidator.Track(evt);
            _electricalSafetyValidator.Track(evt);

            ValidateAndPublish(evt, enforcePpeBeforeIndustrialActions ? _ppeValidator.Validate(evt) : SafetyValidationResult.Ok, "ppe");
            ValidateAndPublish(evt, enforceElectricalSafety ? _electricalSafetyValidator.Validate(evt) : SafetyValidationResult.Ok, "electrical");
            ValidateAndPublish(evt, enforceHazardDetection ? _hazardDetectionSystem.Validate(evt) : SafetyValidationResult.Ok, "hazard");
        }

        private void ValidateAndPublish(ISimulationEvent source, SafetyValidationResult result, string category)
        {
            if (result.Safe)
                return;

            _safetyScoringEngine.Register(result);

            _publishingViolation = true;
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.SafetyViolation,
                source.ObjectId,
                false,
                result.ErrorCode,
                stepId: source.StepId,
                metadata: new Dictionary<string, string>
                {
                    { "safety_category", category },
                    { "source_event", source.EventType },
                    { "safety_message", result.Message },
                    { "recommendation", result.Recommendation },
                    { "critical", result.Critical.ToString() },
                    { "safety_score", SafetyScore.ToString("0.0") },
                    { "safety_violations", SafetyViolations.ToString() },
                    { "critical_safety_violations", CriticalSafetyViolations.ToString() }
                }));
            _publishingViolation = false;
        }
    }
}

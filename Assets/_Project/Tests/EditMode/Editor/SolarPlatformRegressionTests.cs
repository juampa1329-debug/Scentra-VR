using System.Collections.Generic;
using NUnit.Framework;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.Data;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Procedure;
using UnityEngine;

namespace Scentra.PanelesVR.Tests
{
    public sealed class SolarPlatformRegressionTests
    {
        [Test]
        public void ProcedureDefinitionCreatesOrderedRuntimeSteps()
        {
            var procedure = ScriptableObject.CreateInstance<ProcedureDefinition>();
            procedure.ProcedureId = "solar_installation_full";
            procedure.Steps = new List<ProcedureStepDefinition>
            {
                Step(ProcedureStepIds.InstallPanel, "Instalar panel", SimulationEventTypes.PanelInstalled, 5),
                Step(ProcedureStepIds.VerifyPpe, "Verificar EPP", SimulationEventTypes.PpeVerified, 1),
                Step(ProcedureStepIds.VerifyStructure, "Verificar estructura", SimulationEventTypes.StructureVerified, 2)
            };

            var runtimeSteps = procedure.CreateRuntimeSteps();

            Assert.That(runtimeSteps, Has.Count.EqualTo(3));
            Assert.That(runtimeSteps[0].StepId, Is.EqualTo(ProcedureStepIds.VerifyPpe));
            Assert.That(runtimeSteps[1].StepId, Is.EqualTo(ProcedureStepIds.VerifyStructure));
            Assert.That(runtimeSteps[2].StepId, Is.EqualTo(ProcedureStepIds.InstallPanel));
            Assert.That(runtimeSteps[2].ExpectedEventType, Is.EqualTo(SimulationEventTypes.PanelInstalled));
        }

        [Test]
        public void SequenceValidatorRejectsSkippedPanelInstallation()
        {
            var steps = new List<ProcedureStepRuntime>
            {
                RuntimeStep(ProcedureStepIds.VerifyPpe, SimulationEventTypes.PpeVerified, 1),
                RuntimeStep(ProcedureStepIds.VerifyStructure, SimulationEventTypes.StructureVerified, 2, ProcedureStepIds.VerifyPpe),
                RuntimeStep(ProcedureStepIds.InstallPanel, SimulationEventTypes.PanelInstalled, 5, ProcedureStepIds.VerifyStructure)
            };
            var tracker = new StepProgressTracker(steps);
            var validator = new ProcedureSequenceValidator(tracker);

            var result = validator.Validate(new SimulationEvent(
                SimulationEventTypes.PanelInstalled,
                12f,
                "student",
                "panel",
                true,
                stepId: ProcedureStepIds.InstallPanel));

            Assert.That(result.Valid, Is.False);
            Assert.That(result.ErrorCode, Is.EqualTo("missing_required_previous_step"));
        }

        [Test]
        public void ScoringEngineAppliesSafetyPenaltyAndKeepsCategoryWeights()
        {
            var profile = ScriptableObject.CreateInstance<AssessmentProfile>();
            profile.SafetyWeight = 0.4f;
            profile.ProcedureWeight = 0.3f;
            profile.PrecisionWeight = 0.2f;
            profile.TimeWeight = 0.1f;
            profile.ExpectedProcedureSteps = 10;
            profile.TargetCompletionSeconds = 900f;
            profile.MaximumCompletionSeconds = 1500f;
            profile.CriticalErrorPenalty = 20f;
            profile.MajorErrorPenalty = 8f;
            profile.MinorErrorPenalty = 2f;
            profile.PassingScore = 80f;

            var evidence = new AssessmentEvidence();
            for (var index = 0; index < 10; index++)
            {
                evidence.RecordEvent(new SimulationEvent(
                    SimulationEventTypes.ProcedureStepCompleted,
                    30f + index,
                    "student",
                    "procedure",
                    true,
                    stepId: $"step_{index + 1}"));
            }

            evidence.RecordEvent(new SimulationEvent(
                SimulationEventTypes.SafetyViolation,
                120f,
                "student",
                "electrical_zone",
                false,
                "dangerous_energized_connection"));
            evidence.RecordError(new ErrorRecord
            {
                ErrorCode = "dangerous_energized_connection",
                EventType = SimulationEventTypes.SafetyViolation,
                Severity = ErrorSeverity.Critical,
                Time = 120f,
                ObjectId = "electrical_zone",
                StepId = ProcedureStepIds.ConnectPositive
            });

            var result = new ScoringEngine().Calculate(evidence, profile);

            Assert.That(result.SafetyScore, Is.EqualTo(80f).Within(0.01f));
            Assert.That(result.ProcedureScore, Is.EqualTo(100f).Within(0.01f));
            Assert.That(result.FinalScore, Is.EqualTo(92f).Within(0.01f));
            Assert.That(result.Passed, Is.True);
        }

        private static ProcedureStepDefinition Step(string id, string displayName, string expectedEventType, int order)
        {
            var step = ScriptableObject.CreateInstance<ProcedureStepDefinition>();
            step.StepId = id;
            step.DisplayName = displayName;
            step.ExpectedEventType = expectedEventType;
            step.OrderIndex = order;
            return step;
        }

        private static ProcedureStepRuntime RuntimeStep(string id, string expectedEventType, int order, params string[] requiredPreviousSteps)
        {
            return new ProcedureStepRuntime
            {
                StepId = id,
                DisplayName = id,
                ExpectedEventType = expectedEventType,
                OrderIndex = order,
                RequiredPreviousStepIds = new List<string>(requiredPreviousSteps)
            };
        }
    }
}

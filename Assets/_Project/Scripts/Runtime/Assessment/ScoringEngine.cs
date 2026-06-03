using System.Linq;
using Scentra.PanelesVR.Data;
using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Assessment
{
    public sealed class ScoringEngine
    {
        private readonly SafetyEvaluator _safetyEvaluator = new();
        private readonly ProcedureEvaluator _procedureEvaluator = new();
        private readonly PrecisionEvaluator _precisionEvaluator = new();
        private readonly TimeEvaluator _timeEvaluator = new();

        public AssessmentResult Calculate(AssessmentEvidence evidence, AssessmentProfile profile)
        {
            var safety = _safetyEvaluator.Evaluate(evidence, profile);
            var procedure = _procedureEvaluator.Evaluate(evidence, profile);
            var precision = _precisionEvaluator.Evaluate(evidence, profile);
            var time = _timeEvaluator.Evaluate(evidence, profile);
            var hintPenalty = evidence.HintsUsed * profile.HintPenalty;

            var finalScore = ScoreMath.ClampScore(
                safety * profile.SafetyWeight +
                procedure * profile.ProcedureWeight +
                precision * profile.PrecisionWeight +
                time * profile.TimeWeight -
                hintPenalty);

            return new AssessmentResult
            {
                FinalScore = finalScore,
                SafetyScore = safety,
                ProcedureScore = procedure,
                PrecisionScore = precision,
                TimeScore = time,
                Grade = GradeFor(finalScore),
                Passed = finalScore >= profile.PassingScore,
                ProceduralErrors = evidence.Events.Count(evt => evt.EventType == SimulationEventTypes.ProcedureError),
                SafetyViolations = evidence.Events.Count(evt => evt.EventType == SimulationEventTypes.SafetyViolation),
                PrecisionErrors = evidence.Events.Count(evt => evt.EventType == SimulationEventTypes.PanelMisaligned),
                CriticalErrors = evidence.Errors.Count(error => error.Severity == ErrorSeverity.Critical),
                ElectricalErrors = evidence.Errors.Count(error =>
                    error.EventType == SimulationEventTypes.PolarityError ||
                    error.EventType == SimulationEventTypes.WrongSocket ||
                    error.EventType == SimulationEventTypes.CableMismatch ||
                    error.EventType == SimulationEventTypes.ElectricalConnectionIncomplete ||
                    error.EventType == SimulationEventTypes.DangerousConnection),
                CompletedProcedureSteps = evidence.Events.Count(evt => evt.EventType == SimulationEventTypes.ProcedureStepCompleted),
                TotalEvents = evidence.Events.Count,
                HintsUsed = evidence.HintsUsed,
                CompletionTimeSeconds = evidence.CompletionTimeSeconds,
                Errors = evidence.Errors.ToList()
            };
        }

        private static string GradeFor(float score)
        {
            if (score >= 90f)
                return "A";
            if (score >= 80f)
                return "B";
            if (score >= 70f)
                return "C";
            if (score >= 60f)
                return "D";
            return "F";
        }
    }
}

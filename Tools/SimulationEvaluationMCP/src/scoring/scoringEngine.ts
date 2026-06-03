import type { ProcedureDefinition, ScoringProfile, SessionState } from "../models/types.js";
import { validateProcedure } from "../procedure/procedureEngine.js";

export function calculateTimeScore(session: SessionState, profile: ScoringProfile): number {
  const completionTime = getCompletionTime(session);
  if (completionTime <= profile.time.targetSeconds) return 100;
  if (completionTime >= profile.time.maximumSeconds) return 0;

  const overTarget = completionTime - profile.time.targetSeconds;
  const range = profile.time.maximumSeconds - profile.time.targetSeconds;
  return clampScore(100 - (overTarget / range) * 100);
}

export function calculateSafetyScore(session: SessionState, profile: ScoringProfile): number {
  let score = 100;
  for (const error of session.errors.filter((item) => item.category === "safety")) {
    score -= error.severity === "critical" ? profile.penalties.criticalError : profile.penalties.safetyViolation;
  }
  return clampScore(score);
}

export function calculateProcedureScore(session: SessionState, procedure: ProcedureDefinition, profile: ScoringProfile): number {
  const validation = validateProcedure(session, procedure);
  const completionScore = validation.progress * 100;
  const procedurePenalty = session.errors
    .filter((error) => error.category === "procedure")
    .reduce((sum, error) => sum + severityPenalty(error.severity, profile), 0);

  return clampScore(completionScore - procedurePenalty);
}

export function calculatePrecisionScore(session: SessionState, profile: ScoringProfile): number {
  const precisionPenalty = session.errors
    .filter((error) => error.category === "precision")
    .reduce((sum, error) => sum + severityPenalty(error.severity, profile), 0);

  return clampScore(100 - precisionPenalty);
}

export function calculateFinalScore(session: SessionState, procedure: ProcedureDefinition, profile: ScoringProfile) {
  const safetyScore = calculateSafetyScore(session, profile);
  const procedureScore = calculateProcedureScore(session, procedure, profile);
  const precisionScore = calculatePrecisionScore(session, profile);
  const timeScore = calculateTimeScore(session, profile);
  const hintPenalty = session.hintsUsed * profile.penalties.hint;

  const weighted =
    safetyScore * profile.weights.safety +
    procedureScore * profile.weights.procedure +
    precisionScore * profile.weights.precision +
    timeScore * profile.weights.time -
    hintPenalty;

  const finalScore = clampScore(weighted);

  return {
    finalScore,
    safetyScore,
    procedureScore,
    precisionScore,
    timeScore,
    passed: finalScore >= profile.minimumPassingScore,
    proceduralErrors: session.errors.filter((error) => error.category === "procedure").length,
    safetyViolations: session.errors.filter((error) => error.category === "safety").length,
    criticalErrors: session.errors.filter((error) => error.severity === "critical").length,
    hintsUsed: session.hintsUsed,
    completionTimeSeconds: getCompletionTime(session)
  };
}

export function getCompletionTime(session: SessionState): number {
  if (session.events.length === 0) return 0;
  return Math.max(...session.events.map((event) => event.time));
}

function severityPenalty(severity: string, profile: ScoringProfile): number {
  if (severity === "critical") return profile.penalties.criticalError;
  if (severity === "major") return profile.penalties.majorError;
  if (severity === "minor") return profile.penalties.minorError;
  return 0;
}

function clampScore(value: number): number {
  return Math.max(0, Math.min(100, Number(value.toFixed(2))));
}

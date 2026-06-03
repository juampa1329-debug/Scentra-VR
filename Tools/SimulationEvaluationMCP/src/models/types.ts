export type ErrorSeverity = "info" | "minor" | "major" | "critical";

export interface SimulationEvent {
  eventId: string;
  event: string;
  sessionId: string;
  simulatorId?: string;
  scenarioId?: string;
  stepId?: string;
  actorId?: string;
  objectId?: string;
  correct?: boolean;
  error?: string;
  time: number;
  metadata: Record<string, unknown>;
  recordedAt: string;
}

export interface ErrorRecord {
  errorId: string;
  code: string;
  severity: ErrorSeverity;
  category: "procedure" | "safety" | "precision" | "time" | "system";
  eventId?: string;
  stepId?: string;
  time?: number;
  message?: string;
}

export interface ProcedureStep {
  stepId: string;
  order: number;
  requiredEvents: string[];
  forbiddenBeforeComplete?: string[];
  dependsOn?: string[];
  safetyCritical?: boolean;
}

export interface ProcedureDefinition {
  procedureId: string;
  name: string;
  steps: ProcedureStep[];
}

export interface ScoringProfile {
  profileId: string;
  weights: {
    safety: number;
    procedure: number;
    precision: number;
    time: number;
  };
  time: {
    targetSeconds: number;
    maximumSeconds: number;
  };
  penalties: {
    hint: number;
    minorError: number;
    majorError: number;
    criticalError: number;
    safetyViolation: number;
  };
  minimumPassingScore: number;
}

export interface AssessmentResult {
  finalScore: number;
  safetyScore: number;
  procedureScore: number;
  precisionScore: number;
  timeScore: number;
  passed: boolean;
  proceduralErrors: number;
  safetyViolations: number;
  criticalErrors: number;
  hintsUsed: number;
  completionTimeSeconds: number;
}

export interface SessionState {
  sessionId: string;
  simulatorId: string;
  scenarioId: string;
  learnerId?: string;
  procedureId?: string;
  startedAt: string;
  finalizedAt?: string;
  events: SimulationEvent[];
  errors: ErrorRecord[];
  completedStepIds: string[];
  hintsUsed: number;
  assessment?: AssessmentResult;
}

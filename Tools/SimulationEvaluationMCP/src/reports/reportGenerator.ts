import type { ProcedureDefinition, SessionState } from "../models/types.js";
import { validateProcedure } from "../procedure/procedureEngine.js";

export function buildReport(session: SessionState, procedure: ProcedureDefinition) {
  return {
    reportType: "simulation_evaluation_report",
    generatedAt: new Date().toISOString(),
    session: {
      sessionId: session.sessionId,
      simulatorId: session.simulatorId,
      scenarioId: session.scenarioId,
      learnerId: session.learnerId,
      startedAt: session.startedAt,
      finalizedAt: session.finalizedAt
    },
    assessment: session.assessment,
    procedure: validateProcedure(session, procedure),
    errors: session.errors,
    eventCount: session.events.length,
    events: session.events
  };
}

export function buildSessionLog(session: SessionState) {
  return {
    reportType: "simulation_session_log",
    generatedAt: new Date().toISOString(),
    sessionId: session.sessionId,
    events: session.events,
    errors: session.errors
  };
}

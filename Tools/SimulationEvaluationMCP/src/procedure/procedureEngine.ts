import type { ProcedureDefinition, SessionState } from "../models/types.js";

export function validateStep(session: SessionState, procedure: ProcedureDefinition, stepId: string) {
  const step = procedure.steps.find((item) => item.stepId === stepId);
  if (!step) throw new Error(`Procedure step not found: ${stepId}`);

  const eventNames = new Set(session.events.map((event) => event.event));
  const missingEvents = step.requiredEvents.filter((eventName) => !eventNames.has(eventName));
  const missingDependencies = (step.dependsOn ?? []).filter((dependency) => !session.completedStepIds.includes(dependency));
  const complete = missingEvents.length === 0 && missingDependencies.length === 0;

  if (complete && !session.completedStepIds.includes(stepId)) {
    session.completedStepIds.push(stepId);
  }

  return {
    stepId,
    complete,
    missingEvents,
    missingDependencies,
    safetyCritical: Boolean(step.safetyCritical)
  };
}

export function validateProcedure(session: SessionState, procedure: ProcedureDefinition) {
  const steps = [...procedure.steps].sort((a, b) => a.order - b.order);
  const stepResults = steps.map((step) => validateStep(session, procedure, step.stepId));
  const completeSteps = stepResults.filter((step) => step.complete).length;

  return {
    procedureId: procedure.procedureId,
    complete: completeSteps === steps.length,
    completedSteps: completeSteps,
    totalSteps: steps.length,
    progress: steps.length === 0 ? 0 : completeSteps / steps.length,
    steps: stepResults
  };
}

export function detectOutOfOrderEvent(session: SessionState, procedure: ProcedureDefinition, eventName: string) {
  const targetStep = procedure.steps
    .sort((a, b) => a.order - b.order)
    .find((step) => step.requiredEvents.includes(eventName));

  if (!targetStep) return null;

  const missingDependencies = (targetStep.dependsOn ?? []).filter((dependency) => !session.completedStepIds.includes(dependency));
  if (missingDependencies.length === 0) return null;

  return {
    errorCode: "incorrect_installation_order",
    severity: "major" as const,
    stepId: targetStep.stepId,
    missingDependencies
  };
}

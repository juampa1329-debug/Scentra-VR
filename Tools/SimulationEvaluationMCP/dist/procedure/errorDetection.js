import { randomUUID } from "node:crypto";
export function detectProceduralErrors(session, ruleset, eventId) {
    const events = selectEvents(session, eventId);
    const detected = [];
    for (const event of events) {
        for (const rule of ruleset.proceduralErrors ?? []) {
            if (rule.event !== event.event)
                continue;
            if (rule.requiresCompletedStep && session.completedStepIds.includes(rule.requiresCompletedStep))
                continue;
            detected.push(makeError(rule.errorCode, rule.severity, "procedure", event));
        }
    }
    return detected;
}
export function detectSafetyViolations(session, ruleset, eventId) {
    const events = selectEvents(session, eventId);
    const detected = [];
    for (const event of events) {
        for (const rule of ruleset.safetyViolations ?? []) {
            if (rule.event !== event.event)
                continue;
            if (rule.whenError && rule.whenError !== event.error)
                continue;
            if (rule.whenCorrect !== undefined && rule.whenCorrect !== event.correct)
                continue;
            detected.push(makeError(rule.errorCode, rule.severity, "safety", event));
        }
    }
    return detected;
}
export function addUniqueErrors(session, errors) {
    const added = [];
    for (const error of errors) {
        const exists = session.errors.some((item) => item.code === error.code && item.eventId === error.eventId && item.category === error.category);
        if (!exists) {
            session.errors.push(error);
            added.push(error);
        }
    }
    return added;
}
function selectEvents(session, eventId) {
    if (!eventId)
        return session.events;
    return session.events.filter((event) => event.eventId === eventId);
}
function makeError(code, severity, category, event) {
    return {
        errorId: randomUUID(),
        code,
        severity,
        category,
        eventId: event.eventId,
        stepId: event.stepId,
        time: event.time
    };
}

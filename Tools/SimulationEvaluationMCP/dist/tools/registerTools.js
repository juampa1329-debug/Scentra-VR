import { mkdir, writeFile } from "node:fs/promises";
import { randomUUID } from "node:crypto";
import { dirname } from "node:path";
import { buildAnalytics } from "../analytics/analyticsEngine.js";
import { generateFeedback as buildFeedback } from "../feedback/feedbackEngine.js";
import { addUniqueErrors, detectProceduralErrors, detectSafetyViolations } from "../procedure/errorDetection.js";
import { validateProcedure, validateStep } from "../procedure/procedureEngine.js";
import { buildReport, buildSessionLog } from "../reports/reportGenerator.js";
import { calculateFinalScore, calculateSafetyScore, calculateTimeScore } from "../scoring/scoringEngine.js";
import { loadJsonConfig, loadProcedure, loadScoringProfile } from "../storage/configLoader.js";
import { resolveSafePath } from "../storage/safePaths.js";
import { SessionStore } from "../storage/sessionStore.js";
import { toolSchemas } from "../schemas/toolSchemas.js";
import { Logger } from "../logging/logger.js";
const definitions = [
    { name: "register_event", description: "Register a VR simulation event in a session log.", schema: toolSchemas.register_event.shape },
    { name: "validate_step", description: "Validate one procedural step against session events.", schema: toolSchemas.validate_step.shape },
    { name: "validate_procedure", description: "Validate full procedure progress against session events.", schema: toolSchemas.validate_procedure.shape },
    { name: "register_error", description: "Register a procedural, safety, precision, time, or system error.", schema: toolSchemas.register_error.shape },
    { name: "calculate_score", description: "Calculate weighted final score using a scoring profile.", schema: toolSchemas.calculate_score.shape },
    { name: "calculate_time_score", description: "Calculate only the time score for a session.", schema: toolSchemas.calculate_time_score.shape },
    { name: "calculate_safety_score", description: "Calculate only the safety score for a session.", schema: toolSchemas.calculate_safety_score.shape },
    { name: "generate_report", description: "Generate a full JSON evaluation report.", schema: toolSchemas.generate_report.shape },
    { name: "export_analytics", description: "Export aggregated analytics for one session or all sessions.", schema: toolSchemas.export_analytics.shape },
    { name: "generate_session_log", description: "Export raw session events and errors.", schema: toolSchemas.generate_session_log.shape },
    { name: "detect_procedural_error", description: "Detect procedural errors using configured rules.", schema: toolSchemas.detect_procedural_error.shape },
    { name: "detect_safety_violation", description: "Detect safety violations using configured rules.", schema: toolSchemas.detect_safety_violation.shape },
    { name: "generate_feedback", description: "Generate educational feedback from configured feedback rules.", schema: toolSchemas.generate_feedback.shape },
    { name: "finalize_evaluation", description: "Calculate final score, finalize session, and write final report.", schema: toolSchemas.finalize_evaluation.shape }
];
export function registerSimulationEvaluationTools(server) {
    const store = new SessionStore();
    const logger = new Logger();
    for (const definition of definitions) {
        server.tool(definition.name, definition.description, definition.schema, async (args) => {
            const parsed = toolSchemas[definition.name].parse(args);
            const result = await executeEvaluationTool(definition.name, parsed, store);
            logger.write("info", "Executed Simulation Evaluation MCP tool", { tool: definition.name });
            return {
                content: [{ type: "text", text: JSON.stringify(result, null, 2) }]
            };
        });
    }
}
export async function executeEvaluationTool(name, args, store = new SessionStore()) {
    switch (name) {
        case "register_event": {
            const session = await store.getOrCreate({
                sessionId: args.sessionId,
                simulatorId: args.simulatorId,
                scenarioId: args.scenarioId,
                learnerId: args.learnerId
            });
            const event = {
                eventId: randomUUID(),
                event: args.event,
                sessionId: args.sessionId,
                simulatorId: args.simulatorId,
                scenarioId: args.scenarioId,
                stepId: args.stepId,
                actorId: args.actorId,
                objectId: args.objectId,
                correct: args.correct,
                error: args.error,
                time: args.time,
                metadata: args.metadata,
                recordedAt: new Date().toISOString()
            };
            session.events.push(event);
            if (args.event === "hint_requested")
                session.hintsUsed += 1;
            await store.write(session);
            return { registered: true, event };
        }
        case "validate_step": {
            const session = await store.read(args.sessionId);
            const procedure = await loadProcedure(args.procedurePath);
            const result = validateStep(session, procedure, args.stepId);
            await store.write(session);
            return result;
        }
        case "validate_procedure": {
            const session = await store.read(args.sessionId);
            const procedure = await loadProcedure(args.procedurePath);
            const result = validateProcedure(session, procedure);
            await store.write(session);
            return result;
        }
        case "register_error": {
            const session = await store.read(args.sessionId);
            const error = {
                errorId: randomUUID(),
                code: args.code,
                severity: args.severity,
                category: args.category,
                eventId: args.eventId,
                stepId: args.stepId,
                time: args.time,
                message: args.message
            };
            session.errors.push(error);
            await store.write(session);
            return { registered: true, error };
        }
        case "detect_procedural_error": {
            const session = await store.read(args.sessionId);
            const procedure = await loadProcedure(args.procedurePath);
            validateProcedure(session, procedure);
            const ruleset = await loadJsonConfig(args.rulesPath);
            const detected = addUniqueErrors(session, detectProceduralErrors(session, ruleset, args.eventId));
            await store.write(session);
            return { detectedCount: detected.length, errors: detected };
        }
        case "detect_safety_violation": {
            const session = await store.read(args.sessionId);
            const ruleset = await loadJsonConfig(args.rulesPath);
            const detected = addUniqueErrors(session, detectSafetyViolations(session, ruleset, args.eventId));
            await store.write(session);
            return { detectedCount: detected.length, errors: detected };
        }
        case "calculate_time_score": {
            const session = await store.read(args.sessionId);
            const profile = await loadScoringProfile(args.scoringProfilePath);
            return { timeScore: calculateTimeScore(session, profile) };
        }
        case "calculate_safety_score": {
            const session = await store.read(args.sessionId);
            const profile = await loadScoringProfile(args.scoringProfilePath);
            return { safetyScore: calculateSafetyScore(session, profile) };
        }
        case "calculate_score": {
            const session = await store.read(args.sessionId);
            const profile = await loadScoringProfile(args.scoringProfilePath);
            const procedure = await loadProcedure(args.procedurePath);
            const assessment = calculateFinalScore(session, procedure, profile);
            session.assessment = assessment;
            await store.write(session);
            return assessment;
        }
        case "generate_feedback": {
            const session = await store.read(args.sessionId);
            const ruleset = await loadJsonConfig(args.rulesPath);
            return buildFeedback(session, ruleset, args.errorCode);
        }
        case "generate_session_log": {
            const session = await store.read(args.sessionId);
            const log = buildSessionLog(session);
            await writeJson(args.outputPath, log);
            return { written: true, outputPath: args.outputPath, log };
        }
        case "generate_report": {
            const session = await store.read(args.sessionId);
            const procedure = await loadProcedure(args.procedurePath);
            const profile = await loadScoringProfile(args.scoringProfilePath);
            session.assessment = calculateFinalScore(session, procedure, profile);
            const report = buildReport(session, procedure);
            await store.write(session);
            await writeJson(args.outputPath, report);
            return { written: true, outputPath: args.outputPath, report };
        }
        case "export_analytics": {
            const sessions = args.sessionId ? [await store.read(args.sessionId)] : await store.list();
            const analytics = buildAnalytics(sessions);
            await writeJson(args.outputPath, analytics);
            return { written: true, outputPath: args.outputPath, analytics };
        }
        case "finalize_evaluation": {
            const session = await store.read(args.sessionId);
            const procedure = await loadProcedure(args.procedurePath);
            const profile = await loadScoringProfile(args.scoringProfilePath);
            session.assessment = calculateFinalScore(session, procedure, profile);
            session.finalizedAt = new Date().toISOString();
            const report = buildReport(session, procedure);
            await store.write(session);
            await writeJson(args.reportPath, report);
            return { finalized: true, reportPath: args.reportPath, assessment: session.assessment };
        }
    }
}
async function writeJson(relativePath, value) {
    const outputPath = resolveSafePath(relativePath);
    await mkdir(dirname(outputPath), { recursive: true });
    await writeFile(outputPath, `${JSON.stringify(value, null, 2)}\n`, "utf8");
}

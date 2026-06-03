import { z } from "zod";
export const safeRelativePathSchema = z
    .string()
    .min(1)
    .max(240)
    .regex(/^[A-Za-z0-9_./() -]+$/)
    .refine((path) => !path.includes(".."), "Parent traversal is not allowed.");
export const idSchema = z.string().min(1).max(100).regex(/^[A-Za-z0-9_.:-]+$/);
export const eventNameSchema = z.string().min(1).max(100).regex(/^[a-z0-9_:-]+$/);
export const severitySchema = z.enum(["info", "minor", "major", "critical"]);
const commonSessionSchema = {
    sessionId: idSchema,
    simulatorId: idSchema.default("unity_xr_simulator"),
    scenarioId: idSchema.default("default_scenario"),
    learnerId: idSchema.optional()
};
export const registerEventSchema = z.object({
    ...commonSessionSchema,
    event: eventNameSchema,
    stepId: idSchema.optional(),
    actorId: idSchema.default("student"),
    objectId: idSchema.optional(),
    correct: z.boolean().optional(),
    error: idSchema.optional(),
    time: z.number().nonnegative(),
    metadata: z.record(z.unknown()).default({})
});
export const registerErrorSchema = z.object({
    sessionId: idSchema,
    code: idSchema,
    severity: severitySchema,
    category: z.enum(["procedure", "safety", "precision", "time", "system"]),
    eventId: idSchema.optional(),
    stepId: idSchema.optional(),
    time: z.number().nonnegative().optional(),
    message: z.string().max(500).optional()
});
export const validateStepSchema = z.object({
    sessionId: idSchema,
    stepId: idSchema,
    procedurePath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/solar_installation_procedure.json")
});
export const validateProcedureSchema = z.object({
    sessionId: idSchema,
    procedurePath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/solar_installation_procedure.json")
});
export const detectProceduralErrorSchema = z.object({
    sessionId: idSchema,
    eventId: idSchema.optional(),
    procedurePath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/solar_installation_procedure.json"),
    rulesPath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/default_error_rules.json")
});
export const detectSafetyViolationSchema = z.object({
    sessionId: idSchema,
    eventId: idSchema.optional(),
    rulesPath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/default_error_rules.json")
});
export const calculateScoreSchema = z.object({
    sessionId: idSchema,
    scoringProfilePath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/default_scoring_profile.json"),
    procedurePath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/solar_installation_procedure.json")
});
export const calculateTimeScoreSchema = z.object({
    sessionId: idSchema,
    scoringProfilePath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/default_scoring_profile.json")
});
export const calculateSafetyScoreSchema = z.object({
    sessionId: idSchema,
    scoringProfilePath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/default_scoring_profile.json")
});
export const generateReportSchema = z.object({
    sessionId: idSchema,
    outputPath: safeRelativePathSchema.default(".simulation-evaluation-mcp/reports/session_report.json"),
    scoringProfilePath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/default_scoring_profile.json"),
    procedurePath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/solar_installation_procedure.json")
});
export const exportAnalyticsSchema = z.object({
    sessionId: idSchema.optional(),
    outputPath: safeRelativePathSchema.default(".simulation-evaluation-mcp/analytics/analytics_export.json")
});
export const generateSessionLogSchema = z.object({
    sessionId: idSchema,
    outputPath: safeRelativePathSchema.default(".simulation-evaluation-mcp/reports/session_log.json")
});
export const generateFeedbackSchema = z.object({
    sessionId: idSchema,
    errorCode: idSchema.optional(),
    rulesPath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/default_error_rules.json")
});
export const finalizeEvaluationSchema = z.object({
    sessionId: idSchema,
    scoringProfilePath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/default_scoring_profile.json"),
    procedurePath: safeRelativePathSchema.default("Tools/SimulationEvaluationMCP/configs/solar_installation_procedure.json"),
    reportPath: safeRelativePathSchema.default(".simulation-evaluation-mcp/reports/final_evaluation.json")
});
export const toolSchemas = {
    register_event: registerEventSchema,
    validate_step: validateStepSchema,
    validate_procedure: validateProcedureSchema,
    register_error: registerErrorSchema,
    calculate_score: calculateScoreSchema,
    calculate_time_score: calculateTimeScoreSchema,
    calculate_safety_score: calculateSafetyScoreSchema,
    generate_report: generateReportSchema,
    export_analytics: exportAnalyticsSchema,
    generate_session_log: generateSessionLogSchema,
    detect_procedural_error: detectProceduralErrorSchema,
    detect_safety_violation: detectSafetyViolationSchema,
    generate_feedback: generateFeedbackSchema,
    finalize_evaluation: finalizeEvaluationSchema
};

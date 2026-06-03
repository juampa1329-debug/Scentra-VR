import type { SessionState } from "../models/types.js";

export function buildAnalytics(sessions: SessionState[]) {
  const totalSessions = sessions.length;
  const finalized = sessions.filter((session) => session.assessment);
  const allErrors = sessions.flatMap((session) => session.errors);
  const errorCounts = countBy(allErrors.map((error) => error.code));

  return {
    totalSessions,
    finalizedSessions: finalized.length,
    averageScore: average(finalized.map((session) => session.assessment?.finalScore ?? 0)),
    averageCompletionTimeSeconds: average(finalized.map((session) => session.assessment?.completionTimeSeconds ?? 0)),
    totalErrors: allErrors.length,
    safetyViolations: allErrors.filter((error) => error.category === "safety").length,
    criticalErrors: allErrors.filter((error) => error.severity === "critical").length,
    mostCommonErrors: Object.entries(errorCounts)
      .sort((a, b) => b[1] - a[1])
      .slice(0, 10)
      .map(([code, count]) => ({ code, count }))
  };
}

function countBy(values: string[]): Record<string, number> {
  return values.reduce<Record<string, number>>((acc, value) => {
    acc[value] = (acc[value] ?? 0) + 1;
    return acc;
  }, {});
}

function average(values: number[]): number {
  if (values.length === 0) return 0;
  return Number((values.reduce((sum, value) => sum + value, 0) / values.length).toFixed(2));
}

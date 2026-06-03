export function generateFeedback(session, ruleset, errorCode) {
    const targetError = errorCode
        ? session.errors.find((error) => error.code === errorCode)
        : session.errors.at(-1);
    if (!targetError) {
        return {
            message: "No error feedback is currently required.",
            tone: "neutral",
            errorCode: null
        };
    }
    const rule = (ruleset.feedback ?? []).find((item) => item.errorCode === targetError.code);
    return {
        message: rule?.message ?? `Review the training action associated with ${targetError.code}.`,
        tone: rule?.tone ?? targetError.category,
        errorCode: targetError.code,
        severity: targetError.severity
    };
}

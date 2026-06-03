export type LogLevel = "info" | "warn" | "error";

export class Logger {
  write(level: LogLevel, message: string, data?: unknown): void {
    process.stderr.write(
      `${JSON.stringify({
        level,
        message,
        data,
        time: new Date().toISOString()
      })}\n`
    );
  }
}

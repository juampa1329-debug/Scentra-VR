export type LogLevel = "info" | "warn" | "error";

export class Logger {
  write(level: LogLevel, message: string, data?: unknown): void {
    const line = JSON.stringify({
      level,
      message,
      data,
      time: new Date().toISOString()
    });

    process.stderr.write(`${line}\n`);
  }
}

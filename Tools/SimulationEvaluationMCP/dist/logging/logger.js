export class Logger {
    write(level, message, data) {
        process.stderr.write(`${JSON.stringify({
            level,
            message,
            data,
            time: new Date().toISOString()
        })}\n`);
    }
}

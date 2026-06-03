export class Logger {
    write(level, message, data) {
        const line = JSON.stringify({
            level,
            message,
            data,
            time: new Date().toISOString()
        });
        process.stderr.write(`${line}\n`);
    }
}

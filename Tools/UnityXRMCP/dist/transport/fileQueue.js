import { mkdir, writeFile } from "node:fs/promises";
import { join, resolve } from "node:path";
import { randomUUID } from "node:crypto";
export class UnityFileQueue {
    commandDir;
    constructor(projectRoot = process.env.UNITY_PROJECT_ROOT ?? process.cwd()) {
        this.commandDir = resolve(projectRoot, ".unity-xr-mcp", "commands");
    }
    async enqueue(action, payload) {
        await mkdir(this.commandDir, { recursive: true });
        const command = {
            id: randomUUID(),
            action,
            createdAt: new Date().toISOString(),
            protocolVersion: "unity-xr-mcp.v1",
            payload
        };
        const commandPath = join(this.commandDir, `${command.id}.${action}.json`);
        await writeFile(commandPath, `${JSON.stringify(command, null, 2)}\n`, "utf8");
        return command;
    }
}

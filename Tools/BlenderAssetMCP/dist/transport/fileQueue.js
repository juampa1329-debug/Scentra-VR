import { mkdir, writeFile } from "node:fs/promises";
import { join, resolve } from "node:path";
import { randomUUID } from "node:crypto";
export class BlenderFileQueue {
    commandDir;
    constructor(projectRoot = process.env.BLENDER_ASSET_PROJECT_ROOT ?? process.cwd()) {
        this.commandDir = resolve(projectRoot, ".blender-asset-mcp", "commands");
    }
    async enqueue(action, payload) {
        await mkdir(this.commandDir, { recursive: true });
        const command = {
            id: randomUUID(),
            action,
            createdAt: new Date().toISOString(),
            protocolVersion: "blender-asset-mcp.v1",
            payload
        };
        await writeFile(join(this.commandDir, `${command.id}.${action}.json`), `${JSON.stringify(command, null, 2)}\n`, "utf8");
        return command;
    }
}

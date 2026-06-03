import { mkdir, writeFile } from "node:fs/promises";
import { join, resolve } from "node:path";
import { randomUUID } from "node:crypto";
import type { UnityCommand } from "../bridge/UnityCommand.js";
import type { ToolName } from "../schemas/toolSchemas.js";

export class UnityFileQueue {
  private readonly commandDir: string;

  constructor(projectRoot = process.env.UNITY_PROJECT_ROOT ?? process.cwd()) {
    this.commandDir = resolve(projectRoot, ".unity-xr-mcp", "commands");
  }

  async enqueue(action: ToolName, payload: Record<string, unknown>): Promise<UnityCommand> {
    await mkdir(this.commandDir, { recursive: true });

    const command: UnityCommand = {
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

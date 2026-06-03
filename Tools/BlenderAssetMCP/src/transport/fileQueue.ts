import { mkdir, writeFile } from "node:fs/promises";
import { join, resolve } from "node:path";
import { randomUUID } from "node:crypto";
import type { BlenderCommand } from "../bridge/BlenderCommand.js";
import type { BlenderActionName } from "../schemas/toolSchemas.js";

export class BlenderFileQueue {
  private readonly commandDir: string;

  constructor(projectRoot = process.env.BLENDER_ASSET_PROJECT_ROOT ?? process.cwd()) {
    this.commandDir = resolve(projectRoot, ".blender-asset-mcp", "commands");
  }

  async enqueue(action: BlenderActionName, payload: Record<string, unknown>): Promise<BlenderCommand> {
    await mkdir(this.commandDir, { recursive: true });

    const command: BlenderCommand = {
      id: randomUUID(),
      action,
      createdAt: new Date().toISOString(),
      protocolVersion: "blender-asset-mcp.v1",
      payload
    };

    await writeFile(
      join(this.commandDir, `${command.id}.${action}.json`),
      `${JSON.stringify(command, null, 2)}\n`,
      "utf8"
    );

    return command;
  }
}

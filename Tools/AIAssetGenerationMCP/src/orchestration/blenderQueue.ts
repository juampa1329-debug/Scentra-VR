import { randomUUID } from "node:crypto";
import { mkdir, writeFile } from "node:fs/promises";
import { join, resolve } from "node:path";
import { projectRoot } from "../storage/safePaths.js";

export type BlenderRecipeStep = {
  tool: string;
  arguments?: Record<string, unknown>;
};

export type QueuedBlenderCommand = {
  step: number;
  commandId: string;
  action: string;
  commandPath: string;
};

const allowedActions = new Set([
  "import_fbx",
  "import_glb",
  "optimize_mesh",
  "decimate_mesh",
  "generate_collider",
  "create_lods",
  "fix_pivots",
  "center_origin",
  "apply_transforms",
  "generate_snap_points",
  "validate_asset",
  "export_quest_asset",
  "export_unity_ready",
  "bake_textures",
  "reduce_materials"
]);

export async function queueBlenderRecipe(recipe: BlenderRecipeStep[]): Promise<QueuedBlenderCommand[]> {
  const commandDirectory = resolve(projectRoot(), ".blender-asset-mcp", "commands");
  await mkdir(commandDirectory, { recursive: true });

  const queued: QueuedBlenderCommand[] = [];
  for (const [index, step] of recipe.entries()) {
    if (!allowedActions.has(step.tool)) {
      throw new Error(`Blender action '${step.tool}' is not whitelisted.`);
    }

    const commandId = randomUUID();
    const command = {
      id: commandId,
      action: step.tool,
      createdAt: new Date().toISOString(),
      protocolVersion: "blender-asset-mcp.v1",
      payload: step.arguments ?? {}
    };
    const commandPath = join(commandDirectory, `${commandId}.${step.tool}.json`);
    await writeFile(commandPath, `${JSON.stringify(command, null, 2)}\n`, "utf8");
    queued.push({ step: index + 1, commandId, action: step.tool, commandPath });
  }

  return queued;
}

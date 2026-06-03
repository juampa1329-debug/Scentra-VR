import { readFile } from "node:fs/promises";
import { resolve } from "node:path";
import { z } from "zod";
import type { McpServer } from "@modelcontextprotocol/sdk/server/mcp.js";
import {
  projectRelativePathSchema,
  toolSchemas,
  utilityToolSchemas,
  type BlenderActionName
} from "../schemas/toolSchemas.js";
import { BlenderFileQueue } from "../transport/fileQueue.js";
import { Logger } from "../logging/logger.js";

type ToolDefinition = {
  name: BlenderActionName;
  description: string;
  schema: z.ZodRawShape;
};

const definitions: ToolDefinition[] = [
  { name: "import_fbx", description: "Queue a controlled FBX import in Blender.", schema: toolSchemas.import_fbx.shape },
  { name: "import_glb", description: "Queue a controlled GLB/GLTF import in Blender.", schema: toolSchemas.import_glb.shape },
  { name: "optimize_mesh", description: "Clean mesh data for mobile VR use.", schema: toolSchemas.optimize_mesh.shape },
  { name: "decimate_mesh", description: "Reduce polygon count with bounded decimation settings.", schema: toolSchemas.decimate_mesh.shape },
  { name: "generate_uvs", description: "Generate controlled UVs for generated hard-surface assets.", schema: toolSchemas.generate_uvs.shape },
  { name: "generate_collider", description: "Generate box, sphere, convex hull, or low-poly collider geometry.", schema: toolSchemas.generate_collider.shape },
  { name: "create_lods", description: "Generate named LOD mesh variants by decimation ratios.", schema: toolSchemas.create_lods.shape },
  { name: "fix_pivots", description: "Move object origins to deterministic pivot positions.", schema: toolSchemas.fix_pivots.shape },
  { name: "center_origin", description: "Center object origin or geometry around world origin.", schema: toolSchemas.center_origin.shape },
  { name: "apply_transforms", description: "Apply location, rotation, and/or scale transforms.", schema: toolSchemas.apply_transforms.shape },
  { name: "generate_snap_points", description: "Create named empty snap points for Unity XR sockets and snap zones.", schema: toolSchemas.generate_snap_points.shape },
  { name: "validate_asset", description: "Validate mesh metrics against Quest-ready constraints.", schema: toolSchemas.validate_asset.shape },
  { name: "export_quest_asset", description: "Export optimized asset in FBX or GLB format.", schema: toolSchemas.export_quest_asset.shape },
  { name: "export_unity_ready", description: "Export Unity-ready assets and optional manifest.", schema: toolSchemas.export_unity_ready.shape },
  { name: "bake_textures", description: "Queue controlled texture baking for selected bake types.", schema: toolSchemas.bake_textures.shape },
  { name: "reduce_materials", description: "Reduce material slots to minimize Quest draw calls.", schema: toolSchemas.reduce_materials.shape },
  { name: "model_solar_panel_from_reference", description: "Create a procedural industrial solar panel mesh in Blender from a reference image path and controlled modeling parameters.", schema: toolSchemas.model_solar_panel_from_reference.shape },
  { name: "model_solar_support_structure_from_reference", description: "Create a modular hard-surface solar panel support structure compatible with the generated panel.", schema: toolSchemas.model_solar_support_structure_from_reference.shape },
  { name: "model_industrial_cable_from_reference", description: "Create an industrial DC cable, connector, or terminal socket mesh with polarity metadata.", schema: toolSchemas.model_industrial_cable_from_reference.shape },
  { name: "model_solar_inverter_from_reference", description: "Create an industrial solar inverter mesh with display, lower connection panel, and electrical sockets.", schema: toolSchemas.model_solar_inverter_from_reference.shape },
  { name: "model_industrial_tool_from_reference", description: "Create a low-poly industrial hand tool mesh with grip anchors for Unity XR training simulators.", schema: toolSchemas.model_industrial_tool_from_reference.shape },
  { name: "model_modular_solar_roof_from_reference", description: "Create a configurable modular roof training surface with panel snap zones for Unity XR solar installation simulators.", schema: toolSchemas.model_modular_solar_roof_from_reference.shape }
];

export function registerBlenderAssetTools(server: McpServer): void {
  const queue = new BlenderFileQueue();
  const logger = new Logger();

  for (const definition of definitions) {
    server.tool(definition.name, definition.description, definition.schema, async (args) => {
      const parsed = toolSchemas[definition.name].parse(args);
      const command = await queue.enqueue(definition.name, parsed as Record<string, unknown>);

      logger.write("info", "Queued Blender Asset MCP command", {
        id: command.id,
        action: command.action
      });

      return {
        content: [
          {
            type: "text",
            text: JSON.stringify(
              {
                queued: true,
                commandId: command.id,
                action: command.action,
                next: "Run blender bridge processor with blender --background --python Tools/BlenderAssetMCP/blender/process_commands.py"
              },
              null,
              2
            )
          }
        ]
      };
    });
  }

  server.tool(
    "get_command_result",
    "Read a Blender Asset MCP command result by command id.",
    utilityToolSchemas.get_command_result.shape,
    async (args) => {
      const parsed = utilityToolSchemas.get_command_result.parse(args);
      const projectRoot = process.env.BLENDER_ASSET_PROJECT_ROOT ?? process.cwd();
      const resultPath = resolve(projectRoot, ".blender-asset-mcp", "results", `${parsed.commandId}.result.json`);

      try {
        const result = await readFile(resultPath, "utf8");
        return { content: [{ type: "text", text: result }] };
      } catch {
        return {
          content: [
            {
              type: "text",
              text: JSON.stringify(
                {
                  found: false,
                  commandId: parsed.commandId,
                  message: "No result file found yet."
                },
                null,
                2
              )
            }
          ]
        };
      }
    }
  );

  server.tool(
    "run_asset_pipeline_recipe",
    "Queue a project-relative JSON recipe containing whitelisted Blender Asset MCP tool calls.",
    utilityToolSchemas.run_asset_pipeline_recipe.shape,
    async (args) => {
      const parsed = utilityToolSchemas.run_asset_pipeline_recipe.parse(args);
      const projectRoot = process.env.BLENDER_ASSET_PROJECT_ROOT ?? process.cwd();
      const recipePath = resolveSafeProjectPath(projectRoot, parsed.recipePath);
      const recipeText = await readFile(recipePath, "utf8");
      const recipe = z
        .array(
          z.object({
            tool: z.string(),
            arguments: z.record(z.unknown()).default({})
          })
        )
        .min(1)
        .max(100)
        .parse(JSON.parse(recipeText));

      const queuedCommands = [];
      for (const [index, step] of recipe.entries()) {
        if (!(step.tool in toolSchemas)) {
          const message = `Recipe step ${index + 1} uses non-whitelisted tool '${step.tool}'.`;
          if (parsed.stopOnValidationError) throw new Error(message);
          queuedCommands.push({ step: index + 1, queued: false, error: message });
          continue;
        }

        const action = step.tool as BlenderActionName;
        const stepPayload = toolSchemas[action].parse(step.arguments) as Record<string, unknown>;
        const command = await queue.enqueue(action, stepPayload);
        queuedCommands.push({ step: index + 1, queued: true, commandId: command.id, action });
      }

      logger.write("info", "Queued Blender Asset MCP recipe", {
        recipePath: parsed.recipePath,
        commandCount: queuedCommands.filter((entry) => entry.queued).length
      });

      return {
        content: [
          {
            type: "text",
            text: JSON.stringify(
              {
                queued: true,
                recipePath: parsed.recipePath,
                commands: queuedCommands,
                next: "Run blender --background --python Tools/BlenderAssetMCP/blender/process_commands.py"
              },
              null,
              2
            )
          }
        ]
      };
    }
  );
}

function resolveSafeProjectPath(projectRoot: string, relativePath: string): string {
  projectRelativePathSchema.parse(relativePath);
  const root = resolve(projectRoot);
  const resolved = resolve(root, relativePath);

  if (resolved !== root && !resolved.startsWith(`${root}\\`) && !resolved.startsWith(`${root}/`)) {
    throw new Error(`Path escapes project root: ${relativePath}`);
  }

  return resolved;
}

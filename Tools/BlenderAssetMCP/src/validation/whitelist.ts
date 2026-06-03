import { toolSchemas, type BlenderActionName } from "../schemas/toolSchemas.js";

export const allowedTools = Object.keys(toolSchemas) as BlenderActionName[];

export function assertAllowedTool(toolName: string): asserts toolName is BlenderActionName {
  if (!allowedTools.includes(toolName as BlenderActionName)) {
    throw new Error(`Tool '${toolName}' is not whitelisted.`);
  }
}

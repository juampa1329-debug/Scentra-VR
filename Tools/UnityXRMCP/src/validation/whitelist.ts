import { toolSchemas, type ToolName } from "../schemas/toolSchemas.js";

export const allowedTools = Object.keys(toolSchemas) as ToolName[];

export function assertAllowedTool(toolName: string): asserts toolName is ToolName {
  if (!allowedTools.includes(toolName as ToolName)) {
    throw new Error(`Tool '${toolName}' is not whitelisted.`);
  }
}

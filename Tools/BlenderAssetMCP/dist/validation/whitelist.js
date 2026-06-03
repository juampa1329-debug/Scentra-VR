import { toolSchemas } from "../schemas/toolSchemas.js";
export const allowedTools = Object.keys(toolSchemas);
export function assertAllowedTool(toolName) {
    if (!allowedTools.includes(toolName)) {
        throw new Error(`Tool '${toolName}' is not whitelisted.`);
    }
}

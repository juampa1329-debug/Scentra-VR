import type { BlenderActionName } from "../schemas/toolSchemas.js";

export interface BlenderCommand {
  id: string;
  action: BlenderActionName;
  createdAt: string;
  protocolVersion: "blender-asset-mcp.v1";
  payload: Record<string, unknown>;
}

export interface BlenderCommandResult {
  id: string;
  ok: boolean;
  message: string;
  outputPath?: string;
  metrics?: Record<string, unknown>;
  errorCode?: string;
}

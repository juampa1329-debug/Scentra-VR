import type { ToolName } from "../schemas/toolSchemas.js";

export interface UnityCommand {
  id: string;
  action: ToolName;
  createdAt: string;
  protocolVersion: "unity-xr-mcp.v1";
  payload: Record<string, unknown>;
}

export interface UnityCommandResult {
  id: string;
  ok: boolean;
  message: string;
  assetPath?: string;
  errorCode?: string;
}

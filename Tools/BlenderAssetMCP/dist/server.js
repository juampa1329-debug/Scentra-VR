#!/usr/bin/env node
import { McpServer } from "@modelcontextprotocol/sdk/server/mcp.js";
import { StdioServerTransport } from "@modelcontextprotocol/sdk/server/stdio.js";
import { registerBlenderAssetTools } from "./tools/registerTools.js";
import { Logger } from "./logging/logger.js";
const logger = new Logger();
const server = new McpServer({
    name: "Blender Asset MCP",
    version: "0.1.0"
});
registerBlenderAssetTools(server);
try {
    await server.connect(new StdioServerTransport());
    logger.write("info", "Blender Asset MCP server started on stdio.");
}
catch (error) {
    logger.write("error", "Blender Asset MCP failed to start.", {
        error: error instanceof Error ? error.message : String(error)
    });
    process.exit(1);
}

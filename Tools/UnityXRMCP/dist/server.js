#!/usr/bin/env node
import { McpServer } from "@modelcontextprotocol/sdk/server/mcp.js";
import { StdioServerTransport } from "@modelcontextprotocol/sdk/server/stdio.js";
import { registerUnityXrTools } from "./tools/registerTools.js";
import { Logger } from "./logging/logger.js";
const logger = new Logger();
const server = new McpServer({
    name: "Unity XR MCP",
    version: "0.1.0"
});
registerUnityXrTools(server);
const transport = new StdioServerTransport();
try {
    await server.connect(transport);
    logger.write("info", "Unity XR MCP server started on stdio.");
}
catch (error) {
    logger.write("error", "Unity XR MCP server failed to start.", {
        error: error instanceof Error ? error.message : String(error)
    });
    process.exit(1);
}

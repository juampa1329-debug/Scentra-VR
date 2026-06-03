#!/usr/bin/env node
import { McpServer } from "@modelcontextprotocol/sdk/server/mcp.js";
import { StdioServerTransport } from "@modelcontextprotocol/sdk/server/stdio.js";
import { Logger } from "./logging/logger.js";
import { registerAiAssetGenerationTools } from "./tools/registerTools.js";
const logger = new Logger();
const server = new McpServer({
    name: "AI Asset Generation MCP",
    version: "0.1.0"
});
registerAiAssetGenerationTools(server);
try {
    await server.connect(new StdioServerTransport());
    logger.write("info", "AI Asset Generation MCP server started on stdio.");
}
catch (error) {
    logger.write("error", "AI Asset Generation MCP failed to start.", {
        error: error instanceof Error ? error.message : String(error)
    });
    process.exit(1);
}

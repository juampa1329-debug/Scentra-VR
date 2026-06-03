#!/usr/bin/env node
import { mkdir, readFile, readdir, unlink, writeFile } from "node:fs/promises";
import { dirname, join, resolve } from "node:path";
import { toolSchemas } from "./schemas/toolSchemas.js";
import { projectRoot } from "./storage/safePaths.js";
import { SessionStore } from "./storage/sessionStore.js";
import { executeEvaluationTool } from "./tools/registerTools.js";
import { Logger } from "./logging/logger.js";
const logger = new Logger();
const root = projectRoot();
const commandDir = resolve(root, ".simulation-evaluation-mcp", "commands");
const resultDir = resolve(root, ".simulation-evaluation-mcp", "results");
await mkdir(commandDir, { recursive: true });
await mkdir(resultDir, { recursive: true });
const files = (await readdir(commandDir)).filter((file) => file.endsWith(".json")).sort();
const store = new SessionStore();
for (const file of files) {
    const commandPath = join(commandDir, file);
    let command = null;
    try {
        command = JSON.parse(await readFile(commandPath, "utf8"));
        if (command.protocolVersion !== "simulation-evaluation-mcp.v1") {
            throw new Error("Invalid Simulation Evaluation MCP protocol version.");
        }
        if (!(command.action in toolSchemas)) {
            throw new Error(`Action '${command.action}' is not whitelisted.`);
        }
        const payload = toolSchemas[command.action].parse(command.payload);
        const result = await executeEvaluationTool(command.action, payload, store);
        await writeResult(command.id, true, `Executed ${command.action}.`, result);
        await unlink(commandPath);
        logger.write("info", "Processed evaluation command", { id: command.id, action: command.action });
    }
    catch (error) {
        await writeResult(command?.id ?? file, false, error instanceof Error ? error.message : String(error), null, "evaluation_command_error");
        logger.write("error", "Failed evaluation command", {
            file,
            error: error instanceof Error ? error.message : String(error)
        });
    }
}
async function writeResult(id, ok, message, result, errorCode = "") {
    const outputPath = join(resultDir, `${id}.result.json`);
    await mkdir(dirname(outputPath), { recursive: true });
    await writeFile(outputPath, `${JSON.stringify({
        id,
        ok,
        message,
        result: result ?? null,
        errorCode,
        processedAt: new Date().toISOString()
    }, null, 2)}\n`, "utf8");
}

import { resolve } from "node:path";
import { existsSync } from "node:fs";
import { safeRelativePathSchema } from "../schemas/toolSchemas.js";
export function projectRoot() {
    return process.env.SIM_EVAL_PROJECT_ROOT ?? findProjectRoot(process.cwd());
}
export function resolveSafePath(relativePath) {
    safeRelativePathSchema.parse(relativePath);
    const root = resolve(projectRoot());
    const resolved = resolve(root, relativePath);
    if (resolved !== root && !resolved.startsWith(`${root}\\`) && !resolved.startsWith(`${root}/`)) {
        throw new Error(`Path escapes project root: ${relativePath}`);
    }
    return resolved;
}
function findProjectRoot(start) {
    let current = resolve(start);
    while (true) {
        if (existsSync(resolve(current, "Assets")) && existsSync(resolve(current, "ProjectSettings"))) {
            return current;
        }
        const parent = resolve(current, "..");
        if (parent === current) {
            return resolve(start);
        }
        current = parent;
    }
}

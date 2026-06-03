import { readFile } from "node:fs/promises";
import { resolveSafePath } from "./safePaths.js";
export async function loadJsonConfig(relativePath) {
    return JSON.parse(await readFile(resolveSafePath(relativePath), "utf8"));
}
export async function loadProcedure(path) {
    return loadJsonConfig(path);
}
export async function loadScoringProfile(path) {
    return loadJsonConfig(path);
}

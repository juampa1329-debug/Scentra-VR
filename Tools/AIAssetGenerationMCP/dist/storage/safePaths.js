import { mkdir, readFile, writeFile } from "node:fs/promises";
import { dirname, extname, resolve } from "node:path";
import { projectRelativePathSchema } from "../schemas/toolSchemas.js";
export function projectRoot() {
    return process.env.AI_ASSET_PROJECT_ROOT ?? process.cwd();
}
export function resolveSafeProjectPath(relativePath) {
    projectRelativePathSchema.parse(relativePath);
    const root = resolve(projectRoot());
    const resolved = resolve(root, relativePath);
    if (resolved !== root && !resolved.startsWith(`${root}\\`) && !resolved.startsWith(`${root}/`)) {
        throw new Error(`Path escapes project root: ${relativePath}`);
    }
    return resolved;
}
export async function readProjectFile(relativePath) {
    return readFile(resolveSafeProjectPath(relativePath));
}
export async function writeProjectJson(relativePath, data) {
    const target = resolveSafeProjectPath(relativePath);
    await mkdir(dirname(target), { recursive: true });
    await writeFile(target, `${JSON.stringify(data, null, 2)}\n`, "utf8");
}
export async function writeProjectBinary(relativePath, data) {
    const target = resolveSafeProjectPath(relativePath);
    await mkdir(dirname(target), { recursive: true });
    await writeFile(target, Buffer.from(data));
}
export function extensionForFormat(format) {
    return `.${format}`;
}
export function inferFormatFromPath(path) {
    const extension = extname(path).toLowerCase();
    if (extension === ".fbx")
        return "fbx";
    if (extension === ".obj")
        return "obj";
    return "glb";
}

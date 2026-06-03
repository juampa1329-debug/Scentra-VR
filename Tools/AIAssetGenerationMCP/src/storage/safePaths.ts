import { mkdir, readFile, writeFile } from "node:fs/promises";
import { dirname, extname, resolve } from "node:path";
import { projectRelativePathSchema } from "../schemas/toolSchemas.js";

export function projectRoot(): string {
  return process.env.AI_ASSET_PROJECT_ROOT ?? process.cwd();
}

export function resolveSafeProjectPath(relativePath: string): string {
  projectRelativePathSchema.parse(relativePath);
  const root = resolve(projectRoot());
  const resolved = resolve(root, relativePath);

  if (resolved !== root && !resolved.startsWith(`${root}\\`) && !resolved.startsWith(`${root}/`)) {
    throw new Error(`Path escapes project root: ${relativePath}`);
  }

  return resolved;
}

export async function readProjectFile(relativePath: string): Promise<Buffer> {
  return readFile(resolveSafeProjectPath(relativePath));
}

export async function writeProjectJson(relativePath: string, data: unknown): Promise<void> {
  const target = resolveSafeProjectPath(relativePath);
  await mkdir(dirname(target), { recursive: true });
  await writeFile(target, `${JSON.stringify(data, null, 2)}\n`, "utf8");
}

export async function writeProjectBinary(relativePath: string, data: ArrayBuffer): Promise<void> {
  const target = resolveSafeProjectPath(relativePath);
  await mkdir(dirname(target), { recursive: true });
  await writeFile(target, Buffer.from(data));
}

export function extensionForFormat(format: "fbx" | "glb" | "obj"): string {
  return `.${format}`;
}

export function inferFormatFromPath(path: string): "fbx" | "glb" | "obj" {
  const extension = extname(path).toLowerCase();
  if (extension === ".fbx") return "fbx";
  if (extension === ".obj") return "obj";
  return "glb";
}

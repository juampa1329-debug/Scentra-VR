import { readFile } from "node:fs/promises";
import type { ProcedureDefinition, ScoringProfile } from "../models/types.js";
import { resolveSafePath } from "./safePaths.js";

export async function loadJsonConfig<T>(relativePath: string): Promise<T> {
  return JSON.parse(await readFile(resolveSafePath(relativePath), "utf8")) as T;
}

export async function loadProcedure(path: string): Promise<ProcedureDefinition> {
  return loadJsonConfig<ProcedureDefinition>(path);
}

export async function loadScoringProfile(path: string): Promise<ScoringProfile> {
  return loadJsonConfig<ScoringProfile>(path);
}

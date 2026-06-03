import { randomUUID } from "node:crypto";
import type { GenerationJob } from "../providers/types.js";
import { writeProjectJson } from "./safePaths.js";

export type AiAssetManifest = {
  id: string;
  protocolVersion: "ai-asset-generation-mcp.v1";
  createdAt: string;
  assetName: string;
  assetType: string;
  provider: string;
  providerJobId?: string;
  status: string;
  source: {
    mode: "image" | "text" | "download" | "orchestration";
    imagePath?: string;
    imageUrl?: string;
    prompt?: string;
  };
  assetPath?: string;
  downloadUrl?: string;
  questBudget?: unknown;
  validation?: unknown;
  blenderRecipePath?: string;
  raw?: unknown;
};

export async function writeManifest(manifest: Omit<AiAssetManifest, "id" | "protocolVersion" | "createdAt">, outputDirectory = ".ai-asset-generation-mcp/manifests"): Promise<AiAssetManifest & { manifestPath: string }> {
  const fullManifest: AiAssetManifest = {
    id: randomUUID(),
    protocolVersion: "ai-asset-generation-mcp.v1",
    createdAt: new Date().toISOString(),
    ...manifest
  };

  const safeName = manifest.assetName.replace(/[^A-Za-z0-9_. -]/g, "_");
  const manifestPath = `${outputDirectory}/${Date.now()}_${safeName}.manifest.json`;
  await writeProjectJson(manifestPath, fullManifest);
  return { ...fullManifest, manifestPath };
}

export function manifestFromJob(job: GenerationJob, source: AiAssetManifest["source"], questBudget?: unknown): Omit<AiAssetManifest, "id" | "protocolVersion" | "createdAt"> {
  return {
    assetName: job.assetName,
    assetType: job.assetType,
    provider: job.provider,
    providerJobId: job.providerJobId,
    status: job.status,
    source,
    downloadUrl: job.downloadUrl,
    questBudget,
    raw: job.raw
  };
}

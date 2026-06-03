import { randomUUID } from "node:crypto";
import { writeProjectJson } from "./safePaths.js";
export async function writeManifest(manifest, outputDirectory = ".ai-asset-generation-mcp/manifests") {
    const fullManifest = {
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
export function manifestFromJob(job, source, questBudget) {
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

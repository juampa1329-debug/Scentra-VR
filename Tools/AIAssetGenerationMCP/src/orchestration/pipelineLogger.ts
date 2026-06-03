import { writeProjectJson } from "../storage/safePaths.js";

export type PipelineLogEntry = {
  pipelineId: string;
  createdAt: string;
  assetName: string;
  assetType: string;
  reference: {
    imagePath?: string;
    imageUrl?: string;
    prompt?: string;
  };
  provider: string;
  providerJobId?: string;
  generatedAssetPath: string;
  blenderRecipePath: string;
  expectedUnityFbxPath: string;
  validation: unknown;
  queuedBlenderCommands?: unknown[];
  status: string;
  next: string[];
};

export async function writePipelineLog(path: string, entry: PipelineLogEntry): Promise<void> {
  await writeProjectJson(path, entry);
}

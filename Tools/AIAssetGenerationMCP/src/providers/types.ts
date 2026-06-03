import type { AiProviderName } from "../schemas/toolSchemas.js";

export type GenerationRequest = {
  provider: AiProviderName;
  assetName: string;
  assetType: string;
  prompt?: string;
  imagePath?: string;
  imageUrl?: string;
  outputFormat: "fbx" | "glb" | "obj";
  style: "industrial" | "hard_surface" | "training_prop";
  waitForCompletion: boolean;
};

export type GenerationJob = {
  provider: AiProviderName;
  providerJobId: string;
  status: "queued" | "processing" | "completed" | "failed" | "unknown";
  assetName: string;
  assetType: string;
  downloadUrl?: string;
  raw?: unknown;
};

export interface AiAssetProvider {
  readonly name: AiProviderName;
  generateFromImage(request: GenerationRequest): Promise<GenerationJob>;
  generateFromText(request: GenerationRequest): Promise<GenerationJob>;
  downloadAsset(jobId: string, downloadUrl?: string): Promise<ArrayBuffer>;
}

import type { AiProviderName } from "../schemas/toolSchemas.js";
import type { AiAssetProvider } from "./types.js";
import { RestAiAssetProvider } from "./restProvider.js";

export function createProvider(provider: AiProviderName): AiAssetProvider {
  return new RestAiAssetProvider(provider);
}

import type { AiProviderName } from "../schemas/toolSchemas.js";

export type ProviderConfig = {
  baseUrl: string;
  apiKey?: string;
};

const defaults: Record<AiProviderName, string> = {
  meshy: "https://api.meshy.ai",
  tripo: "https://api.tripo3d.ai",
  rodin: "https://api.hyperhuman.de"
};

const envKeys: Record<AiProviderName, string> = {
  meshy: "MESHY_API_KEY",
  tripo: "TRIPO_API_KEY",
  rodin: "RODIN_API_KEY"
};

export function getProviderConfig(provider: AiProviderName): ProviderConfig {
  const baseUrl = process.env[`${provider.toUpperCase()}_BASE_URL`] ?? defaults[provider];
  const apiKey = process.env[envKeys[provider]];

  return { baseUrl, apiKey };
}

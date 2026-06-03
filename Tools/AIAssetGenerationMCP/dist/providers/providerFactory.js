import { RestAiAssetProvider } from "./restProvider.js";
export function createProvider(provider) {
    return new RestAiAssetProvider(provider);
}

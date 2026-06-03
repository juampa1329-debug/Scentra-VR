const defaults = {
    meshy: "https://api.meshy.ai",
    tripo: "https://api.tripo3d.ai",
    rodin: "https://api.hyperhuman.de"
};
const envKeys = {
    meshy: "MESHY_API_KEY",
    tripo: "TRIPO_API_KEY",
    rodin: "RODIN_API_KEY"
};
export function getProviderConfig(provider) {
    const baseUrl = process.env[`${provider.toUpperCase()}_BASE_URL`] ?? defaults[provider];
    const apiKey = process.env[envKeys[provider]];
    return { baseUrl, apiKey };
}

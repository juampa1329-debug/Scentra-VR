import { getProviderConfig } from "./providerConfig.js";
export class RestAiAssetProvider {
    name;
    constructor(name) {
        this.name = name;
    }
    async generateFromImage(request) {
        return this.createGenerationJob("image", request);
    }
    async generateFromText(request) {
        return this.createGenerationJob("text", request);
    }
    async downloadAsset(jobId, downloadUrl) {
        const config = getProviderConfig(this.name);
        if (!config.apiKey) {
            throw new Error(`${this.name} API key is not configured.`);
        }
        const url = downloadUrl ?? `${config.baseUrl}/v1/assets/${encodeURIComponent(jobId)}/download`;
        const response = await fetch(url, {
            headers: this.headers(config.apiKey)
        });
        if (!response.ok) {
            throw new Error(`${this.name} download failed with HTTP ${response.status}.`);
        }
        return response.arrayBuffer();
    }
    async createGenerationJob(mode, request) {
        const config = getProviderConfig(this.name);
        if (!config.apiKey) {
            return {
                provider: this.name,
                providerJobId: `${this.name}-dry-run-${Date.now()}`,
                status: "queued",
                assetName: request.assetName,
                assetType: request.assetType,
                raw: {
                    dryRun: true,
                    reason: `${this.name} API key is not configured.`,
                    request
                }
            };
        }
        const endpoint = endpointFor(this.name, mode);
        const body = providerBody(this.name, mode, request);
        const response = await fetch(`${config.baseUrl}${endpoint}`, {
            method: "POST",
            headers: {
                ...this.headers(config.apiKey),
                "Content-Type": "application/json"
            },
            body: JSON.stringify(body)
        });
        if (!response.ok) {
            const text = await response.text();
            throw new Error(`${this.name} generation failed with HTTP ${response.status}: ${text.slice(0, 500)}`);
        }
        const raw = await response.json();
        return {
            provider: this.name,
            providerJobId: String(raw.id ?? raw.task_id ?? raw.job_id ?? raw.uuid ?? "unknown"),
            status: normalizeStatus(raw.status),
            assetName: request.assetName,
            assetType: request.assetType,
            downloadUrl: typeof raw.model_url === "string" ? raw.model_url : typeof raw.download_url === "string" ? raw.download_url : undefined,
            raw
        };
    }
    headers(apiKey) {
        if (this.name === "tripo")
            return { Authorization: `Bearer ${apiKey}` };
        return { Authorization: `Bearer ${apiKey}` };
    }
}
function endpointFor(provider, mode) {
    if (provider === "meshy")
        return mode === "image" ? "/v1/image-to-3d" : "/v2/text-to-3d";
    if (provider === "tripo")
        return "/v2/openapi/task";
    return mode === "image" ? "/api/v1/image-to-3d" : "/api/v1/text-to-3d";
}
function providerBody(provider, mode, request) {
    const prompt = buildIndustrialPrompt(request);
    if (provider === "tripo") {
        return {
            type: mode === "image" ? "image_to_model" : "text_to_model",
            file: request.imageUrl,
            prompt,
            model_version: "v2.5-20250123",
            output_format: request.outputFormat
        };
    }
    if (provider === "meshy") {
        return mode === "image"
            ? {
                image_url: request.imageUrl,
                enable_pbr: true,
                should_remesh: true,
                should_texture: true,
                output_format: request.outputFormat,
                art_style: "realistic",
                prompt
            }
            : {
                mode: "preview",
                prompt,
                art_style: "realistic",
                should_remesh: true
            };
    }
    return {
        prompt,
        image_url: request.imageUrl,
        output_format: request.outputFormat,
        geometry_type: "hard_surface"
    };
}
function buildIndustrialPrompt(request) {
    return [
        request.prompt,
        `Object type: ${request.assetType}.`,
        `Style: ${request.style}.`,
        "Industrial training simulator asset, clean hard-surface geometry, realistic proportions, no characters, no decorative clutter.",
        "Model should be suitable for Quest VR optimization, with separate material regions where useful."
    ].filter(Boolean).join(" ");
}
function normalizeStatus(status) {
    const value = String(status ?? "").toLowerCase();
    if (["queued", "pending", "created"].includes(value))
        return "queued";
    if (["processing", "running", "in_progress"].includes(value))
        return "processing";
    if (["completed", "success", "succeeded", "finished"].includes(value))
        return "completed";
    if (["failed", "error", "cancelled"].includes(value))
        return "failed";
    return "unknown";
}

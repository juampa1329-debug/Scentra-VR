const keywordMap = [
    { type: "solar_panel", keywords: ["solar panel", "photovoltaic", "pv panel", "module"] },
    { type: "mount", keywords: ["mount", "rail", "bracket", "clamp", "rack"] },
    { type: "inverter", keywords: ["inverter", "converter", "mppt"] },
    { type: "dc_connector", keywords: ["mc4", "connector", "plug", "terminal"] },
    { type: "cable", keywords: ["cable", "wire", "lead", "harness"] },
    { type: "tool", keywords: ["tool", "drill", "wrench", "screwdriver", "multimeter"] },
    { type: "ppe", keywords: ["helmet", "glove", "harness", "goggles", "ppe"] },
    { type: "electrical_box", keywords: ["combiner", "junction box", "breaker", "electrical box"] }
];
export function detectAssetType(description, allowedTypes) {
    const text = description.toLowerCase();
    let best = {
        assetType: "industrial_component",
        confidence: 0.35,
        matchedKeywords: []
    };
    for (const entry of keywordMap) {
        if (allowedTypes && !allowedTypes.includes(entry.type))
            continue;
        const matches = entry.keywords.filter((keyword) => text.includes(keyword));
        if (matches.length > best.matchedKeywords.length) {
            best = {
                assetType: entry.type,
                confidence: Math.min(0.95, 0.45 + matches.length * 0.2),
                matchedKeywords: matches
            };
        }
    }
    return best;
}
export function classifyReferenceImageFallback(input) {
    const source = `${input.imagePath ?? ""} ${input.imageUrl ?? ""}`.replace(/[_-]/g, " ");
    const detection = detectAssetType(source);
    const notes = [
        "Local fallback classification used. For visual classification, connect a vision-capable provider in a later phase.",
        `Expected domain: ${input.expectedDomain}.`
    ];
    return {
        assetType: detection.assetType,
        confidence: detection.confidence,
        notes
    };
}

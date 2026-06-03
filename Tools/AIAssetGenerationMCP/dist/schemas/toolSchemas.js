import { z } from "zod";
export const projectRelativePathSchema = z
    .string()
    .min(1)
    .max(260)
    .regex(/^[A-Za-z0-9_./() -]+$/, "Path contains unsupported characters.")
    .refine((path) => !path.includes(".."), "Parent traversal is not allowed.");
export const urlSchema = z.string().url().max(1000);
export const assetNameSchema = z
    .string()
    .min(1)
    .max(80)
    .regex(/^[A-Za-z0-9_. -]+$/);
export const providerSchema = z.enum(["meshy", "tripo", "rodin"]);
export const assetTypeSchema = z.enum([
    "solar_panel",
    "mount",
    "inverter",
    "dc_connector",
    "cable",
    "tool",
    "ppe",
    "electrical_box",
    "industrial_component",
    "unknown"
]);
export const generationStyleSchema = z.enum(["industrial", "hard_surface", "training_prop"]);
export const assetFormatSchema = z.enum(["fbx", "glb", "obj"]);
export const questBudgetSchema = z.object({
    maxTriangles: z.number().int().positive().max(200000).default(12000),
    maxMaterials: z.number().int().positive().max(16).default(3),
    textureResolution: z.enum(["512", "1024", "2048"]).default("1024"),
    requireCollider: z.boolean().default(true),
    requireLods: z.boolean().default(true)
});
export const classifyReferenceImageShape = {
    imagePath: projectRelativePathSchema.optional(),
    imageUrl: urlSchema.optional(),
    expectedDomain: z.enum(["solar_installation", "industrial_training", "electrical", "generic"]).default("industrial_training")
};
export const classifyReferenceImageSchema = z.object(classifyReferenceImageShape)
    .refine((value) => value.imagePath || value.imageUrl, "imagePath or imageUrl is required.");
export const autoDetectAssetTypeShape = {
    description: z.string().min(1).max(1200).optional(),
    imagePath: projectRelativePathSchema.optional(),
    imageUrl: urlSchema.optional(),
    allowedTypes: z.array(assetTypeSchema).min(1).max(16).optional()
};
export const autoDetectAssetTypeSchema = z.object(autoDetectAssetTypeShape)
    .refine((value) => value.description || value.imagePath || value.imageUrl, "description, imagePath, or imageUrl is required.");
export const generateAssetFromImageShape = {
    provider: providerSchema.default("meshy"),
    imagePath: projectRelativePathSchema.optional(),
    imageUrl: urlSchema.optional(),
    assetName: assetNameSchema,
    assetType: assetTypeSchema.default("industrial_component"),
    style: generationStyleSchema.default("industrial"),
    prompt: z.string().min(1).max(1500).optional(),
    outputFormat: assetFormatSchema.default("glb"),
    questBudget: questBudgetSchema.default({}),
    waitForCompletion: z.boolean().default(false)
};
export const generateAssetFromImageSchema = z.object(generateAssetFromImageShape)
    .refine((value) => value.imagePath || value.imageUrl, "imagePath or imageUrl is required.");
export const generateAssetFromTextSchema = z.object({
    provider: providerSchema.default("meshy"),
    prompt: z.string().min(1).max(1800),
    assetName: assetNameSchema,
    assetType: assetTypeSchema.default("industrial_component"),
    style: generationStyleSchema.default("industrial"),
    outputFormat: assetFormatSchema.default("glb"),
    questBudget: questBudgetSchema.default({}),
    waitForCompletion: z.boolean().default(false)
});
export const validateGeneratedMeshShape = {
    assetManifestPath: projectRelativePathSchema.optional(),
    assetPath: projectRelativePathSchema.optional(),
    metrics: z.object({
        triangles: z.number().int().nonnegative().optional(),
        vertices: z.number().int().nonnegative().optional(),
        materials: z.number().int().nonnegative().optional(),
        textures: z.number().int().nonnegative().optional(),
        hasUv0: z.boolean().optional(),
        hasReadableGeometry: z.boolean().optional()
    }).default({}),
    questBudget: questBudgetSchema.default({})
};
export const validateGeneratedMeshSchema = z.object(validateGeneratedMeshShape)
    .refine((value) => value.assetManifestPath || value.assetPath || Object.keys(value.metrics).length > 0, "assetManifestPath, assetPath, or metrics is required.");
export const downloadGeneratedAssetSchema = z.object({
    provider: providerSchema,
    providerJobId: z.string().min(1).max(160),
    assetName: assetNameSchema,
    downloadUrl: urlSchema.optional(),
    outputDirectory: projectRelativePathSchema.default("Assets/_Project/Art/Models/Generated/AI")
});
export const sendToBlenderPipelineSchema = z.object({
    assetPath: projectRelativePathSchema,
    assetName: assetNameSchema,
    recipeOutputPath: projectRelativePathSchema.default("Tools/BlenderAssetMCP/examples/ai_generated_asset_pipeline.json"),
    sourceFormat: z.enum(["fbx", "glb"]).default("glb"),
    questBudget: questBudgetSchema.default({}),
    generateCollider: z.boolean().default(true),
    createLods: z.boolean().default(true),
    reduceMaterials: z.boolean().default(true)
});
export const generateLowpolyVersionSchema = z.object({
    assetPath: projectRelativePathSchema,
    assetName: assetNameSchema,
    targetTriangles: z.number().int().positive().max(100000).default(6000),
    recipeOutputPath: projectRelativePathSchema.default("Tools/BlenderAssetMCP/examples/ai_lowpoly_pipeline.json")
});
export const generateCollisionMeshSchema = z.object({
    assetPath: projectRelativePathSchema,
    assetName: assetNameSchema,
    colliderType: z.enum(["box", "sphere", "capsule", "convex_hull", "low_poly_mesh"]).default("convex_hull"),
    triangleBudget: z.number().int().positive().max(5000).default(500),
    recipeOutputPath: projectRelativePathSchema.default("Tools/BlenderAssetMCP/examples/ai_collision_pipeline.json")
});
export const createQuestReadyAssetShape = {
    provider: providerSchema.default("meshy"),
    assetName: assetNameSchema,
    assetType: assetTypeSchema.default("industrial_component"),
    prompt: z.string().min(1).max(1800).optional(),
    imagePath: projectRelativePathSchema.optional(),
    imageUrl: urlSchema.optional(),
    outputDirectory: projectRelativePathSchema.default("Assets/_Project/Art/Models/Generated/AI"),
    blenderRecipePath: projectRelativePathSchema.default("Tools/BlenderAssetMCP/examples/ai_quest_ready_pipeline.json"),
    questBudget: questBudgetSchema.default({})
};
export const createQuestReadyAssetSchema = z.object(createQuestReadyAssetShape)
    .refine((value) => value.prompt || value.imagePath || value.imageUrl, "prompt, imagePath, or imageUrl is required.");
export const runAiToBlenderPipelineShape = {
    provider: providerSchema.default("meshy"),
    imagePath: projectRelativePathSchema.optional(),
    imageUrl: urlSchema.optional(),
    prompt: z.string().min(1).max(1800).optional(),
    assetName: assetNameSchema,
    assetType: assetTypeSchema.default("industrial_component"),
    outputDirectory: projectRelativePathSchema.default("Assets/_Project/Art/Models/Generated/AI"),
    blenderRecipePath: projectRelativePathSchema.default("Tools/BlenderAssetMCP/examples/ai_to_blender_pipeline.json"),
    pipelineLogPath: projectRelativePathSchema.default(".ai-asset-generation-mcp/logs/ai_to_blender_pipeline.json"),
    questBudget: questBudgetSchema.default({}),
    queueBlenderCommands: z.boolean().default(false)
};
export const runAiToBlenderPipelineSchema = z.object(runAiToBlenderPipelineShape)
    .refine((value) => value.prompt || value.imagePath || value.imageUrl, "prompt, imagePath, or imageUrl is required.");
export const createSolarPanelXrPipelineShape = {
    provider: providerSchema.default("meshy"),
    imagePath: projectRelativePathSchema.optional(),
    imageUrl: urlSchema.optional(),
    assetName: assetNameSchema.default("XR_SolarPanel_AI"),
    outputDirectory: projectRelativePathSchema.default("Assets/_Project/Art/Models/Generated/AI"),
    blenderRecipePath: projectRelativePathSchema.default("Tools/BlenderAssetMCP/examples/solar_panel_ai_to_blender_pipeline.json"),
    pipelineLogPath: projectRelativePathSchema.default(".ai-asset-generation-mcp/logs/solar_panel_ai_to_blender_pipeline.json"),
    queueBlenderCommands: z.boolean().default(false)
};
export const createSolarPanelXrPipelineSchema = z.object(createSolarPanelXrPipelineShape)
    .refine((value) => value.imagePath || value.imageUrl, "imagePath or imageUrl is required.");
export const toolSchemas = {
    generate_asset_from_image: generateAssetFromImageSchema,
    generate_asset_from_text: generateAssetFromTextSchema,
    validate_generated_mesh: validateGeneratedMeshSchema,
    download_generated_asset: downloadGeneratedAssetSchema,
    send_to_blender_pipeline: sendToBlenderPipelineSchema,
    generate_lowpoly_version: generateLowpolyVersionSchema,
    generate_collision_mesh: generateCollisionMeshSchema,
    create_quest_ready_asset: createQuestReadyAssetSchema,
    classify_reference_image: classifyReferenceImageSchema,
    auto_detect_asset_type: autoDetectAssetTypeSchema,
    run_ai_to_blender_pipeline: runAiToBlenderPipelineSchema,
    create_solar_panel_xr_pipeline: createSolarPanelXrPipelineSchema
};
export const toolSchemaShapes = {
    generate_asset_from_image: generateAssetFromImageShape,
    generate_asset_from_text: generateAssetFromTextSchema.shape,
    validate_generated_mesh: validateGeneratedMeshShape,
    download_generated_asset: downloadGeneratedAssetSchema.shape,
    send_to_blender_pipeline: sendToBlenderPipelineSchema.shape,
    generate_lowpoly_version: generateLowpolyVersionSchema.shape,
    generate_collision_mesh: generateCollisionMeshSchema.shape,
    create_quest_ready_asset: createQuestReadyAssetShape,
    classify_reference_image: classifyReferenceImageShape,
    auto_detect_asset_type: autoDetectAssetTypeShape,
    run_ai_to_blender_pipeline: runAiToBlenderPipelineShape,
    create_solar_panel_xr_pipeline: createSolarPanelXrPipelineShape
};

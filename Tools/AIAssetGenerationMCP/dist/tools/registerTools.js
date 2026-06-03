import { readFile } from "node:fs/promises";
import { randomUUID } from "node:crypto";
import { dirname } from "node:path";
import { Logger } from "../logging/logger.js";
import { classifyReferenceImageFallback, detectAssetType } from "../orchestration/assetClassifier.js";
import { queueBlenderRecipe } from "../orchestration/blenderQueue.js";
import { writeQuestBlenderRecipe } from "../orchestration/blenderRecipe.js";
import { writePipelineLog } from "../orchestration/pipelineLogger.js";
import { createProvider } from "../providers/providerFactory.js";
import { toolSchemas, toolSchemaShapes } from "../schemas/toolSchemas.js";
import { extensionForFormat, inferFormatFromPath, resolveSafeProjectPath, writeProjectBinary, writeProjectJson } from "../storage/safePaths.js";
import { manifestFromJob, writeManifest } from "../storage/manifestStore.js";
import { validateMesh } from "../validation/meshValidation.js";
const definitions = [
    { name: "generate_asset_from_image", description: "Create an AI 3D generation job from a reference image using a whitelisted provider.", schema: toolSchemaShapes.generate_asset_from_image },
    { name: "generate_asset_from_text", description: "Create an AI 3D generation job from an industrial asset text prompt.", schema: toolSchemaShapes.generate_asset_from_text },
    { name: "validate_generated_mesh", description: "Validate generated asset metrics against Meta Quest budgets.", schema: toolSchemaShapes.validate_generated_mesh },
    { name: "download_generated_asset", description: "Download a generated asset from an approved provider into the Unity project.", schema: toolSchemaShapes.download_generated_asset },
    { name: "send_to_blender_pipeline", description: "Write a Blender Asset MCP recipe for optimization, colliders, LODs, and Unity export.", schema: toolSchemaShapes.send_to_blender_pipeline },
    { name: "generate_lowpoly_version", description: "Write a Blender Asset MCP recipe focused on low-poly reduction.", schema: toolSchemaShapes.generate_lowpoly_version },
    { name: "generate_collision_mesh", description: "Write a Blender Asset MCP recipe focused on collider generation.", schema: toolSchemaShapes.generate_collision_mesh },
    { name: "create_quest_ready_asset", description: "Orchestrate AI generation and Blender recipe creation for a Quest-ready XR asset.", schema: toolSchemaShapes.create_quest_ready_asset },
    { name: "classify_reference_image", description: "Classify a reference image source into an industrial XR asset category.", schema: toolSchemaShapes.classify_reference_image },
    { name: "auto_detect_asset_type", description: "Auto-detect asset type from prompt text or reference source metadata.", schema: toolSchemaShapes.auto_detect_asset_type },
    { name: "run_ai_to_blender_pipeline", description: "Run the first AI-to-Blender orchestration pipeline for an XR-ready industrial asset.", schema: toolSchemaShapes.run_ai_to_blender_pipeline },
    { name: "create_solar_panel_xr_pipeline", description: "Create a solar panel XR-ready AI generation and Blender optimization pipeline.", schema: toolSchemaShapes.create_solar_panel_xr_pipeline }
];
export function registerAiAssetGenerationTools(server) {
    const logger = new Logger();
    for (const definition of definitions) {
        server.tool(definition.name, definition.description, definition.schema, async (args) => {
            const result = await dispatchTool(definition.name, args);
            logger.write("info", "AI Asset Generation MCP tool completed", { tool: definition.name });
            return {
                content: [
                    {
                        type: "text",
                        text: JSON.stringify(result, null, 2)
                    }
                ]
            };
        });
    }
}
export async function dispatchTool(name, args) {
    switch (name) {
        case "generate_asset_from_image":
            return generateAssetFromImage(args);
        case "generate_asset_from_text":
            return generateAssetFromText(args);
        case "validate_generated_mesh":
            return validateGeneratedMesh(args);
        case "download_generated_asset":
            return downloadGeneratedAsset(args);
        case "send_to_blender_pipeline":
            return sendToBlenderPipeline(args);
        case "generate_lowpoly_version":
            return generateLowpolyVersion(args);
        case "generate_collision_mesh":
            return generateCollisionMesh(args);
        case "create_quest_ready_asset":
            return createQuestReadyAsset(args);
        case "classify_reference_image":
            return classifyReferenceImage(args);
        case "auto_detect_asset_type":
            return autoDetectAssetType(args);
        case "run_ai_to_blender_pipeline":
            return runAiToBlenderPipeline(args);
        case "create_solar_panel_xr_pipeline":
            return createSolarPanelXrPipeline(args);
    }
}
async function generateAssetFromImage(args) {
    const parsed = toolSchemas.generate_asset_from_image.parse(args);
    const provider = createProvider(parsed.provider);
    const job = await provider.generateFromImage({
        provider: parsed.provider,
        assetName: parsed.assetName,
        assetType: parsed.assetType,
        prompt: parsed.prompt,
        imagePath: parsed.imagePath,
        imageUrl: parsed.imageUrl,
        outputFormat: parsed.outputFormat,
        style: parsed.style,
        waitForCompletion: parsed.waitForCompletion
    });
    const manifest = await writeManifest(manifestFromJob(job, { mode: "image", imagePath: parsed.imagePath, imageUrl: parsed.imageUrl, prompt: parsed.prompt }, parsed.questBudget));
    return {
        queued: job.status !== "failed",
        job,
        manifestPath: manifest.manifestPath,
        next: job.downloadUrl ? "Use download_generated_asset, then send_to_blender_pipeline." : "Poll the provider externally until a download URL is available, then use download_generated_asset."
    };
}
async function generateAssetFromText(args) {
    const parsed = toolSchemas.generate_asset_from_text.parse(args);
    const provider = createProvider(parsed.provider);
    const job = await provider.generateFromText({
        provider: parsed.provider,
        assetName: parsed.assetName,
        assetType: parsed.assetType,
        prompt: parsed.prompt,
        outputFormat: parsed.outputFormat,
        style: parsed.style,
        waitForCompletion: parsed.waitForCompletion
    });
    const manifest = await writeManifest(manifestFromJob(job, { mode: "text", prompt: parsed.prompt }, parsed.questBudget));
    return {
        queued: job.status !== "failed",
        job,
        manifestPath: manifest.manifestPath,
        next: "Use download_generated_asset when the provider job has a downloadable model."
    };
}
async function validateGeneratedMesh(args) {
    const parsed = toolSchemas.validate_generated_mesh.parse(args);
    const validation = validateMesh(parsed.metrics, parsed.questBudget);
    if (parsed.assetManifestPath) {
        await writeProjectJson(`${dirname(parsed.assetManifestPath)}/validation_${Date.now()}.json`, validation);
    }
    return {
        assetManifestPath: parsed.assetManifestPath,
        assetPath: parsed.assetPath,
        budget: parsed.questBudget,
        validation
    };
}
async function downloadGeneratedAsset(args) {
    const parsed = toolSchemas.download_generated_asset.parse(args);
    const provider = createProvider(parsed.provider);
    const bytes = await provider.downloadAsset(parsed.providerJobId, parsed.downloadUrl);
    const extension = parsed.downloadUrl ? extensionFromUrl(parsed.downloadUrl) : ".glb";
    const assetPath = `${parsed.outputDirectory}/${parsed.assetName}${extension}`;
    await writeProjectBinary(assetPath, bytes);
    const manifest = await writeManifest({
        assetName: parsed.assetName,
        assetType: "industrial_component",
        provider: parsed.provider,
        providerJobId: parsed.providerJobId,
        status: "downloaded",
        source: { mode: "download" },
        assetPath,
        downloadUrl: parsed.downloadUrl
    });
    return {
        downloaded: true,
        assetPath,
        manifestPath: manifest.manifestPath,
        next: "Use send_to_blender_pipeline to optimize the asset for Quest and Unity XR."
    };
}
async function sendToBlenderPipeline(args) {
    const parsed = toolSchemas.send_to_blender_pipeline.parse(args);
    const recipe = await writeQuestBlenderRecipe({
        assetPath: parsed.assetPath,
        assetName: parsed.assetName,
        sourceFormat: parsed.sourceFormat,
        recipeOutputPath: parsed.recipeOutputPath,
        maxTriangles: parsed.questBudget.maxTriangles,
        maxMaterials: parsed.questBudget.maxMaterials,
        generateCollider: parsed.generateCollider,
        createLods: parsed.createLods,
        reduceMaterials: parsed.reduceMaterials
    });
    return {
        recipeWritten: true,
        recipePath: parsed.recipeOutputPath,
        steps: recipe.length,
        next: "Run BlenderAssetMCP run_asset_pipeline_recipe with this recipe path, then process it in Blender."
    };
}
async function generateLowpolyVersion(args) {
    const parsed = toolSchemas.generate_lowpoly_version.parse(args);
    const recipe = [
        {
            tool: inferFormatFromPath(parsed.assetPath) === "fbx" ? "import_fbx" : "import_glb",
            arguments: { sourcePath: parsed.assetPath, collectionName: parsed.assetName, applyTransforms: true }
        },
        {
            tool: "decimate_mesh",
            arguments: { targetObject: parsed.assetName, ratio: 0.5, maxTriangles: parsed.targetTriangles }
        },
        {
            tool: "export_unity_ready",
            arguments: { assetName: `${parsed.assetName}_LowPoly`, outputDirectory: "Assets/_Project/Art/Models/Generated/Optimized", exportFbx: true, writeManifest: true }
        }
    ];
    await writeProjectJson(parsed.recipeOutputPath, recipe);
    return { recipeWritten: true, recipePath: parsed.recipeOutputPath, steps: recipe.length };
}
async function generateCollisionMesh(args) {
    const parsed = toolSchemas.generate_collision_mesh.parse(args);
    const recipe = [
        {
            tool: inferFormatFromPath(parsed.assetPath) === "fbx" ? "import_fbx" : "import_glb",
            arguments: { sourcePath: parsed.assetPath, collectionName: parsed.assetName, applyTransforms: true }
        },
        {
            tool: "generate_collider",
            arguments: { targetObject: parsed.assetName, colliderType: parsed.colliderType, outputName: `${parsed.assetName}_Collider`, triangleBudget: parsed.triangleBudget }
        },
        {
            tool: "export_unity_ready",
            arguments: { assetName: `${parsed.assetName}_Collider`, outputDirectory: "Assets/_Project/Art/Models/Generated/Colliders", exportFbx: true, writeManifest: true }
        }
    ];
    await writeProjectJson(parsed.recipeOutputPath, recipe);
    return { recipeWritten: true, recipePath: parsed.recipeOutputPath, steps: recipe.length };
}
async function createQuestReadyAsset(args) {
    const parsed = toolSchemas.create_quest_ready_asset.parse(args);
    const generation = parsed.imagePath || parsed.imageUrl
        ? await generateAssetFromImage({
            provider: parsed.provider,
            assetName: parsed.assetName,
            assetType: parsed.assetType,
            prompt: parsed.prompt,
            imagePath: parsed.imagePath,
            imageUrl: parsed.imageUrl,
            outputFormat: "glb",
            questBudget: parsed.questBudget,
            waitForCompletion: false
        })
        : await generateAssetFromText({
            provider: parsed.provider,
            assetName: parsed.assetName,
            assetType: parsed.assetType,
            prompt: parsed.prompt,
            outputFormat: "glb",
            questBudget: parsed.questBudget,
            waitForCompletion: false
        });
    const placeholderPath = `${parsed.outputDirectory}/${parsed.assetName}${extensionForFormat("glb")}`;
    const recipe = await writeQuestBlenderRecipe({
        assetPath: placeholderPath,
        assetName: parsed.assetName,
        sourceFormat: "glb",
        recipeOutputPath: parsed.blenderRecipePath,
        maxTriangles: parsed.questBudget.maxTriangles,
        maxMaterials: parsed.questBudget.maxMaterials,
        generateCollider: parsed.questBudget.requireCollider,
        createLods: parsed.questBudget.requireLods,
        reduceMaterials: true
    });
    return {
        orchestrationCreated: true,
        generation,
        expectedAssetPath: placeholderPath,
        blenderRecipePath: parsed.blenderRecipePath,
        blenderSteps: recipe.length,
        next: "When the provider model is ready, download it to expectedAssetPath and run the Blender recipe."
    };
}
async function classifyReferenceImage(args) {
    const parsed = toolSchemas.classify_reference_image.parse(args);
    return {
        classification: classifyReferenceImageFallback(parsed),
        input: parsed
    };
}
async function autoDetectAssetType(args) {
    const parsed = toolSchemas.auto_detect_asset_type.parse(args);
    const allowedTypes = parsed.allowedTypes;
    const sourceText = [parsed.description, parsed.imagePath, parsed.imageUrl].filter(Boolean).join(" ");
    return {
        detection: detectAssetType(sourceText, allowedTypes),
        input: parsed
    };
}
async function runAiToBlenderPipeline(args) {
    const parsed = toolSchemas.run_ai_to_blender_pipeline.parse(args);
    return executeAiToBlenderPipeline({
        provider: parsed.provider,
        imagePath: parsed.imagePath,
        imageUrl: parsed.imageUrl,
        prompt: parsed.prompt,
        assetName: parsed.assetName,
        assetType: parsed.assetType,
        outputDirectory: parsed.outputDirectory,
        blenderRecipePath: parsed.blenderRecipePath,
        pipelineLogPath: parsed.pipelineLogPath,
        questBudget: parsed.questBudget,
        queueBlenderCommands: parsed.queueBlenderCommands
    });
}
async function createSolarPanelXrPipeline(args) {
    const parsed = toolSchemas.create_solar_panel_xr_pipeline.parse(args);
    return executeAiToBlenderPipeline({
        provider: parsed.provider,
        imagePath: parsed.imagePath,
        imageUrl: parsed.imageUrl,
        prompt: [
            "Generate a realistic photovoltaic solar panel training asset for an industrial VR simulator.",
            "The model must include a thin aluminum frame, dark photovoltaic cell grid, rear mounting frame, junction box, and short DC cable leads.",
            "Hard-surface clean topology, flat rectangular proportions, no environment, no people, no text labels, no decorative base.",
            "Designed for Meta Quest 3 VR training: simple silhouette, optimized materials, clean pivots, collider-ready geometry."
        ].join(" "),
        assetName: parsed.assetName,
        assetType: "solar_panel",
        outputDirectory: parsed.outputDirectory,
        blenderRecipePath: parsed.blenderRecipePath,
        pipelineLogPath: parsed.pipelineLogPath,
        questBudget: {
            maxTriangles: 10000,
            maxMaterials: 3,
            textureResolution: "1024",
            requireCollider: true,
            requireLods: true
        },
        queueBlenderCommands: parsed.queueBlenderCommands
    });
}
async function executeAiToBlenderPipeline(options) {
    const pipelineId = randomUUID();
    const provider = createProvider(options.provider);
    const generatedAssetPath = `${options.outputDirectory}/${options.assetName}.glb`;
    const expectedUnityFbxPath = `Assets/_Project/Art/Models/Generated/Optimized/${options.assetName}.fbx`;
    const job = options.imagePath || options.imageUrl
        ? await provider.generateFromImage({
            provider: options.provider,
            assetName: options.assetName,
            assetType: options.assetType,
            prompt: options.prompt,
            imagePath: options.imagePath,
            imageUrl: options.imageUrl,
            outputFormat: "glb",
            style: "hard_surface",
            waitForCompletion: false
        })
        : await provider.generateFromText({
            provider: options.provider,
            assetName: options.assetName,
            assetType: options.assetType,
            prompt: options.prompt,
            outputFormat: "glb",
            style: "hard_surface",
            waitForCompletion: false
        });
    let downloaded = false;
    if (job.downloadUrl) {
        const bytes = await provider.downloadAsset(job.providerJobId, job.downloadUrl);
        await writeProjectBinary(generatedAssetPath, bytes);
        downloaded = true;
    }
    const validation = validateMesh({
        hasUv0: true,
        hasReadableGeometry: downloaded || undefined
    }, options.questBudget);
    const recipe = await writeQuestBlenderRecipe({
        assetPath: generatedAssetPath,
        assetName: options.assetName,
        sourceFormat: "glb",
        recipeOutputPath: options.blenderRecipePath,
        maxTriangles: options.questBudget.maxTriangles,
        maxMaterials: options.questBudget.maxMaterials,
        generateCollider: options.questBudget.requireCollider,
        createLods: options.questBudget.requireLods,
        reduceMaterials: true,
        colliderType: "convex_hull",
        colliderTriangleBudget: 600,
        pivotMode: "bottom_center",
        exportDirectory: "Assets/_Project/Art/Models/Generated/Optimized",
        exportGlbPreview: true
    });
    const queuedBlenderCommands = options.queueBlenderCommands
        ? await queueBlenderRecipe(recipe)
        : [];
    const manifest = await writeManifest({
        assetName: options.assetName,
        assetType: options.assetType,
        provider: options.provider,
        providerJobId: job.providerJobId,
        status: downloaded ? "downloaded_and_recipe_created" : "generation_job_created",
        source: {
            mode: options.imagePath || options.imageUrl ? "image" : "text",
            imagePath: options.imagePath,
            imageUrl: options.imageUrl,
            prompt: options.prompt
        },
        assetPath: generatedAssetPath,
        downloadUrl: job.downloadUrl,
        questBudget: options.questBudget,
        validation,
        blenderRecipePath: options.blenderRecipePath,
        raw: job.raw
    });
    const logEntry = {
        pipelineId,
        createdAt: new Date().toISOString(),
        assetName: options.assetName,
        assetType: options.assetType,
        reference: {
            imagePath: options.imagePath,
            imageUrl: options.imageUrl,
            prompt: options.prompt
        },
        provider: options.provider,
        providerJobId: job.providerJobId,
        generatedAssetPath,
        blenderRecipePath: options.blenderRecipePath,
        expectedUnityFbxPath,
        validation,
        queuedBlenderCommands,
        status: downloaded ? "ready_for_blender" : "waiting_for_provider_asset",
        next: downloaded
            ? [
                "Run blender --background --python Tools/BlenderAssetMCP/blender/process_commands.py if commands were queued.",
                "Or run BlenderAssetMCP run_asset_pipeline_recipe with the generated recipe path.",
                "Import the exported FBX into Unity and create the XR prefab using the Quest asset pipeline."
            ]
            : [
                "Wait for the AI provider job to complete.",
                "Download the model to generatedAssetPath with download_generated_asset.",
                "Run BlenderAssetMCP run_asset_pipeline_recipe with the generated recipe path.",
                "Process the queued Blender commands to export the Unity-ready FBX."
            ]
    };
    await writePipelineLog(options.pipelineLogPath, logEntry);
    return {
        pipelineCreated: true,
        pipelineId,
        assetName: options.assetName,
        assetType: options.assetType,
        providerJob: job,
        downloaded,
        generatedAssetPath,
        blenderRecipePath: options.blenderRecipePath,
        pipelineLogPath: options.pipelineLogPath,
        manifestPath: manifest.manifestPath,
        expectedUnityFbxPath,
        validation,
        blenderRecipeSteps: recipe.length,
        queuedBlenderCommands,
        next: logEntry.next
    };
}
function extensionFromUrl(url) {
    const clean = url.split("?")[0].toLowerCase();
    if (clean.endsWith(".fbx"))
        return ".fbx";
    if (clean.endsWith(".obj"))
        return ".obj";
    return ".glb";
}
export async function readGeneratedManifest(relativePath) {
    return JSON.parse(await readFile(resolveSafeProjectPath(relativePath), "utf8"));
}

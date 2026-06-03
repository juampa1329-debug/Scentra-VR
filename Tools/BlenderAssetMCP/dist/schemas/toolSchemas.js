import { z } from "zod";
export const projectRelativePathSchema = z
    .string()
    .min(1)
    .max(240)
    .regex(/^[A-Za-z0-9_./() -]+$/, "Path contains unsupported characters.")
    .refine((path) => !path.includes(".."), "Parent traversal is not allowed.");
export const assetNameSchema = z
    .string()
    .min(1)
    .max(80)
    .regex(/^[A-Za-z0-9_. -]+$/);
export const vector3Schema = z.object({
    x: z.number().finite(),
    y: z.number().finite(),
    z: z.number().finite()
});
export const importFbxSchema = z.object({
    sourcePath: projectRelativePathSchema,
    collectionName: assetNameSchema.default("Imported_FBX"),
    scale: z.number().positive().max(100).default(1),
    applyTransforms: z.boolean().default(true)
});
export const importGlbSchema = z.object({
    sourcePath: projectRelativePathSchema,
    collectionName: assetNameSchema.default("Imported_GLB"),
    mergeVertices: z.boolean().default(true)
});
export const optimizeMeshSchema = z.object({
    targetObject: assetNameSchema.optional(),
    mergeByDistance: z.boolean().default(true),
    mergeDistance: z.number().min(0).max(0.1).default(0.001),
    recalculateNormals: z.boolean().default(true),
    removeLooseGeometry: z.boolean().default(true)
});
export const decimateMeshSchema = z.object({
    targetObject: assetNameSchema.optional(),
    ratio: z.number().positive().max(1).default(0.5),
    maxTriangles: z.number().int().positive().max(500000).optional()
});
export const generateUvsSchema = z.object({
    targetObject: assetNameSchema.optional(),
    method: z.enum(["smart_project", "cube_project"]).default("smart_project"),
    islandMargin: z.number().min(0).max(0.2).default(0.02)
});
export const generateColliderSchema = z.object({
    targetObject: assetNameSchema,
    colliderType: z.enum(["box", "sphere", "capsule", "convex_hull", "low_poly_mesh"]),
    outputName: assetNameSchema.optional(),
    triangleBudget: z.number().int().positive().max(5000).default(500)
});
export const createLodsSchema = z.object({
    targetObject: assetNameSchema,
    levels: z.array(z.number().positive().max(1)).min(1).max(4).default([0.6, 0.3, 0.15]),
    namePrefix: assetNameSchema.optional()
});
export const fixPivotsSchema = z.object({
    targetObject: assetNameSchema.optional(),
    mode: z.enum(["bounds_center", "bottom_center", "world_origin", "cursor"]).default("bounds_center")
});
export const centerOriginSchema = z.object({
    targetObject: assetNameSchema.optional(),
    moveGeometryToOrigin: z.boolean().default(false)
});
export const applyTransformsSchema = z.object({
    targetObject: assetNameSchema.optional(),
    location: z.boolean().default(false),
    rotation: z.boolean().default(true),
    scale: z.boolean().default(true)
});
export const generateSnapPointsSchema = z.object({
    targetObject: assetNameSchema,
    points: z.array(z.object({
        name: assetNameSchema,
        position: vector3Schema,
        rotationEuler: vector3Schema.default({ x: 0, y: 0, z: 0 })
    })).min(1).max(32)
});
export const validateAssetSchema = z.object({
    targetObject: assetNameSchema.optional(),
    maxTriangles: z.number().int().positive().max(1000000).default(10000),
    maxMaterials: z.number().int().positive().max(128).default(4),
    requireAppliedScale: z.boolean().default(true),
    requireCollider: z.boolean().default(false)
});
export const exportQuestAssetSchema = z.object({
    outputPath: projectRelativePathSchema,
    format: z.enum(["fbx", "glb"]).default("fbx"),
    selectedOnly: z.boolean().default(false),
    applyTransforms: z.boolean().default(true),
    includeColliders: z.boolean().default(true)
});
export const exportUnityReadySchema = z.object({
    outputDirectory: projectRelativePathSchema.default("Assets/_Project/Art/Models/Generated"),
    assetName: assetNameSchema,
    exportFbx: z.boolean().default(true),
    exportGlbPreview: z.boolean().default(false),
    writeManifest: z.boolean().default(true)
});
export const bakeTexturesSchema = z.object({
    targetObject: assetNameSchema,
    outputDirectory: projectRelativePathSchema,
    resolution: z.enum(["512", "1024", "2048"]).default("1024"),
    bakeType: z.enum(["combined", "diffuse", "normal", "ao"]).default("combined")
});
export const reduceMaterialsSchema = z.object({
    targetObject: assetNameSchema.optional(),
    maxMaterials: z.number().int().positive().max(16).default(2),
    mergeSameNamedMaterials: z.boolean().default(true)
});
export const modelSolarPanelFromReferenceSchema = z.object({
    referenceImagePath: projectRelativePathSchema.optional(),
    assetName: assetNameSchema.default("XR_SolarPanel_Blender"),
    width: z.number().positive().max(5).default(1.05),
    height: z.number().positive().max(8).default(1.65),
    thickness: z.number().positive().max(0.3).default(0.055),
    cellRows: z.number().int().min(4).max(16).default(10),
    cellColumns: z.number().int().min(3).max(12).default(6),
    includeRearFrame: z.boolean().default(true),
    includeJunctionBox: z.boolean().default(true),
    includeCables: z.boolean().default(true),
    clearScene: z.boolean().default(true)
});
export const modelSolarSupportStructureFromReferenceSchema = z.object({
    referenceImagePath: projectRelativePathSchema.optional(),
    assetName: assetNameSchema.default("XR_SolarPanelSupport_Blender"),
    compatiblePanelAssetId: assetNameSchema.default("xr_solarpanel_blender"),
    panelWidth: z.number().positive().max(5).default(1.05),
    panelHeight: z.number().positive().max(8).default(1.65),
    railDepth: z.number().positive().max(0.25).default(0.055),
    tiltDegrees: z.number().min(0).max(45).default(12),
    clearScene: z.boolean().default(true)
});
export const modelIndustrialCableFromReferenceSchema = z.object({
    assetName: assetNameSchema.default("XR_DC_Cable_Blender"),
    polarity: z.enum(["positive", "negative"]).default("positive"),
    componentKind: z.enum(["cable_with_connectors", "terminal_socket"]).default("cable_with_connectors"),
    length: z.number().positive().max(3).default(0.85),
    radius: z.number().positive().max(0.05).default(0.012),
    connectorRadius: z.number().positive().max(0.08).default(0.035),
    connectorLength: z.number().positive().max(0.25).default(0.11),
    clearScene: z.boolean().default(true)
});
export const modelSolarInverterFromReferenceSchema = z.object({
    referenceImagePath: projectRelativePathSchema.optional(),
    assetName: assetNameSchema.default("XR_SolarInverter_Blender"),
    width: z.number().positive().max(2).default(0.72),
    height: z.number().positive().max(2.5).default(0.95),
    depth: z.number().positive().max(0.6).default(0.18),
    clearScene: z.boolean().default(true)
});
export const modelIndustrialToolFromReferenceSchema = z.object({
    referenceImagePath: projectRelativePathSchema.optional(),
    assetName: assetNameSchema.default("XR_IndustrialTool_Blender"),
    toolKind: z.enum(["drill", "wrench", "screwdriver", "multimeter"]),
    scale: z.number().positive().max(3).default(1),
    includeGripAnchors: z.boolean().default(true),
    clearScene: z.boolean().default(true)
});
export const modelModularSolarRoofFromReferenceSchema = z.object({
    referenceImagePath: projectRelativePathSchema.optional(),
    assetName: assetNameSchema.default("XR_ModularSolarRoof_Blender"),
    moduleColumns: z.number().int().min(1).max(8).default(3),
    moduleRows: z.number().int().min(1).max(6).default(2),
    moduleWidth: z.number().positive().max(3).default(1.2),
    moduleDepth: z.number().positive().max(3).default(1.0),
    roofThickness: z.number().positive().max(0.3).default(0.08),
    tiltDegrees: z.number().min(0).max(45).default(18),
    panelSlots: z.number().int().min(1).max(12).default(4),
    clearScene: z.boolean().default(true)
});
export const getCommandResultSchema = z.object({
    commandId: z.string().uuid()
});
export const runAssetPipelineRecipeSchema = z.object({
    recipePath: projectRelativePathSchema,
    stopOnValidationError: z.boolean().default(true)
});
export const toolSchemas = {
    import_fbx: importFbxSchema,
    import_glb: importGlbSchema,
    optimize_mesh: optimizeMeshSchema,
    decimate_mesh: decimateMeshSchema,
    generate_uvs: generateUvsSchema,
    generate_collider: generateColliderSchema,
    create_lods: createLodsSchema,
    fix_pivots: fixPivotsSchema,
    center_origin: centerOriginSchema,
    apply_transforms: applyTransformsSchema,
    generate_snap_points: generateSnapPointsSchema,
    validate_asset: validateAssetSchema,
    export_quest_asset: exportQuestAssetSchema,
    export_unity_ready: exportUnityReadySchema,
    bake_textures: bakeTexturesSchema,
    reduce_materials: reduceMaterialsSchema,
    model_solar_panel_from_reference: modelSolarPanelFromReferenceSchema,
    model_solar_support_structure_from_reference: modelSolarSupportStructureFromReferenceSchema,
    model_industrial_cable_from_reference: modelIndustrialCableFromReferenceSchema,
    model_solar_inverter_from_reference: modelSolarInverterFromReferenceSchema,
    model_industrial_tool_from_reference: modelIndustrialToolFromReferenceSchema,
    model_modular_solar_roof_from_reference: modelModularSolarRoofFromReferenceSchema
};
export const utilityToolSchemas = {
    get_command_result: getCommandResultSchema,
    run_asset_pipeline_recipe: runAssetPipelineRecipeSchema
};

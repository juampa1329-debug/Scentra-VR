import { writeProjectJson } from "../storage/safePaths.js";
export async function writeQuestBlenderRecipe(options) {
    const recipe = [];
    recipe.push({
        tool: options.sourceFormat === "fbx" ? "import_fbx" : "import_glb",
        arguments: {
            sourcePath: options.assetPath,
            collectionName: options.assetName,
            applyTransforms: true
        }
    });
    recipe.push({
        tool: "optimize_mesh",
        arguments: {
            targetObject: options.assetName,
            mergeByDistance: true,
            mergeDistance: 0.001,
            recalculateNormals: true,
            removeLooseGeometry: true
        }
    });
    recipe.push({
        tool: "decimate_mesh",
        arguments: {
            targetObject: options.assetName,
            ratio: 0.65,
            maxTriangles: options.maxTriangles
        }
    });
    if (options.reduceMaterials) {
        recipe.push({
            tool: "reduce_materials",
            arguments: {
                targetObject: options.assetName,
                maxMaterials: options.maxMaterials,
                mergeSameNamedMaterials: true
            }
        });
    }
    recipe.push({
        tool: "fix_pivots",
        arguments: {
            targetObject: options.assetName,
            mode: options.pivotMode ?? "bottom_center"
        }
    });
    recipe.push({
        tool: "apply_transforms",
        arguments: {
            targetObject: options.assetName,
            location: false,
            rotation: true,
            scale: true
        }
    });
    if (options.generateCollider) {
        recipe.push({
            tool: "generate_collider",
            arguments: {
                targetObject: options.assetName,
                colliderType: options.colliderType ?? "convex_hull",
                outputName: `${options.assetName}_Collider`,
                triangleBudget: options.colliderTriangleBudget ?? 500
            }
        });
    }
    if (options.createLods) {
        recipe.push({
            tool: "create_lods",
            arguments: {
                targetObject: options.assetName,
                levels: [0.6, 0.3, 0.15],
                namePrefix: `${options.assetName}_LOD`
            }
        });
    }
    recipe.push({
        tool: "validate_asset",
        arguments: {
            targetObject: options.assetName,
            maxTriangles: options.maxTriangles,
            maxMaterials: options.maxMaterials,
            requireAppliedScale: true,
            requireCollider: options.generateCollider
        }
    });
    recipe.push({
        tool: "export_unity_ready",
        arguments: {
            assetName: options.assetName,
            outputDirectory: options.exportDirectory ?? "Assets/_Project/Art/Models/Generated/Optimized",
            exportFbx: true,
            exportGlbPreview: options.exportGlbPreview ?? true,
            writeManifest: true
        }
    });
    await writeProjectJson(options.recipeOutputPath, recipe);
    return recipe;
}

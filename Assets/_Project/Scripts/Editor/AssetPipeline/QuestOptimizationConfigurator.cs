using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public static class QuestOptimizationConfigurator
    {
        [MenuItem("Scentra/Asset Pipeline/Blender To Unity XR/Configure Quest Physics Settings")]
        public static void ConfigureQuestPhysicsSettings()
        {
            Physics.defaultSolverIterations = 6;
            Physics.defaultSolverVelocityIterations = 1;
            Physics.defaultContactOffset = 0.01f;
            Physics.sleepThreshold = 0.005f;
            Physics.queriesHitBackfaces = false;
            Physics.queriesHitTriggers = true;
            Debug.Log("Configured mobile-friendly physics defaults for Quest XR training assets.");
        }

        public static void ConfigureModelImport(string modelPath)
        {
            if (AssetImporter.GetAtPath(modelPath) is not ModelImporter importer)
                return;

            var changed = false;
            changed |= SetIfDifferent(importer.importCameras, false, value => importer.importCameras = value);
            changed |= SetIfDifferent(importer.importLights, false, value => importer.importLights = value);
            changed |= SetIfDifferent(importer.importAnimation, false, value => importer.importAnimation = value);
            changed |= SetIfDifferent(importer.meshCompression, ModelImporterMeshCompression.Medium, value => importer.meshCompression = value);
            changed |= SetIfDifferent(importer.isReadable, false, value => importer.isReadable = value);
            changed |= SetIfDifferent(importer.optimizeMeshPolygons, true, value => importer.optimizeMeshPolygons = value);
            changed |= SetIfDifferent(importer.optimizeMeshVertices, true, value => importer.optimizeMeshVertices = value);
            changed |= SetIfDifferent(importer.materialImportMode, ModelImporterMaterialImportMode.ImportStandard, value => importer.materialImportMode = value);

            if (changed)
                importer.SaveAndReimport();
        }

        public static void ConfigureMaterials(GameObject root)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Simple Lit");
            if (shader == null)
                return;

            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;

                foreach (var material in renderer.sharedMaterials)
                {
                    if (material == null)
                        continue;

                    material.shader = shader;
                    material.enableInstancing = true;
                }
            }
        }

        private static bool SetIfDifferent<T>(T current, T next, System.Action<T> assign)
        {
            if (Equals(current, next))
                return false;

            assign(next);
            return true;
        }
    }
}

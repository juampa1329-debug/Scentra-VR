using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public sealed class AssetImportManager : AssetPostprocessor
    {
        private const string GeneratedModelRoot = "Assets/_Project/Art/Models/Generated/Optimized";
        private static readonly HashSet<string> PendingModelPaths = new(StringComparer.OrdinalIgnoreCase);

        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            QueueGeneratedModels(importedAssets);
            QueueGeneratedModels(movedAssets);

            if (PendingModelPaths.Count == 0)
                return;

            EditorApplication.delayCall -= ProcessPendingImports;
            EditorApplication.delayCall += ProcessPendingImports;
        }

        [MenuItem("Scentra/Asset Pipeline/Blender To Unity XR/Generate XR Prefab From Selected Model")]
        public static void GenerateFromSelectedModel()
        {
            var modelPath = AssetDatabase.GetAssetPath(Selection.activeObject);
            if (!IsModelAsset(modelPath))
            {
                Debug.LogWarning("Select an imported FBX or GLB model asset.");
                return;
            }

            QuestOptimizationConfigurator.ConfigureQuestPhysicsSettings();
            XRPrefabGenerator.GeneratePrefabForModel(modelPath);
        }

        [MenuItem("Scentra/Asset Pipeline/Blender To Unity XR/Process All Generated Models")]
        public static void ProcessAllGeneratedModels()
        {
            QuestOptimizationConfigurator.ConfigureQuestPhysicsSettings();
            var guids = AssetDatabase.FindAssets("t:Model", new[] { GeneratedModelRoot });
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (IsGeneratedModel(path))
                    XRPrefabGenerator.GeneratePrefabForModel(path);
            }
        }

        private static void ProcessPendingImports()
        {
            QuestOptimizationConfigurator.ConfigureQuestPhysicsSettings();
            foreach (var path in PendingModelPaths)
            {
                try
                {
                    XRPrefabGenerator.GeneratePrefabForModel(path);
                }
                catch (Exception exception)
                {
                    Debug.LogError($"Failed to generate XR prefab for {path}: {exception}");
                }
            }

            PendingModelPaths.Clear();
        }

        private static void QueueGeneratedModels(IEnumerable<string> paths)
        {
            foreach (var path in paths)
            {
                if (!IsGeneratedModel(path))
                    continue;

                PendingModelPaths.Add(path);
            }
        }

        private static bool IsGeneratedModel(string path)
        {
            return path.StartsWith(GeneratedModelRoot, StringComparison.OrdinalIgnoreCase) &&
                   !path.EndsWith("_preview.glb", StringComparison.OrdinalIgnoreCase) &&
                   IsModelAsset(path);
        }

        private static bool IsModelAsset(string path)
        {
            var extension = Path.GetExtension(path);
            return string.Equals(extension, ".fbx", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(extension, ".glb", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(extension, ".gltf", StringComparison.OrdinalIgnoreCase);
        }
    }
}

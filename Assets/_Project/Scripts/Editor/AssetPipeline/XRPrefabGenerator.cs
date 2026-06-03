using System.IO;
using Scentra.PanelesVR.AssetPipeline;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public static class XRPrefabGenerator
    {
        private const string PrefabRoot = "Assets/_Project/Prefabs/Generated/XR";

        public static string GeneratePrefabForModel(string modelPath)
        {
            var modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (modelAsset == null)
            {
                Debug.LogWarning($"Model asset not found: {modelPath}");
                return string.Empty;
            }

            QuestOptimizationConfigurator.ConfigureModelImport(modelPath);

            var assetName = Path.GetFileNameWithoutExtension(modelPath);
            var category = InferCategory(assetName);
            var assetId = ToAssetId(assetName);
            var root = new GameObject($"PF_{assetName}_XR");

            var modelInstance = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
            if (modelInstance == null)
                modelInstance = Object.Instantiate(modelAsset);

            modelInstance.name = $"{assetName}_Model";
            modelInstance.transform.SetParent(root.transform, false);

            ColliderGenerator.ConfigureColliders(root, modelInstance, category);
            QuestOptimizationConfigurator.ConfigureMaterials(root);
            XRInteractionConfigurator.Configure(root, assetId, category);
            SnapAnchorGenerator.Generate(root, category, assetId);
            AssetValidationSystem.ApplyManifest(root, assetId, category);

            Directory.CreateDirectory(PrefabRoot);
            var prefabPath = $"{PrefabRoot}/{root.name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);

            AssetValidationSystem.ValidateAndRegister(modelPath, prefabPath, assetId, category);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Generated Quest-ready XR prefab: {prefabPath}");
            return prefabPath;
        }

        private static QuestAssetCategory InferCategory(string assetName)
        {
            var lower = assetName.ToLowerInvariant();
            if (lower.Contains("support") || lower.Contains("mount") || lower.Contains("rail") || lower.Contains("rack"))
                return QuestAssetCategory.Mount;
            if (lower.Contains("roof"))
                return QuestAssetCategory.Mount;
            if (lower.Contains("inverter"))
                return QuestAssetCategory.Socket;
            if (lower.Contains("solar") || lower.Contains("panel") || lower.Contains("pv_"))
                return QuestAssetCategory.SolarPanel;
            if (lower.Contains("cable") || lower.Contains("wire") || lower.Contains("mc4"))
                return QuestAssetCategory.Cable;
            if (lower.Contains("terminal") || lower.Contains("socket") || lower.Contains("connector"))
                return QuestAssetCategory.Socket;
            if (lower.Contains("tool") || lower.Contains("drill") || lower.Contains("wrench"))
                return QuestAssetCategory.GrabbableTool;
            return QuestAssetCategory.StaticProp;
        }

        private static string ToAssetId(string assetName)
        {
            return assetName.Trim().ToLowerInvariant().Replace(' ', '_');
        }
    }
}

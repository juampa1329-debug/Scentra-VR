using System;
using System.IO;
using System.Linq;
using Scentra.PanelesVR.AssetPipeline;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public static class AssetValidationSystem
    {
        private const string RegistryPath = "Assets/_Project/ScriptableObjects/AssetPipeline/GeneratedXrAssetRegistry.asset";

        public static void ApplyManifest(GameObject root, string assetId, QuestAssetCategory category)
        {
            var component = root.GetComponent<QuestAssetManifestComponent>();
            if (component == null)
                component = root.AddComponent<QuestAssetManifestComponent>();

            var serialized = new SerializedObject(component);
            serialized.FindProperty("manifest.AssetId").stringValue = assetId;
            serialized.FindProperty("manifest.Category").enumValueIndex = (int)category;
            serialized.FindProperty("manifest.TriangleBudget").intValue = category == QuestAssetCategory.SolarPanel ? 12000 : 8000;
            serialized.FindProperty("manifest.MaterialBudget").intValue = category == QuestAssetCategory.SolarPanel ? 8 : 4;
            serialized.FindProperty("manifest.RequiresCollider").boolValue = true;
            serialized.FindProperty("manifest.RequiresLods").boolValue = true;
            serialized.FindProperty("manifest.QuestReady").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void ValidateAndRegister(string modelPath, string prefabPath, string assetId, QuestAssetCategory category)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
                return;

            var record = BuildRecord(prefab, modelPath, prefabPath, assetId, category);
            UpsertRegistry(record);
            WriteValidationReport(record, prefabPath);
        }

        private static GeneratedXrAssetRecord BuildRecord(GameObject prefab, string modelPath, string prefabPath, string assetId, QuestAssetCategory category)
        {
            var renderers = prefab.GetComponentsInChildren<Renderer>(true);
            var materials = renderers.SelectMany(renderer => renderer.sharedMaterials).Where(material => material != null).Distinct().Count();
            var colliders = prefab.GetComponentsInChildren<Collider>(true).Length;
            var rigidbodies = prefab.GetComponentsInChildren<Rigidbody>(true).Length;

            return new GeneratedXrAssetRecord
            {
                AssetId = assetId,
                ModelPath = modelPath,
                PrefabPath = prefabPath,
                Category = category,
                QuestReady = colliders > 0 && rigidbodies > 0 && prefab.GetComponent<Scentra.PanelesVR.Interactions.QuestReadyGrabInteractable>() != null,
                RendererCount = renderers.Length,
                MaterialCount = materials,
                ColliderCount = colliders,
                RigidbodyCount = rigidbodies,
                TriangleCount = EstimateTriangles(prefab),
                GeneratedAtUtc = DateTime.UtcNow.ToString("O")
            };
        }

        private static void UpsertRegistry(GeneratedXrAssetRecord record)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(RegistryPath)!);
            var registry = AssetDatabase.LoadAssetAtPath<GeneratedXrAssetRegistry>(RegistryPath);
            if (registry == null)
            {
                registry = ScriptableObject.CreateInstance<GeneratedXrAssetRegistry>();
                AssetDatabase.CreateAsset(registry, RegistryPath);
            }

            registry.Upsert(record);
            EditorUtility.SetDirty(registry);
        }

        private static void WriteValidationReport(GeneratedXrAssetRecord record, string prefabPath)
        {
            var reportPath = Path.ChangeExtension(prefabPath, ".xr_validation.json");
            var json = JsonUtility.ToJson(record, true);
            File.WriteAllText(reportPath, json);
            AssetDatabase.ImportAsset(reportPath);
        }

        private static int EstimateTriangles(GameObject prefab)
        {
            var total = 0;
            foreach (var filter in prefab.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = filter.sharedMesh;
                if (mesh != null)
                    total += mesh.triangles.Length / 3;
            }

            foreach (var skinned in prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mesh = skinned.sharedMesh;
                if (mesh != null)
                    total += mesh.triangles.Length / 3;
            }

            return total;
        }
    }
}

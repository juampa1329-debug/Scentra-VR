using System.IO;
using Scentra.PanelesVR.AssetPipeline;
using Scentra.PanelesVR.Interactions;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public static class QuestXrPrefabFactory
    {
        [MenuItem("Scentra/Asset Pipeline/Create XR Grabbable Prefab From Selection")]
        public static void CreateGrabbablePrefabFromSelection()
        {
            CreatePrefabFromSelection(QuestAssetCategory.GrabbableTool, true);
        }

        [MenuItem("Scentra/Asset Pipeline/Create Static Quest Prefab From Selection")]
        public static void CreateStaticPrefabFromSelection()
        {
            CreatePrefabFromSelection(QuestAssetCategory.StaticProp, false);
        }

        private static void CreatePrefabFromSelection(QuestAssetCategory category, bool grabbable)
        {
            if (Selection.activeObject is not GameObject selected)
            {
                Debug.LogWarning("Select a model or scene GameObject first.");
                return;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(selected);
            if (instance == null)
                instance = Object.Instantiate(selected);

            instance.name = $"PF_{selected.name}_{category}";
            instance.AddComponent<QuestAssetManifestComponent>();

            var trainingObject = instance.GetComponent<TrainingObject>();
            if (trainingObject == null)
                trainingObject = instance.AddComponent<TrainingObject>();

            QuestColliderUtility.EnsureBoxCollider(instance);
            QuestLodUtility.EnsureLodGroup(instance);

            if (grabbable)
            {
                if (instance.GetComponent<Rigidbody>() == null)
                    instance.AddComponent<Rigidbody>();

                if (instance.GetComponent<QuestReadyGrabInteractable>() == null)
                    instance.AddComponent<QuestReadyGrabInteractable>();
            }

            var folder = ResolvePrefabFolder(category);
            Directory.CreateDirectory(folder);
            var path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{instance.name}.prefab");
            PrefabUtility.SaveAsPrefabAsset(instance, path);
            Object.DestroyImmediate(instance);
            AssetDatabase.SaveAssets();
            Debug.Log($"Created Quest XR prefab: {path}");
        }

        private static string ResolvePrefabFolder(QuestAssetCategory category)
        {
            return category switch
            {
                QuestAssetCategory.GrabbableTool => "Assets/_Project/Prefabs/Training/Tools",
                QuestAssetCategory.SolarPanel => "Assets/_Project/Prefabs/Training/SolarPanels",
                QuestAssetCategory.Mount => "Assets/_Project/Prefabs/Training/Mounts",
                QuestAssetCategory.Cable => "Assets/_Project/Prefabs/Training/Cables",
                QuestAssetCategory.Socket => "Assets/_Project/Prefabs/Training/Inverters",
                _ => "Assets/_Project/Prefabs/Environment/Workshop"
            };
        }
    }
}

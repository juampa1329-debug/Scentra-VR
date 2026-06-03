using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public static class QuestAssetPipelineValidator
    {
        [MenuItem("Scentra/Asset Pipeline/Validate Selected Quest Asset")]
        public static void ValidateSelectedQuestAsset()
        {
            if (Selection.activeGameObject == null)
            {
                Debug.LogWarning("Select a prefab or scene GameObject to validate.");
                return;
            }

            var target = Selection.activeGameObject;
            var renderers = target.GetComponentsInChildren<Renderer>();
            var materialCount = renderers.SelectMany(renderer => renderer.sharedMaterials).Where(material => material != null).Distinct().Count();
            var hasCollider = target.GetComponentsInChildren<Collider>().Length > 0;
            var hasLod = target.GetComponentInChildren<LODGroup>() != null;

            Debug.Log(
                $"Quest Asset Validation: {target.name}\n" +
                $"Renderers: {renderers.Length}\n" +
                $"Materials: {materialCount}\n" +
                $"Has Collider: {hasCollider}\n" +
                $"Has LODGroup: {hasLod}");
        }
    }
}

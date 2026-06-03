using Scentra.PanelesVR.AssetPipeline;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public static class ColliderGenerator
    {
        public static void ConfigureColliders(GameObject root, GameObject modelInstance, QuestAssetCategory category)
        {
            var importedColliderMesh = FindImportedColliderMesh(modelInstance);
            RemoveImportedColliderRenderers(modelInstance);

            if (importedColliderMesh != null)
            {
                var meshCollider = root.GetComponent<MeshCollider>();
                if (meshCollider == null)
                    meshCollider = root.AddComponent<MeshCollider>();

                meshCollider.sharedMesh = importedColliderMesh.sharedMesh;
                meshCollider.convex = true;
                meshCollider.isTrigger = false;
                return;
            }

            var bounds = CalculateRendererBounds(modelInstance);
            var box = root.GetComponent<BoxCollider>();
            if (box == null)
                box = root.AddComponent<BoxCollider>();

            box.center = root.transform.InverseTransformPoint(bounds.center);
            box.size = bounds.size;
            box.isTrigger = false;

            if (category == QuestAssetCategory.SolarPanel)
            {
                box.size = new Vector3(box.size.x, Mathf.Max(box.size.y, 0.05f), box.size.z);
            }
        }

        private static MeshFilter FindImportedColliderMesh(GameObject modelInstance)
        {
            foreach (var filter in modelInstance.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh != null && filter.name.ToLowerInvariant().Contains("collider"))
                    return filter;
            }

            return null;
        }

        private static void RemoveImportedColliderRenderers(GameObject modelInstance)
        {
            var renderers = modelInstance.GetComponentsInChildren<Renderer>(true);
            foreach (var renderer in renderers)
            {
                if (!renderer.name.ToLowerInvariant().Contains("collider"))
                    continue;

                renderer.enabled = false;
            }
        }

        private static Bounds CalculateRendererBounds(GameObject target)
        {
            var renderers = target.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return new Bounds(target.transform.position, Vector3.one * 0.25f);

            var bounds = renderers[0].bounds;
            for (var i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            return bounds;
        }
    }
}

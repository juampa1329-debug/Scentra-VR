using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public static class QuestLodUtility
    {
        public static void EnsureLodGroup(GameObject target)
        {
            var renderers = target.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return;

            var lodGroup = target.GetComponent<LODGroup>();
            if (lodGroup == null)
                lodGroup = target.AddComponent<LODGroup>();

            lodGroup.SetLODs(new[]
            {
                new LOD(0.6f, renderers),
                new LOD(0.25f, renderers)
            });
            lodGroup.RecalculateBounds();
        }
    }
}

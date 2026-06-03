using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public static class QuestColliderUtility
    {
        public static BoxCollider EnsureBoxCollider(GameObject target)
        {
            var collider = target.GetComponent<BoxCollider>();
            if (collider == null)
                collider = target.AddComponent<BoxCollider>();

            var bounds = CalculateRendererBounds(target);
            collider.center = target.transform.InverseTransformPoint(bounds.center);
            collider.size = bounds.size;
            return collider;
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

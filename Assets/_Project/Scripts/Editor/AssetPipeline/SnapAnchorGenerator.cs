using Scentra.PanelesVR.AssetPipeline;
using Scentra.PanelesVR.Interactions;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public static class SnapAnchorGenerator
    {
        public static void Generate(GameObject root, QuestAssetCategory category, string assetId)
        {
            var bounds = CalculateRendererBounds(root);
            var anchorsRoot = new GameObject("SnapAnchors");
            anchorsRoot.transform.SetParent(root.transform, false);

            CreateAnchor(anchorsRoot.transform, $"{assetId}_center", assetId, root.transform.InverseTransformPoint(bounds.center), Quaternion.identity);
            ConvertImportedSnapAnchors(root, anchorsRoot.transform);

            if (category == QuestAssetCategory.SolarPanel)
            {
                CreateAnchor(anchorsRoot.transform, $"{assetId}_top_mount", assetId, root.transform.InverseTransformPoint(bounds.center + Vector3.forward * bounds.extents.z), Quaternion.identity);
                CreateAnchor(anchorsRoot.transform, $"{assetId}_bottom_mount", assetId, root.transform.InverseTransformPoint(bounds.center - Vector3.forward * bounds.extents.z), Quaternion.identity);
                CreateAnchor(anchorsRoot.transform, $"{assetId}_dc_connector", assetId, root.transform.InverseTransformPoint(bounds.center + Vector3.right * bounds.extents.x), Quaternion.identity);
            }
        }

        private static void ConvertImportedSnapAnchors(GameObject root, Transform anchorsRoot)
        {
            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
            {
                if (!transform.name.StartsWith("SNAP_"))
                    continue;

                var snapName = transform.name.Substring("SNAP_".Length).ToLowerInvariant();
                var acceptedObjectId = snapName.Contains("panel_slot") ? "xr_solarpanel_blender" : root.name.ToLowerInvariant();
                CreateAnchor(anchorsRoot, snapName, acceptedObjectId, anchorsRoot.InverseTransformPoint(transform.position), transform.localRotation);
            }
        }

        private static void CreateAnchor(Transform parent, string snapPointId, string acceptedObjectId, Vector3 localPosition, Quaternion localRotation)
        {
            var anchor = new GameObject($"SP_{snapPointId}");
            anchor.transform.SetParent(parent, false);
            anchor.transform.localPosition = localPosition;
            anchor.transform.localRotation = localRotation;

            var snapPoint = anchor.AddComponent<SnapPoint>();
            var serialized = new SerializedObject(snapPoint);
            serialized.FindProperty("snapPointId").stringValue = snapPointId;
            serialized.FindProperty("acceptedObjectId").stringValue = acceptedObjectId;
            serialized.ApplyModifiedPropertiesWithoutUndo();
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

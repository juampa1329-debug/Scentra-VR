using UnityEngine;

namespace Scentra.PanelesVR.Scenario
{
    public enum TrainingMarkerShape
    {
        Cube,
        Sphere
    }

    [ExecuteAlways]
    public sealed class TrainingMarkerVisual : MonoBehaviour
    {
        [SerializeField] private bool visibleInPlayMode;
        [SerializeField] private bool visibleInEditor;
        [SerializeField] private bool drawEditorGizmo = true;
        [SerializeField] private TrainingMarkerShape shape = TrainingMarkerShape.Cube;
        [SerializeField] private Color markerColor = new(0.2f, 0.6f, 1f, 0.25f);
        [SerializeField] private Vector3 gizmoSize = Vector3.one;
        [SerializeField] private string markerLabel;

        public void Configure(Color color, Vector3 size, TrainingMarkerShape markerShape, string label, bool showInEditor, bool showInPlayMode)
        {
            markerColor = color;
            gizmoSize = size;
            shape = markerShape;
            markerLabel = label;
            visibleInEditor = showInEditor;
            visibleInPlayMode = showInPlayMode;
            ApplyRendererVisibility();
        }

        private void Awake()
        {
            ApplyRendererVisibility();
        }

        private void OnValidate()
        {
            ApplyRendererVisibility();
        }

        private void ApplyRendererVisibility()
        {
            var visible = Application.isPlaying ? visibleInPlayMode : visibleInEditor;
            foreach (var renderer in GetComponentsInChildren<Renderer>(true))
                renderer.enabled = visible;
        }

        private void OnDrawGizmos()
        {
            if (!drawEditorGizmo)
                return;

            Gizmos.color = markerColor;
            Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);

            if (shape == TrainingMarkerShape.Sphere)
                Gizmos.DrawWireSphere(Vector3.zero, Mathf.Max(gizmoSize.x, gizmoSize.y, gizmoSize.z) * 0.5f);
            else
                Gizmos.DrawWireCube(Vector3.zero, gizmoSize);

#if UNITY_EDITOR
            if (!string.IsNullOrWhiteSpace(markerLabel))
            {
                var style = new GUIStyle(UnityEditor.EditorStyles.boldLabel)
                {
                    normal = { textColor = new Color(markerColor.r, markerColor.g, markerColor.b, 0.9f) }
                };
                UnityEditor.Handles.Label(transform.position + Vector3.up * 0.18f, markerLabel, style);
            }
#endif
        }
    }
}

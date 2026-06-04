using UnityEngine;

namespace Scentra.PanelesVR.AssetPipeline
{
    public sealed class QuestAssetManifestComponent : MonoBehaviour
    {
        [SerializeField] private QuestAssetManifest manifest = new();

        public QuestAssetManifest Manifest => manifest;
    }
}

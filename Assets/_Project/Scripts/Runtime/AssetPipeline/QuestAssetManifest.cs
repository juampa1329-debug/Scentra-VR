using System;
namespace Scentra.PanelesVR.AssetPipeline
{
    [Serializable]
    public sealed class QuestAssetManifest
    {
        public string AssetId;
        public QuestAssetCategory Category;
        public int TriangleBudget = 10000;
        public int MaterialBudget = 4;
        public bool RequiresCollider = true;
        public bool RequiresLods = true;
        public bool QuestReady;
    }
}

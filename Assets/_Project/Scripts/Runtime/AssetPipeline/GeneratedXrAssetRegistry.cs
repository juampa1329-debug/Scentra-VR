using System;
using System.Collections.Generic;
using UnityEngine;

namespace Scentra.PanelesVR.AssetPipeline
{
    [CreateAssetMenu(menuName = "Scentra/Asset Pipeline/Generated XR Asset Registry")]
    public sealed class GeneratedXrAssetRegistry : ScriptableObject
    {
        [SerializeField] private List<GeneratedXrAssetRecord> assets = new();

        public IReadOnlyList<GeneratedXrAssetRecord> Assets => assets;

        public void Upsert(GeneratedXrAssetRecord record)
        {
            var index = assets.FindIndex(item => item.AssetId == record.AssetId);
            if (index >= 0)
                assets[index] = record;
            else
                assets.Add(record);
        }
    }

    [Serializable]
    public sealed class GeneratedXrAssetRecord
    {
        public string AssetId;
        public string ModelPath;
        public string PrefabPath;
        public QuestAssetCategory Category;
        public bool QuestReady;
        public int RendererCount;
        public int MaterialCount;
        public int ColliderCount;
        public int RigidbodyCount;
        public int TriangleCount;
        public string GeneratedAtUtc;
    }
}

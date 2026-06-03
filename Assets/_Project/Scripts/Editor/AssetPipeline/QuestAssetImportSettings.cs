using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    [CreateAssetMenu(menuName = "Scentra/Asset Pipeline/Quest Asset Import Settings")]
    public sealed class QuestAssetImportSettings : ScriptableObject
    {
        public int MaxTextureSize = 1024;
        public int AndroidMaxTextureSize = 1024;
        public int TextureCompressionQuality = 70;
        public bool GenerateMipMaps = true;
        public bool EnableTextureStreaming = true;
        public ModelImporterMeshCompression MeshCompression = ModelImporterMeshCompression.Medium;
        public bool OptimizeMesh = true;
        public bool ImportMaterials = true;
        public bool ImportCameras = false;
        public bool ImportLights = false;
        public bool KeepMeshesReadable = false;
    }
}

using UnityEditor;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public sealed class QuestAssetPostprocessor : AssetPostprocessor
    {
        private const string ProjectArtRoot = "Assets/_Project/Art";

        private void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(ProjectArtRoot))
                return;

            var importer = (ModelImporter)assetImporter;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importVisibility = false;
            importer.importBlendShapes = false;
            importer.importConstraints = false;
            importer.isReadable = false;
            importer.meshCompression = ModelImporterMeshCompression.Medium;
            importer.optimizeMeshPolygons = true;
            importer.optimizeMeshVertices = true;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.animationType = ModelImporterAnimationType.None;
        }

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ProjectArtRoot))
                return;

            var importer = (TextureImporter)assetImporter;
            importer.mipmapEnabled = true;
            importer.streamingMipmaps = true;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.crunchedCompression = true;
            importer.compressionQuality = 70;

            var androidSettings = new TextureImporterPlatformSettings
            {
                name = "Android",
                overridden = true,
                maxTextureSize = 1024,
                format = TextureImporterFormat.ASTC_6x6,
                compressionQuality = 70
            };

            importer.SetPlatformTextureSettings(androidSettings);
        }
    }
}

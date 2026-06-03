using System.IO;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public static class QuestMaterialOptimizer
    {
        [MenuItem("Scentra/Asset Pipeline/Optimize Selected Materials For Quest")]
        public static void OptimizeSelectedMaterials()
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Simple Lit");

            foreach (var obj in Selection.objects)
            {
                if (obj is not Material material)
                    continue;

                if (shader != null)
                    material.shader = shader;

                material.enableInstancing = true;
                material.SetFloat("_Smoothness", 0.25f);
                EditorUtility.SetDirty(material);
            }

            AssetDatabase.SaveAssets();
        }

        [MenuItem("Scentra/Asset Pipeline/Create Quest Default Materials")]
        public static void CreateQuestDefaultMaterials()
        {
            const string folder = "Assets/_Project/Art/Materials";
            Directory.CreateDirectory(folder);

            CreateMaterial($"{folder}/MAT_Quest_IndustrialGrey.mat", new Color(0.45f, 0.47f, 0.46f));
            CreateMaterial($"{folder}/MAT_Quest_SafetyYellow.mat", new Color(1f, 0.74f, 0.08f));
            CreateMaterial($"{folder}/MAT_Quest_CablePositive.mat", new Color(0.85f, 0.05f, 0.04f));
            CreateMaterial($"{folder}/MAT_Quest_CableNegative.mat", new Color(0.05f, 0.05f, 0.06f));
            AssetDatabase.SaveAssets();
        }

        private static void CreateMaterial(string path, Color color)
        {
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null)
                return;

            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Simple Lit");
            var material = new Material(shader)
            {
                name = Path.GetFileNameWithoutExtension(path),
                color = color,
                enableInstancing = true
            };

            AssetDatabase.CreateAsset(material, path);
        }
    }
}

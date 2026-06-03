using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Scentra.PanelesVR.EditorTools.Configuration
{
    public static class QuestProjectConfigurator
    {
        private const string UrpAssetPath = "Assets/_Project/Settings/Rendering/URP_Quest.asset";

        [MenuItem("Scentra/Project Setup/Configure Quest XR Project")]
        public static void ConfigureQuestXrProject()
        {
            ConfigurePlayerSettings();
            ConfigureQualitySettings();
            ConfigureUrp();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void ConfigurePlayerSettings()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            PlayerSettings.companyName = "Scentra";
            PlayerSettings.productName = "Instalacion de Paneles VR";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.scentra.instalacionpanelesvr");
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.MTRendering = true;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan });
        }

        private static void ConfigureQualitySettings()
        {
            QualitySettings.pixelLightCount = 0;
            QualitySettings.shadows = UnityEngine.ShadowQuality.Disable;
            QualitySettings.shadowResolution = UnityEngine.ShadowResolution.Low;
            QualitySettings.shadowDistance = 15f;
            QualitySettings.antiAliasing = 2;
            QualitySettings.vSyncCount = 0;
            QualitySettings.lodBias = 0.7f;
            QualitySettings.maximumLODLevel = 0;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
            QualitySettings.realtimeReflectionProbes = false;
            QualitySettings.softParticles = false;
            QualitySettings.skinWeights = SkinWeights.TwoBones;
        }

        private static void ConfigureUrp()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(UrpAssetPath));

            var urpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpAssetPath);
            if (urpAsset == null)
            {
                urpAsset = UniversalRenderPipelineAsset.Create();
                urpAsset.name = "URP_Quest";
                AssetDatabase.CreateAsset(urpAsset, UrpAssetPath);
            }

            var serialized = new SerializedObject(urpAsset);
            SetBool(serialized, "m_SupportsHDR", false);
            SetBool(serialized, "m_RequireDepthTexture", false);
            SetBool(serialized, "m_RequireOpaqueTexture", false);
            SetInt(serialized, "m_MSAA", 2);
            SetFloat(serialized, "m_RenderScale", 1f);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            GraphicsSettings.defaultRenderPipeline = urpAsset;
            QualitySettings.renderPipeline = urpAsset;
            EditorUtility.SetDirty(urpAsset);
        }

        private static void SetBool(SerializedObject serialized, string propertyName, bool value)
        {
            var property = serialized.FindProperty(propertyName);
            if (property != null)
                property.boolValue = value;
        }

        private static void SetInt(SerializedObject serialized, string propertyName, int value)
        {
            var property = serialized.FindProperty(propertyName);
            if (property != null)
                property.intValue = value;
        }

        private static void SetFloat(SerializedObject serialized, string propertyName, float value)
        {
            var property = serialized.FindProperty(propertyName);
            if (property != null)
                property.floatValue = value;
        }
    }
}

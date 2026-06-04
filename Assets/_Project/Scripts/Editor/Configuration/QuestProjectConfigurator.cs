using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEngine.XR.OpenXR.Features.Interactions;
using UnityEngine.XR.OpenXR.Features.MetaQuestSupport;

namespace Scentra.PanelesVR.EditorTools.Configuration
{
    public static class QuestProjectConfigurator
    {
        private const string UrpAssetPath = "Assets/_Project/Settings/Rendering/URP_Quest.asset";
        private const string UrpRendererAssetPath = "Assets/_Project/Settings/Rendering/URP_Quest_Renderer.asset";
        private const string ScenePath = "Assets/_Project/Scenes/Training/SCN_InstalacionPanelesVR_MVP.unity";
        private const string XrRootPath = "Assets/XR";
        private const string PerBuildTargetSettingsPath = "Assets/XR/XRGeneralSettingsPerBuildTarget.asset";
        private const string AndroidManagerPath = "Assets/XR/AndroidXRManagerSettings.asset";
        private const string StandaloneManagerPath = "Assets/XR/StandaloneXRManagerSettings.asset";
        private const string ReadinessReportPath = "Assets/_Project/Docs/QA/QuestImmersiveReadinessReport.md";

        [MenuItem("Scentra/Project Setup/Configure Quest XR Project")]
        public static void ConfigureQuestXrProject()
        {
            ConfigureUrp();
            ConfigurePlayerSettings();
            ConfigureXrManagement();
            ConfigureOpenXrFeatures();
            ConfigureQualitySettings();
            ConfigureBuildScenes();
            ConfigureQuestSceneGuards();
            WriteReadinessReport();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        [MenuItem("Scentra/Project Setup/Switch Active Build Target To Android")]
        public static void SwitchActiveBuildTargetToAndroid()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }

        private static void ConfigurePlayerSettings()
        {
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

        private static void ConfigureXrManagement()
        {
            Directory.CreateDirectory(XrRootPath);

            var buildTargetSettings = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(PerBuildTargetSettingsPath);
            if (buildTargetSettings == null)
            {
                buildTargetSettings = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(buildTargetSettings, PerBuildTargetSettingsPath);
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, buildTargetSettings, true);
            }
            else
            {
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, buildTargetSettings, true);
            }

            EnsureXrSettings(buildTargetSettings, BuildTargetGroup.Android, "Android XR General Settings", AndroidManagerPath);
            EnsureXrSettings(buildTargetSettings, BuildTargetGroup.Standalone, "Standalone XR General Settings", StandaloneManagerPath);

            EditorUtility.SetDirty(buildTargetSettings);
        }

        private static void EnsureXrSettings(XRGeneralSettingsPerBuildTarget buildTargetSettings, BuildTargetGroup targetGroup, string settingsName, string managerPath)
        {
            var generalSettings = buildTargetSettings.SettingsForBuildTarget(targetGroup);
            if (generalSettings == null)
            {
                generalSettings = ScriptableObject.CreateInstance<XRGeneralSettings>();
                generalSettings.name = settingsName;
                AssetDatabase.AddObjectToAsset(generalSettings, buildTargetSettings);
                buildTargetSettings.SetSettingsForBuildTarget(targetGroup, generalSettings);
            }

            generalSettings.InitManagerOnStart = true;

            var managerSettings = generalSettings.AssignedSettings;
            if (managerSettings == null)
            {
                managerSettings = AssetDatabase.LoadAssetAtPath<XRManagerSettings>(managerPath);
                if (managerSettings == null)
                {
                    managerSettings = ScriptableObject.CreateInstance<XRManagerSettings>();
                    managerSettings.name = targetGroup == BuildTargetGroup.Android
                        ? "Android XR Manager Settings"
                        : "Standalone XR Manager Settings";
                    AssetDatabase.CreateAsset(managerSettings, managerPath);
                }

                generalSettings.AssignedSettings = managerSettings;
            }

            XRPackageMetadataStore.AssignLoader(
                managerSettings,
                "UnityEngine.XR.OpenXR.OpenXRLoader",
                targetGroup);

            EditorUtility.SetDirty(generalSettings);
            EditorUtility.SetDirty(managerSettings);
        }

        private static void ConfigureOpenXrFeatures()
        {
            EnableFeature<MetaQuestFeature>(BuildTargetGroup.Android, true);
            EnableFeature<MetaQuestTouchPlusControllerProfile>(BuildTargetGroup.Android, true);
            EnableFeature<OculusTouchControllerProfile>(BuildTargetGroup.Android, true);
            EnableFeature<FoveatedRenderingFeature>(BuildTargetGroup.Android, true);

            EnableFeature<MetaQuestTouchPlusControllerProfile>(BuildTargetGroup.Standalone, true);
            EnableFeature<OculusTouchControllerProfile>(BuildTargetGroup.Standalone, true);

            SetFeatureById(BuildTargetGroup.Android, "com.unity.openxr.features.runtimedebugger", false);
            SetFeatureById(BuildTargetGroup.Android, "com.unity.openxr.feature.mockruntime", false);
            SetFeatureById(BuildTargetGroup.Standalone, "com.unity.openxr.features.runtimedebugger", false);
            SetFeatureById(BuildTargetGroup.Standalone, "com.unity.openxr.feature.mockruntime", false);
        }

        private static void EnableFeature<TFeature>(BuildTargetGroup targetGroup, bool enabled)
            where TFeature : OpenXRFeature
        {
            var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(targetGroup);
            var feature = settings != null ? settings.GetFeature<TFeature>() : null;
            if (feature == null)
                return;

            SetFeatureEnabled(feature, enabled);
            EditorUtility.SetDirty(settings);
        }

        private static void SetFeatureById(BuildTargetGroup targetGroup, string featureId, bool enabled)
        {
            var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(targetGroup);
            if (settings == null)
                return;

            foreach (var feature in settings.GetFeatures())
            {
                var serialized = new SerializedObject(feature);
                var idProperty = serialized.FindProperty("featureIdInternal");
                if (idProperty == null || idProperty.stringValue != featureId)
                    continue;

                SetFeatureEnabled(feature, enabled);
                EditorUtility.SetDirty(settings);
                return;
            }
        }

        private static void SetFeatureEnabled(OpenXRFeature feature, bool enabled)
        {
            feature.enabled = enabled;

            var serialized = new SerializedObject(feature);
            var property = serialized.FindProperty("m_enabled");
            if (property != null)
                property.boolValue = enabled;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(feature);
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

            var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(UrpRendererAssetPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                rendererData.name = "URP_Quest_Renderer";
                AssetDatabase.CreateAsset(rendererData, UrpRendererAssetPath);
            }

            var serialized = new SerializedObject(urpAsset);
            var rendererDataProperty = serialized.FindProperty("m_RendererData");
            if (rendererDataProperty != null)
                rendererDataProperty.objectReferenceValue = rendererData;

            var rendererDataListProperty = serialized.FindProperty("m_RendererDataList");
            if (rendererDataListProperty != null)
            {
                if (rendererDataListProperty.arraySize == 0)
                    rendererDataListProperty.arraySize = 1;

                rendererDataListProperty.GetArrayElementAtIndex(0).objectReferenceValue = rendererData;
            }

            SetInt(serialized, "m_DefaultRendererIndex", 0);
            SetBool(serialized, "m_SupportsHDR", false);
            SetBool(serialized, "m_RequireDepthTexture", false);
            SetBool(serialized, "m_RequireOpaqueTexture", false);
            SetInt(serialized, "m_MSAA", 2);
            SetFloat(serialized, "m_RenderScale", 1f);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            GraphicsSettings.defaultRenderPipeline = urpAsset;
            QualitySettings.renderPipeline = urpAsset;
            EditorUtility.SetDirty(rendererData);
            EditorUtility.SetDirty(urpAsset);
        }

        private static void ConfigureBuildScenes()
        {
            if (!File.Exists(ScenePath))
                return;

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
        }

        private static void ConfigureQuestSceneGuards()
        {
            if (!File.Exists(ScenePath))
                return;

            var currentScenePath = SceneManager.GetActiveScene().path;
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name == "XR Interaction Simulator")
                    MarkEditorOnly(root);
            }

            EnsureSingleRuntimeCamera(scene);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            if (!string.IsNullOrWhiteSpace(currentScenePath) && currentScenePath != ScenePath && File.Exists(currentScenePath))
                EditorSceneManager.OpenScene(currentScenePath, OpenSceneMode.Single);
        }

        private static void MarkEditorOnly(GameObject target)
        {
            target.tag = "EditorOnly";
            target.SetActive(false);
            EditorUtility.SetDirty(target);
            foreach (Transform child in target.transform)
                MarkEditorOnly(child.gameObject);
        }

        private static void EnsureSingleRuntimeCamera(Scene scene)
        {
            foreach (var camera in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (camera.gameObject.scene != scene)
                    continue;

                var isXrCamera = camera.GetComponentInParent<Unity.XR.CoreUtils.XROrigin>() != null;
                if (isXrCamera)
                {
                    camera.tag = "MainCamera";
                    camera.enabled = true;
                    EditorUtility.SetDirty(camera);
                    continue;
                }

                if (camera.gameObject.CompareTag("MainCamera"))
                    camera.gameObject.tag = "Untagged";
                camera.enabled = false;
                EditorUtility.SetDirty(camera);
            }
        }

        private static void WriteReadinessReport()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ReadinessReportPath));
            var builder = new StringBuilder();
            builder.AppendLine("# Quest Immersive Readiness Report");
            builder.AppendLine();
            builder.AppendLine("| Check | Status |");
            builder.AppendLine("| --- | --- |");
            AppendCheck(builder, "Build target", EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android ? "Android active" : $"Active target: {EditorUserBuildSettings.activeBuildTarget}");
            AppendCheck(builder, "Android scene", EditorBuildSettings.scenes.Any(scene => scene.path == ScenePath && scene.enabled) ? "SCN_InstalacionPanelesVR_MVP included" : "missing");
            AppendXrCheck(builder, BuildTargetGroup.Android);
            AppendXrCheck(builder, BuildTargetGroup.Standalone);
            AppendFeatureCheck<MetaQuestFeature>(builder, BuildTargetGroup.Android, "Android Meta Quest Support");
            AppendFeatureCheck<MetaQuestTouchPlusControllerProfile>(builder, BuildTargetGroup.Android, "Android Quest Touch Plus");
            AppendFeatureCheck<OculusTouchControllerProfile>(builder, BuildTargetGroup.Android, "Android Oculus Touch");
            AppendFeatureCheck<MetaQuestTouchPlusControllerProfile>(builder, BuildTargetGroup.Standalone, "Standalone Quest Touch Plus");
            builder.AppendLine();
            builder.AppendLine("The XR Interaction Simulator is disabled by default and tagged EditorOnly, so it remains available for desktop QA but is excluded from Quest builds.");

            File.WriteAllText(ReadinessReportPath, builder.ToString(), Encoding.UTF8);
            AssetDatabase.ImportAsset(ReadinessReportPath);
        }

        private static void AppendXrCheck(StringBuilder builder, BuildTargetGroup targetGroup)
        {
            var generalSettings = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(targetGroup);
            var manager = generalSettings != null ? generalSettings.AssignedSettings : null;
            var hasOpenXr = manager != null && manager.activeLoaders.Any(loader => loader != null && loader.GetType().FullName == "UnityEngine.XR.OpenXR.OpenXRLoader");
            var status = generalSettings != null && generalSettings.InitManagerOnStart && hasOpenXr
                ? "OpenXR loader active, init on start"
                : "missing OpenXR loader or init";
            AppendCheck(builder, $"{targetGroup} XR Management", status);
        }

        private static void AppendFeatureCheck<TFeature>(StringBuilder builder, BuildTargetGroup targetGroup, string label)
            where TFeature : OpenXRFeature
        {
            var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(targetGroup);
            var feature = settings != null ? settings.GetFeature<TFeature>() : null;
            AppendCheck(builder, label, feature != null && feature.enabled ? "enabled" : "disabled/missing");
        }

        private static void AppendCheck(StringBuilder builder, string check, string status)
        {
            builder.AppendLine($"| {check} | {status} |");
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

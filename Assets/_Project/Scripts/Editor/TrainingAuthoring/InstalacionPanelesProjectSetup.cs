using System.IO;
using Scentra.PanelesVR.Analytics;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.EditorTools.Configuration;
using Scentra.PanelesVR.Evaluation;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;
using Scentra.PanelesVR.Interactions;
using Scentra.PanelesVR.Logging;
using Scentra.PanelesVR.Procedure;
using Scentra.PanelesVR.Reports;
using Scentra.PanelesVR.XR;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEngine.XR.OpenXR.Features.Interactions;
using UnityEngine.XR.OpenXR.Features.MetaQuestSupport;

namespace Scentra.PanelesVR.EditorTools
{
    public static class InstalacionPanelesProjectSetup
    {
        private const string ScenePath = "Assets/_Project/Scenes/Training/SCN_InstalacionPanelesVR_MVP.unity";
        private const string XrOriginPrefabPath = "Assets/Samples/XR Interaction Toolkit/3.0.8/Starter Assets/Prefabs/XR Origin (XR Rig).prefab";

        [MenuItem("Scentra/Setup/Create MVP VR Scene")]
        public static void CreateMvpVrScene()
        {
            ConfigureProjectForQuest();
            CreateScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        public static void RunBatchSetup()
        {
            CreateMvpVrScene();
        }

        private static void ConfigureProjectForQuest()
        {
            QuestProjectConfigurator.ConfigureQuestXrProject();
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

            const string xrRootPath = "Assets/XR";
            const string perBuildTargetSettingsPath = "Assets/XR/XRGeneralSettingsPerBuildTarget.asset";

            var buildTargetSettings = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(perBuildTargetSettingsPath);
            if (buildTargetSettings == null)
            {
                if (!AssetDatabase.IsValidFolder(xrRootPath))
                    AssetDatabase.CreateFolder("Assets", "XR");

                buildTargetSettings = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(buildTargetSettings, perBuildTargetSettingsPath);
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, buildTargetSettings, true);
            }

            var generalSettings = buildTargetSettings.SettingsForBuildTarget(BuildTargetGroup.Android);
            if (generalSettings == null)
            {
                generalSettings = ScriptableObject.CreateInstance<XRGeneralSettings>();
                generalSettings.name = "Android XR General Settings";
                AssetDatabase.AddObjectToAsset(generalSettings, buildTargetSettings);
                buildTargetSettings.SetSettingsForBuildTarget(BuildTargetGroup.Android, generalSettings);
            }

            if (generalSettings.AssignedSettings == null)
            {
                var managerSettings = ScriptableObject.CreateInstance<XRManagerSettings>();
                managerSettings.name = "Android XR Manager Settings";
                AssetDatabase.CreateAsset(managerSettings, "Assets/XR/AndroidXRManagerSettings.asset");
                generalSettings.AssignedSettings = managerSettings;
            }

            XRPackageMetadataStore.AssignLoader(
                generalSettings.AssignedSettings,
                "UnityEngine.XR.OpenXR.OpenXRLoader",
                BuildTargetGroup.Android);

            var openXrSettings = OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);
            EnableOpenXrFeature<MetaQuestFeature>(openXrSettings);
            EnableOpenXrFeature<MetaQuestTouchPlusControllerProfile>(openXrSettings);
            EnableOpenXrFeature<OculusTouchControllerProfile>(openXrSettings);

            EditorUtility.SetDirty(buildTargetSettings);
            EditorUtility.SetDirty(generalSettings);
            EditorUtility.SetDirty(generalSettings.AssignedSettings);
        }

        private static void EnableOpenXrFeature<TFeature>(OpenXRSettings settings)
            where TFeature : OpenXRFeature
        {
            var feature = settings.GetFeature<TFeature>();
            if (feature == null)
                return;

            feature.enabled = true;
            EditorUtility.SetDirty(settings);
        }

        private static void CreateScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "SCN_InstalacionPanelesVR_MVP";

            CreateRuntimeRoot();
            CreateEnvironment();
            CreateXrOrigin();
            CreateGrabCube();

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
        }

        private static void CreateRuntimeRoot()
        {
            var runtimeRoot = new GameObject("SYS_TrainingSessionRuntime");
            runtimeRoot.AddComponent<SimulationClock>();
            runtimeRoot.AddComponent<TrainingSessionRuntime>();
            runtimeRoot.AddComponent<SimulationEventLogger>();
            runtimeRoot.AddComponent<AppBootstrapper>();
            runtimeRoot.AddComponent<XRInteractionLayerManager>();
            runtimeRoot.AddComponent<ProcedureManager>();
            runtimeRoot.AddComponent<AssessmentManager>();
            runtimeRoot.AddComponent<EvaluationManager>();
            runtimeRoot.AddComponent<FeedbackManager>();
            runtimeRoot.AddComponent<SessionLoggerManager>();
            runtimeRoot.AddComponent<AnalyticsManager>();
            runtimeRoot.AddComponent<ReportManager>();
            runtimeRoot.AddComponent<SimulationEvaluationMcpBridge>();
        }

        private static void CreateEnvironment()
        {
            var lightObject = new GameObject("Directional Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "ENV_TrainingFloor";
            floor.transform.localScale = new Vector3(4f, 1f, 4f);

            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"))
            {
                name = "MAT_TrainingFloor_Quest"
            };
            material.color = new Color(0.48f, 0.50f, 0.47f);
            floor.GetComponent<MeshRenderer>().sharedMaterial = material;
            AssetDatabase.CreateAsset(material, "Assets/_Project/Art/Materials/MAT_TrainingFloor_Quest.mat");
        }

        private static void CreateXrOrigin()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(XrOriginPrefabPath);
            if (prefab == null)
            {
                Debug.LogError($"XR Origin prefab not found at {XrOriginPrefabPath}");
                return;
            }

            var xrOrigin = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            xrOrigin.name = "XR Origin - Quest 3";
            xrOrigin.transform.position = Vector3.zero;
        }

        private static void CreateGrabCube()
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "INT_GrabCube_Test";
            cube.transform.position = new Vector3(0f, 1.15f, 1.25f);
            cube.transform.localScale = Vector3.one * 0.28f;

            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"))
            {
                name = "MAT_GrabCube_TrainingBlue"
            };
            material.color = new Color(0.05f, 0.42f, 0.78f);
            cube.GetComponent<MeshRenderer>().sharedMaterial = material;
            AssetDatabase.CreateAsset(material, "Assets/_Project/Art/Materials/MAT_GrabCube_TrainingBlue.mat");

            var rigidbody = cube.AddComponent<Rigidbody>();
            rigidbody.mass = 1f;
            rigidbody.useGravity = true;
            rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            cube.AddComponent<XRGrabInteractable>();

            var trainingObject = cube.AddComponent<TrainingObject>();
            var serializedObject = new SerializedObject(trainingObject);
            serializedObject.FindProperty("objectId").stringValue = "test_grab_cube_01";
            serializedObject.ApplyModifiedPropertiesWithoutUndo();

            cube.AddComponent<XRGrabEventBridge>();
        }
    }
}

using System;
using System.IO;
using Scentra.PanelesVR.Analytics;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Evaluation;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;
using Scentra.PanelesVR.Interactions;
using Scentra.PanelesVR.Logging;
using Scentra.PanelesVR.Procedure;
using Scentra.PanelesVR.Reports;
using Scentra.PanelesVR.XR.MCP;
using Scentra.PanelesVR.XR;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEngine.XR.OpenXR.Features.Interactions;
using UnityEngine.XR.OpenXR.Features.MetaQuestSupport;

namespace Scentra.PanelesVR.EditorTools.UnityXRMCP
{
    public static class UnityXrMcpBridge
    {
        private const string ProtocolVersion = "unity-xr-mcp.v1";
        private const string CommandDir = ".unity-xr-mcp/commands";
        private const string ResultDir = ".unity-xr-mcp/results";
        private const string XrOriginPrefabPath = "Assets/Samples/XR Interaction Toolkit/3.0.8/Starter Assets/Prefabs/XR Origin (XR Rig).prefab";

        [MenuItem("Scentra/Unity XR MCP/Process Pending Commands")]
        public static void ProcessPendingCommands()
        {
            Directory.CreateDirectory(CommandDir);
            Directory.CreateDirectory(ResultDir);

            foreach (var commandPath in Directory.GetFiles(CommandDir, "*.json"))
            {
                ProcessCommandFile(commandPath);
            }
        }

        private static void ProcessCommandFile(string commandPath)
        {
            UnityXrMcpCommand command = null;

            try
            {
                command = JsonUtility.FromJson<UnityXrMcpCommand>(File.ReadAllText(commandPath));
                if (command == null || command.protocolVersion != ProtocolVersion)
                    throw new InvalidOperationException("Invalid Unity XR MCP command envelope.");

                Execute(command);
                WriteResult(command.id, true, $"Executed {command.action}.", null, null);
                File.Delete(commandPath);
            }
            catch (Exception ex)
            {
                WriteResult(command?.id ?? Path.GetFileNameWithoutExtension(commandPath), false, ex.Message, null, "unity_bridge_error");
                Debug.LogError($"Unity XR MCP command failed: {ex}");
            }
        }

        private static void Execute(UnityXrMcpCommand command)
        {
            switch (command.action)
            {
                case "create_xr_scene":
                    CreateXrScene(command.payload);
                    break;
                case "setup_xr_origin":
                    OpenSceneIfProvided(command.payload.scenePath);
                    SetupXrOrigin(command.payload);
                    SaveActiveScene();
                    break;
                case "create_xr_grabbable":
                    OpenSceneIfProvided(command.payload.scenePath);
                    CreateXrGrabbable(command.payload);
                    SaveActiveScene();
                    break;
                case "create_snap_zone":
                    OpenSceneIfProvided(command.payload.scenePath);
                    CreateSnapZone(command.payload);
                    SaveActiveScene();
                    break;
                case "create_socket_interactor":
                    OpenSceneIfProvided(command.payload.scenePath);
                    CreateSocketInteractor(command.payload);
                    SaveActiveScene();
                    break;
                case "register_xr_event":
                case "connect_interaction_event":
                    RegisterInteractionEvent(command.payload);
                    SaveActiveScene();
                    break;
                case "create_interactable_tool":
                    OpenSceneIfProvided(command.payload.scenePath);
                    CreateInteractableTool(command.payload);
                    SaveActiveScene();
                    break;
                case "create_procedure_trigger":
                    OpenSceneIfProvided(command.payload.scenePath);
                    CreateProcedureTrigger(command.payload);
                    SaveActiveScene();
                    break;
                case "create_validation_zone":
                    OpenSceneIfProvided(command.payload.scenePath);
                    CreateValidationZone(command.payload);
                    SaveActiveScene();
                    break;
                case "create_quest_prefab":
                    CreateQuestPrefab(command.payload);
                    break;
                case "configure_openxr":
                    ConfigureOpenXr(command.payload);
                    break;
                default:
                    throw new InvalidOperationException($"Action '{command.action}' is not whitelisted.");
            }
        }

        private static void CreateXrScene(UnityXrMcpPayload payload)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = string.IsNullOrWhiteSpace(payload.sceneName) ? "SCN_XRTraining" : payload.sceneName;

            EnsureRuntimeRoot();

            if (payload.includeLighting)
                CreateDirectionalLight();

            if (payload.includeFloor)
                CreateFloor();

            if (payload.includeXrOrigin)
                SetupXrOrigin(payload);

            Directory.CreateDirectory(Path.GetDirectoryName(payload.scenePath));
            EditorSceneManager.SaveScene(scene, payload.scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(payload.scenePath, true) };
        }

        private static void SetupXrOrigin(UnityXrMcpPayload payload)
        {
            var existing = GameObject.Find(string.IsNullOrWhiteSpace(payload.originName) ? "XR Origin - Quest 3" : payload.originName);
            if (existing != null)
            {
                existing.transform.position = payload.position.ToVector3();
                return;
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(XrOriginPrefabPath);
            if (prefab == null)
                throw new FileNotFoundException($"XR Origin prefab not found at {XrOriginPrefabPath}. Import XRI Starter Assets first.");

            var xrOrigin = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            xrOrigin.name = string.IsNullOrWhiteSpace(payload.originName) ? "XR Origin - Quest 3" : payload.originName;
            xrOrigin.transform.position = payload.position.ToVector3();
        }

        private static void CreateXrGrabbable(UnityXrMcpPayload payload)
        {
            var primitive = payload.shape switch
            {
                "sphere" => PrimitiveType.Sphere,
                "cylinder" => PrimitiveType.Cylinder,
                _ => PrimitiveType.Cube
            };

            var obj = GameObject.CreatePrimitive(primitive);
            obj.name = payload.objectName;
            obj.transform.position = payload.position.ToVector3();
            obj.transform.localScale = payload.scale.ToVector3(Vector3.one * 0.25f);
            ConfigureGrabbable(obj, payload.objectId, payload.mass <= 0 ? 1 : payload.mass);

            if (!string.IsNullOrWhiteSpace(payload.prefabPath))
                SavePrefab(obj, payload.prefabPath);
        }

        private static void CreateSnapZone(UnityXrMcpPayload payload)
        {
            var zone = new GameObject(payload.zoneName);
            zone.transform.position = payload.position.ToVector3();
            var collider = zone.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = payload.size.ToVector3(Vector3.one * 0.5f);

            var snapZone = zone.AddComponent<McpSnapZone>();
            SetSerializedString(snapZone, "zoneId", payload.zoneId);
            SetSerializedString(snapZone, "acceptedObjectId", payload.acceptedObjectId);
            SetSerializedFloat(snapZone, "maxPositionErrorMeters", payload.maxPositionErrorMeters);
            SetSerializedFloat(snapZone, "maxAngleErrorDegrees", payload.maxAngleErrorDegrees);
        }

        private static void CreateSocketInteractor(UnityXrMcpPayload payload)
        {
            var socket = new GameObject(payload.socketName);
            socket.transform.position = payload.position.ToVector3();
            var collider = socket.AddComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = payload.radius <= 0 ? 0.2f : payload.radius;
            socket.AddComponent<XRSocketInteractor>();

            var trainingObject = socket.AddComponent<TrainingObject>();
            SetSerializedString(trainingObject, "objectId", payload.socketId);
        }

        private static void RegisterInteractionEvent(UnityXrMcpPayload payload)
        {
            var obj = GameObject.Find(payload.targetObjectName);
            if (obj == null)
                obj = GameObject.Find(payload.sourceObjectName);
            if (obj == null)
                throw new InvalidOperationException("Target object was not found in the active scene.");

            var trainingObject = obj.GetComponent<TrainingObject>() ?? obj.AddComponent<TrainingObject>();
            SetSerializedString(trainingObject, "objectId", payload.objectId);

            var bridge = obj.GetComponent<McpInteractionEventBridge>() ?? obj.AddComponent<McpInteractionEventBridge>();
            SetSerializedString(bridge, "simulationEvent", string.IsNullOrWhiteSpace(payload.simulationEvent) ? payload.eventName : payload.simulationEvent);
            SetSerializedBool(bridge, "correctByDefault", payload.correctByDefault);
        }

        private static void CreateInteractableTool(UnityXrMcpPayload payload)
        {
            var tool = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tool.name = payload.toolName;
            tool.transform.position = payload.position.ToVector3();
            tool.transform.localScale = new Vector3(0.05f, 0.25f, 0.05f);
            ConfigureGrabbable(tool, payload.toolId, 0.5f);

            var toolComponent = tool.AddComponent<McpToolInteractable>();
            SetSerializedString(toolComponent, "toolId", payload.toolId);
            SetSerializedString(toolComponent, "toolType", payload.toolType);
            SetSerializedString(toolComponent, "validTargetTag", payload.validTargetTag);
        }

        private static void CreateProcedureTrigger(UnityXrMcpPayload payload)
        {
            var trigger = CreateTriggerBox(payload.triggerName, payload.position.ToVector3(), payload.size.ToVector3(Vector3.one * 0.5f));
            var component = trigger.AddComponent<McpProcedureTrigger>();
            SetSerializedString(component, "triggerId", payload.triggerId);
            SetSerializedString(component, "stepId", payload.stepId);
            SetSerializedString(component, "requiredEvent", payload.requiredEvent);
        }

        private static void CreateValidationZone(UnityXrMcpPayload payload)
        {
            var zone = CreateTriggerBox(payload.zoneName, payload.position.ToVector3(), payload.size.ToVector3(Vector3.one));
            var component = zone.AddComponent<McpValidationZone>();
            SetSerializedString(component, "zoneId", payload.zoneId);
            SetSerializedString(component, "validationType", payload.validationType);
        }

        private static void CreateQuestPrefab(UnityXrMcpPayload payload)
        {
            var prefab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            prefab.name = payload.prefabName;
            prefab.transform.localScale = Vector3.one * 0.25f;

            var trainingObject = prefab.AddComponent<TrainingObject>();
            SetSerializedString(trainingObject, "objectId", payload.objectId);

            if (payload.grabbable)
                ConfigureGrabbable(prefab, payload.objectId, 1f);

            SavePrefab(prefab, payload.prefabPath);
            UnityEngine.Object.DestroyImmediate(prefab);
        }

        private static void ConfigureOpenXr(UnityXrMcpPayload payload)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, payload.packageName);
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.colorSpace = ColorSpace.Linear;

            var settings = EnsureXrSettings();
            XRPackageMetadataStore.AssignLoader(settings.AssignedSettings, "UnityEngine.XR.OpenXR.OpenXRLoader", BuildTargetGroup.Android);

            var openXrSettings = OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);
            EnableFeature<MetaQuestFeature>(openXrSettings, payload.enableMetaQuestSupport);
            EnableFeature<MetaQuestTouchPlusControllerProfile>(openXrSettings, payload.enableQuestTouchPlus);
            EnableFeature<OculusTouchControllerProfile>(openXrSettings, true);

            AssetDatabase.SaveAssets();
        }

        private static XRGeneralSettings EnsureXrSettings()
        {
            const string xrRoot = "Assets/XR";
            const string perBuildTargetSettingsPath = "Assets/XR/XRGeneralSettingsPerBuildTarget.asset";

            if (!AssetDatabase.IsValidFolder(xrRoot))
                AssetDatabase.CreateFolder("Assets", "XR");

            var perBuildTarget = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>(perBuildTargetSettingsPath);
            if (perBuildTarget == null)
            {
                perBuildTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(perBuildTarget, perBuildTargetSettingsPath);
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perBuildTarget, true);
            }

            var generalSettings = perBuildTarget.SettingsForBuildTarget(BuildTargetGroup.Android);
            if (generalSettings == null)
            {
                generalSettings = ScriptableObject.CreateInstance<XRGeneralSettings>();
                generalSettings.name = "Android XR General Settings";
                AssetDatabase.AddObjectToAsset(generalSettings, perBuildTarget);
                perBuildTarget.SetSettingsForBuildTarget(BuildTargetGroup.Android, generalSettings);
            }

            if (generalSettings.AssignedSettings == null)
            {
                var manager = ScriptableObject.CreateInstance<XRManagerSettings>();
                manager.name = "Android XR Manager Settings";
                AssetDatabase.CreateAsset(manager, "Assets/XR/AndroidXRManagerSettings.asset");
                generalSettings.AssignedSettings = manager;
            }

            return generalSettings;
        }

        private static void EnableFeature<TFeature>(OpenXRSettings settings, bool enabled)
            where TFeature : OpenXRFeature
        {
            var feature = settings.GetFeature<TFeature>();
            if (feature == null)
                return;

            feature.enabled = enabled;
            EditorUtility.SetDirty(settings);
        }

        private static void ConfigureGrabbable(GameObject obj, string objectId, float mass)
        {
            var rigidbody = obj.GetComponent<Rigidbody>() ?? obj.AddComponent<Rigidbody>();
            rigidbody.mass = mass;
            rigidbody.useGravity = true;
            rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            if (obj.GetComponent<XRGrabInteractable>() == null)
                obj.AddComponent<XRGrabInteractable>();

            var trainingObject = obj.GetComponent<TrainingObject>() ?? obj.AddComponent<TrainingObject>();
            SetSerializedString(trainingObject, "objectId", objectId);

            if (obj.GetComponent<McpInteractionEventBridge>() == null)
                obj.AddComponent<McpInteractionEventBridge>();
        }

        private static GameObject CreateTriggerBox(string name, Vector3 position, Vector3 size)
        {
            var obj = new GameObject(name);
            obj.transform.position = position;
            var collider = obj.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = size;
            return obj;
        }

        private static void EnsureRuntimeRoot()
        {
            if (GameObject.Find("SYS_TrainingSessionRuntime") != null)
                return;

            var runtime = new GameObject("SYS_TrainingSessionRuntime");
            runtime.AddComponent<SimulationClock>();
            runtime.AddComponent<TrainingSessionRuntime>();
            runtime.AddComponent<SimulationEventLogger>();
            runtime.AddComponent<AppBootstrapper>();
            runtime.AddComponent<XRInteractionLayerManager>();
            runtime.AddComponent<ProcedureManager>();
            runtime.AddComponent<AssessmentManager>();
            runtime.AddComponent<EvaluationManager>();
            runtime.AddComponent<FeedbackManager>();
            runtime.AddComponent<SessionLoggerManager>();
            runtime.AddComponent<AnalyticsManager>();
            runtime.AddComponent<ReportManager>();
            runtime.AddComponent<SimulationEvaluationMcpBridge>();
        }

        private static void CreateDirectionalLight()
        {
            var lightObject = new GameObject("Directional Light");
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            light.shadows = LightShadows.None;
        }

        private static void CreateFloor()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "ENV_TrainingFloor";
            floor.transform.position = new Vector3(0f, -0.05f, 0f);
            floor.transform.localScale = new Vector3(8f, 0.1f, 8f);
            StaticEditorFlagsUtility.MarkStatic(floor);
        }

        private static void OpenSceneIfProvided(string scenePath)
        {
            if (string.IsNullOrWhiteSpace(scenePath))
                return;

            if (!File.Exists(scenePath))
                throw new FileNotFoundException($"Scene not found: {scenePath}");

            if (SceneManager.GetActiveScene().path != scenePath)
                EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        }

        private static void SaveActiveScene()
        {
            var scene = SceneManager.GetActiveScene();
            if (!string.IsNullOrWhiteSpace(scene.path))
                EditorSceneManager.SaveScene(scene);
        }

        private static void SavePrefab(GameObject obj, string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            PrefabUtility.SaveAsPrefabAsset(obj, path);
            AssetDatabase.SaveAssets();
        }

        private static void SetSerializedString(UnityEngine.Object target, string propertyName, string value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(propertyName).stringValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSerializedFloat(UnityEngine.Object target, string propertyName, float value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(propertyName).floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSerializedBool(UnityEngine.Object target, string propertyName, bool value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(propertyName).boolValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WriteResult(string id, bool ok, string message, string assetPath, string errorCode)
        {
            Directory.CreateDirectory(ResultDir);
            var result = JsonUtility.ToJson(new UnityXrMcpResult
            {
                id = id,
                ok = ok,
                message = message,
                assetPath = assetPath,
                errorCode = errorCode
            }, true);
            File.WriteAllText(Path.Combine(ResultDir, $"{id}.result.json"), result);
        }
    }

    [Serializable]
    public sealed class UnityXrMcpCommand
    {
        public string id;
        public string action;
        public string createdAt;
        public string protocolVersion;
        public UnityXrMcpPayload payload;
    }

    [Serializable]
    public sealed class UnityXrMcpPayload
    {
        public string scenePath;
        public string sceneName;
        public bool includeXrOrigin = true;
        public bool includeLighting = true;
        public bool includeFloor = true;
        public string originName;
        public string prefabPath;
        public string objectName;
        public string objectId;
        public string shape;
        public McpVector3 position;
        public McpVector3 scale;
        public float mass;
        public bool questReady;
        public string zoneName;
        public string zoneId;
        public string acceptedObjectId;
        public McpVector3 size;
        public float maxPositionErrorMeters;
        public float maxAngleErrorDegrees;
        public string socketName;
        public string socketId;
        public float radius;
        public string targetObjectName;
        public string eventName;
        public string eventKind;
        public string toolName;
        public string toolId;
        public string toolType;
        public string validTargetTag;
        public string triggerName;
        public string triggerId;
        public string stepId;
        public string requiredEvent;
        public string validationType;
        public string prefabName;
        public string category;
        public bool grabbable;
        public bool usePrimitiveCollider;
        public string target;
        public bool enableMetaQuestSupport = true;
        public bool enableQuestTouchPlus = true;
        public string packageName;
        public string sourceObjectName;
        public string sourceEvent;
        public string simulationEvent;
        public bool correctByDefault = true;
    }

    [Serializable]
    public sealed class McpVector3
    {
        public float x;
        public float y;
        public float z;

        public Vector3 ToVector3()
        {
            return new Vector3(x, y, z);
        }

        public Vector3 ToVector3(Vector3 fallback)
        {
            if (Mathf.Approximately(x, 0f) && Mathf.Approximately(y, 0f) && Mathf.Approximately(z, 0f))
                return fallback;

            return ToVector3();
        }
    }

    [Serializable]
    public sealed class UnityXrMcpResult
    {
        public string id;
        public bool ok;
        public string message;
        public string assetPath;
        public string errorCode;
    }

    internal static class StaticEditorFlagsUtility
    {
        public static void MarkStatic(GameObject gameObject)
        {
            GameObjectUtility.SetStaticEditorFlags(
                gameObject,
                StaticEditorFlags.BatchingStatic |
                StaticEditorFlags.OccluderStatic |
                StaticEditorFlags.OccludeeStatic |
                StaticEditorFlags.ContributeGI);
        }
    }
}

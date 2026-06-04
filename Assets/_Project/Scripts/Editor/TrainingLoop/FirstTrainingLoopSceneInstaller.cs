using System.IO;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.AIInstructor;
using Scentra.PanelesVR.Electrical;
using Scentra.PanelesVR.EditorTools.Procedure;
using Scentra.PanelesVR.EditorTools.QA;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;
using Scentra.PanelesVR.LMS;
using Scentra.PanelesVR.Platform;
using Scentra.PanelesVR.Procedure;
using Scentra.PanelesVR.Scenario;
using Scentra.PanelesVR.Safety;
using Scentra.PanelesVR.TrainingLoop;
using Scentra.PanelesVR.Tools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.TrainingLoop
{
    public static class FirstTrainingLoopSceneInstaller
    {
        private const string ScenePath = "Assets/_Project/Scenes/Training/SCN_InstalacionPanelesVR_MVP.unity";
        private const string PanelPrefabPath = "Assets/_Project/Prefabs/Generated/XR/PF_XR_SolarPanel_Blender_XR.prefab";
        private const string RoofPrefabPath = "Assets/_Project/Prefabs/Generated/XR/PF_XR_ModularSolarRoof_Blender_XR.prefab";
        private const string InverterPrefabPath = "Assets/_Project/Prefabs/Generated/XR/PF_XR_SolarInverter_Blender_XR.prefab";
        private const string PositiveCablePrefabPath = "Assets/_Project/Prefabs/Generated/XR/PF_XR_DC_Cable_Positive_Blender_XR.prefab";
        private const string NegativeCablePrefabPath = "Assets/_Project/Prefabs/Generated/XR/PF_XR_DC_Cable_Negative_Blender_XR.prefab";
        private const string DrillPrefabPath = "Assets/_Project/Prefabs/Generated/XR/PF_XR_Tool_Drill_Blender_XR.prefab";
        private const string ScrewdriverPrefabPath = "Assets/_Project/Prefabs/Generated/XR/PF_XR_Tool_Screwdriver_Blender_XR.prefab";
        private const string WrenchPrefabPath = "Assets/_Project/Prefabs/Generated/XR/PF_XR_Tool_Wrench_Blender_XR.prefab";
        private const string MultimeterPrefabPath = "Assets/_Project/Prefabs/Generated/XR/PF_XR_Tool_Multimeter_Blender_XR.prefab";
        private const bool ShowDebugMarkersInScene = false;
        private const bool ShowDebugMarkersInPlay = false;

        [MenuItem("Scentra/Training Loop/Install First Panel Placement Loop")]
        public static void InstallFirstPanelPlacementLoop()
        {
            if (File.Exists(ScenePath))
                EditorSceneManager.OpenScene(ScenePath);

            var runtimeRoot = GameObject.Find("SYS_TrainingSessionRuntime") ?? new GameObject("SYS_TrainingSessionRuntime");
            AddIfMissing<ProcedureManager>(runtimeRoot);
            var evaluationManager = AddIfMissing<EvaluationManager>(runtimeRoot);
            var feedbackManager = AddIfMissing<FeedbackManager>(runtimeRoot);
            AssignFeedbackRules(feedbackManager);
            AddIfMissing<AIInstructorManager>(runtimeRoot);
            var platformRuntime = AddIfMissing<XRIndustrialPlatformRuntime>(runtimeRoot);
            AssignPlatformRegistry(platformRuntime);
            AddIfMissing<PolarityValidator>(runtimeRoot);
            AddIfMissing<ConnectionValidator>(runtimeRoot);
            AddIfMissing<ElectricalEventSystem>(runtimeRoot);
            AddIfMissing<ElectricalFeedbackSystem>(runtimeRoot);
            AddIfMissing<SafetyManager>(runtimeRoot);
            AddIfMissing<XRToolManager>(runtimeRoot);
            AddIfMissing<LMSIntegrationManager>(runtimeRoot);
            var scenarioController = AddIfMissing<SolarInstallationScenarioController>(runtimeRoot);
            SetSerializedBool(scenarioController, "completeSessionAutomatically", false);
            var scoreDisplay = AddIfMissing<ScoreDisplayUI>(runtimeRoot);
            ConfigureTrainingDisplay(scoreDisplay);
            var multiStepProcedure = AddIfMissing<MultiStepProcedureManager>(runtimeRoot);
            SolarProcedureConfigurationInstaller.AssignTo(multiStepProcedure, evaluationManager);
            AddIfMissing<ProceduralFeedbackManager>(runtimeRoot);
            if (runtimeRoot.GetComponent<TrainingLoopManager>() == null)
                runtimeRoot.AddComponent<TrainingLoopManager>();

            EnsurePrefabInstance(RoofPrefabPath, "ENV_ModularSolarRoof", new Vector3(0f, 0.85f, 2.2f), Quaternion.identity);
            EnsurePrefabInstance(PanelPrefabPath, "INT_SolarPanel_ToInstall", new Vector3(-1.35f, 1.15f, 1.15f), Quaternion.Euler(0f, 0f, 0f));
            EnsurePrefabInstance(InverterPrefabPath, "EQ_SolarInverter", new Vector3(1.45f, 1.25f, 2.1f), Quaternion.Euler(0f, 180f, 0f));
            EnsurePrefabInstance(PositiveCablePrefabPath, "INT_Cable_Positive", new Vector3(-0.65f, 1.05f, 0.85f), Quaternion.Euler(0f, 25f, 0f));
            EnsurePrefabInstance(NegativeCablePrefabPath, "INT_Cable_Negative", new Vector3(-0.65f, 0.9f, 0.55f), Quaternion.Euler(0f, -25f, 0f));
            EnsureToolInstance(DrillPrefabPath, "TOOL_Drill", XRToolType.Drill, new Vector3(-1.8f, 1.05f, 0.45f), Quaternion.Euler(0f, 25f, 0f));
            EnsureToolInstance(ScrewdriverPrefabPath, "TOOL_Screwdriver", XRToolType.Screwdriver, new Vector3(-1.45f, 1.05f, 0.45f), Quaternion.Euler(0f, 20f, 0f));
            EnsureToolInstance(WrenchPrefabPath, "TOOL_Wrench", XRToolType.Wrench, new Vector3(-1.1f, 1.05f, 0.45f), Quaternion.Euler(0f, 15f, 0f));
            EnsureToolInstance(MultimeterPrefabPath, "TOOL_Multimeter", XRToolType.Multimeter, new Vector3(-0.75f, 1.05f, 0.45f), Quaternion.Euler(0f, 10f, 0f));
            EnsurePrimitiveTool("TOOL_ElectricalPliers", XRToolType.ElectricalPliers, new Vector3(-0.4f, 1.05f, 0.45f));
            EnsureProcedureCheckpoint("CHK_VerifyPPE", ProcedureStepIds.VerifyPpe, SimulationEventTypes.PpeVerified, new Vector3(-1.7f, 1.15f, 2.4f), new Color(0.18f, 0.65f, 1f));
            EnsureProcedureCheckpoint("CHK_VerifyStructure", ProcedureStepIds.VerifyStructure, SimulationEventTypes.StructureVerified, new Vector3(-0.9f, 1.15f, 2.55f), new Color(0.18f, 0.85f, 0.55f));
            EnsureProcedureCheckpoint("CHK_InstallSupport", ProcedureStepIds.InstallSupport, SimulationEventTypes.SupportInstalled, new Vector3(-0.2f, 1.15f, 2.55f), new Color(0.9f, 0.65f, 0.2f), false);
            EnsureProcedureCheckpoint("CHK_FixSupport", ProcedureStepIds.FixSupport, SimulationEventTypes.SupportFixed, new Vector3(0.45f, 1.15f, 2.55f), new Color(0.95f, 0.5f, 0.18f), false);
            EnsureProcedureCheckpoint("CHK_ValidatePolarity", ProcedureStepIds.ValidatePolarity, SimulationEventTypes.PolarityVerified, new Vector3(1.2f, 1.55f, 1.65f), new Color(0.2f, 0.45f, 1f), false);
            EnsureProcedureCheckpoint("CHK_VerifyConnections", ProcedureStepIds.VerifyConnections, SimulationEventTypes.ConnectionsVerified, new Vector3(1.55f, 1.55f, 1.65f), new Color(0.2f, 0.8f, 0.95f), false);
            EnsureActivationSwitch("EQ_DC_DisconnectSwitch", new Vector3(1.9f, 1.28f, 1.74f));
            EnsureProcedureCheckpoint("CHK_ActivateSystem", ProcedureStepIds.ActivateSystem, SimulationEventTypes.SystemActivated, new Vector3(1.9f, 1.55f, 1.65f), new Color(1f, 0.22f, 0.15f));
            EnsureHazardZone("HAZ_InverterElectricalZone", new Vector3(1.45f, 1.25f, 2.1f), new Vector3(1.2f, 1.5f, 0.8f));
            EnsureToolTarget("TGT_InstallSupport_Drill", XRToolType.Drill, SimulationEventTypes.SupportInstalled, ProcedureStepIds.InstallSupport, new Vector3(-0.2f, 1.28f, 2.35f), new Color(0.9f, 0.65f, 0.2f));
            EnsureToolTarget("TGT_FixSupport_Screwdriver", XRToolType.Screwdriver, SimulationEventTypes.SupportFixed, ProcedureStepIds.FixSupport, new Vector3(0.35f, 1.28f, 2.35f), new Color(0.95f, 0.5f, 0.18f));
            EnsureToolTarget("TGT_TorqueCheck_Wrench", XRToolType.Wrench, SimulationEventTypes.ToolUsed, ProcedureStepIds.FixSupport, new Vector3(0.7f, 1.28f, 2.35f), new Color(0.75f, 0.75f, 0.25f));
            EnsureToolTarget("TGT_ValidatePolarity_Multimeter", XRToolType.Multimeter, SimulationEventTypes.PolarityVerified, ProcedureStepIds.ValidatePolarity, new Vector3(1.2f, 1.35f, 1.85f), new Color(0.2f, 0.45f, 1f));
            EnsureToolTarget("TGT_VerifyConnections_Pliers", XRToolType.ElectricalPliers, SimulationEventTypes.ConnectionsVerified, ProcedureStepIds.VerifyConnections, new Vector3(1.55f, 1.35f, 1.85f), new Color(0.2f, 0.8f, 0.95f));

            SolarScenarioInteractionAuditor.RepairOpenScene(false);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Installed first procedural panel placement training loop.");
        }

        private static TComponent AddIfMissing<TComponent>(GameObject target) where TComponent : Component
        {
            var component = target.GetComponent<TComponent>();
            return component != null ? component : target.AddComponent<TComponent>();
        }

        private static void AssignFeedbackRules(FeedbackManager feedbackManager)
        {
            var guids = AssetDatabase.FindAssets("t:FeedbackRuleDefinition", new[] { "Assets/_Project/ScriptableObjects/Feedback" });
            if (guids.Length == 0)
                return;

            var serialized = new SerializedObject(feedbackManager);
            var rules = serialized.FindProperty("rules");
            rules.arraySize = guids.Length;
            for (var index = 0; index < guids.Length; index++)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[index]);
                rules.GetArrayElementAtIndex(index).objectReferenceValue = AssetDatabase.LoadAssetAtPath<FeedbackRuleDefinition>(path);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AssignPlatformRegistry(XRIndustrialPlatformRuntime platformRuntime)
        {
            var registry = AssetDatabase.LoadAssetAtPath<PlatformPluginRegistry>("Assets/_Project/ScriptableObjects/Platform/XRIndustrialPlatformRegistry.asset");
            if (registry == null)
                return;

            var serialized = new SerializedObject(platformRuntime);
            var property = serialized.FindProperty("pluginRegistry");
            if (property != null)
                property.objectReferenceValue = registry;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSerializedBool(Component component, string propertyName, bool value)
        {
            var serialized = new SerializedObject(component);
            var property = serialized.FindProperty(propertyName);
            if (property != null)
                property.boolValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureTrainingDisplay(ScoreDisplayUI scoreDisplay)
        {
            var serialized = new SerializedObject(scoreDisplay);
            var offset = serialized.FindProperty("localOffset");
            if (offset != null)
                offset.vector3Value = new Vector3(-1.65f, 1.35f, 1.05f);

            var showDetailed = serialized.FindProperty("showDetailedMetricsDuringTraining");
            if (showDetailed != null)
                showDetailed.boolValue = false;

            var showScore = serialized.FindProperty("showScoreDuringTraining");
            if (showScore != null)
                showScore.boolValue = false;

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(scoreDisplay);
        }

        private static void EnsurePrefabInstance(string prefabPath, string instanceName, Vector3 position, Quaternion rotation)
        {
            if (GameObject.Find(instanceName) != null)
                return;

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogWarning($"Training loop prefab not found: {prefabPath}");
                return;
            }

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = instanceName;
            instance.transform.SetPositionAndRotation(position, rotation);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
        }

        private static void EnsureToolInstance(string prefabPath, string instanceName, XRToolType toolType, Vector3 position, Quaternion rotation)
        {
            EnsurePrefabInstance(prefabPath, instanceName, position, rotation);
            var instance = GameObject.Find(instanceName);
            if (instance == null)
                return;

            ConfigureTool(instance, toolType, instanceName);
        }

        private static void EnsurePrimitiveTool(string instanceName, XRToolType toolType, Vector3 position)
        {
            var instance = GameObject.Find(instanceName);
            if (instance == null)
            {
                instance = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                instance.name = instanceName;
                instance.transform.position = position;
                instance.transform.localScale = new Vector3(0.08f, 0.22f, 0.08f);
                var material = new Material(Shader.Find("Universal Render Pipeline/Lit"))
                {
                    name = $"MAT_{instanceName}"
                };
                SetMaterialColor(material, new Color(0.12f, 0.12f, 0.14f));
                instance.GetComponent<MeshRenderer>().sharedMaterial = material;
            }

            ConfigureTool(instance, toolType, instanceName);
        }

        private static void ConfigureTool(GameObject instance, XRToolType toolType, string toolId)
        {
            var trainingObject = instance.GetComponent<Scentra.PanelesVR.Interactions.TrainingObject>() ?? instance.AddComponent<Scentra.PanelesVR.Interactions.TrainingObject>();
            var trainingSerialized = new SerializedObject(trainingObject);
            trainingSerialized.FindProperty("objectId").stringValue = toolId;
            trainingSerialized.FindProperty("category").enumValueIndex = (int)Scentra.PanelesVR.Interactions.TrainingObjectCategory.Tool;
            trainingSerialized.ApplyModifiedPropertiesWithoutUndo();

            if (instance.GetComponent<Scentra.PanelesVR.Interactions.QuestReadyGrabInteractable>() == null)
                instance.AddComponent<Scentra.PanelesVR.Interactions.QuestReadyGrabInteractable>();

            var rigidbody = instance.GetComponent<Rigidbody>() ?? instance.AddComponent<Rigidbody>();
            rigidbody.mass = 0.8f;
            rigidbody.useGravity = true;
            rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

            var tool = instance.GetComponent<ToolInteractionSystem>() ?? instance.AddComponent<ToolInteractionSystem>();
            var serialized = new SerializedObject(tool);
            serialized.FindProperty("toolType").enumValueIndex = (int)toolType;
            serialized.FindProperty("toolId").stringValue = toolId;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EnsureGripPoint(instance.transform);
        }

        private static void EnsureGripPoint(Transform parent)
        {
            if (parent.Find("GripPoint") != null)
                return;

            var grip = new GameObject("GripPoint");
            grip.transform.SetParent(parent, false);
            grip.transform.localPosition = Vector3.zero;
            grip.transform.localRotation = Quaternion.identity;
        }

        private static void EnsureToolTarget(string objectName, XRToolType requiredTool, string eventType, string stepId, Vector3 position, Color color)
        {
            var target = GameObject.Find(objectName);
            if (target == null)
            {
                target = GameObject.CreatePrimitive(PrimitiveType.Cube);
                target.name = objectName;
                target.transform.position = position;
                target.transform.localScale = new Vector3(0.18f, 0.18f, 0.18f);
                var material = CreateRuntimeMaterial($"MAT_{objectName}", color);
                target.GetComponent<MeshRenderer>().sharedMaterial = material;
            }

            var collider = target.GetComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(1.6f, 1.6f, 1.6f);
            ConfigureMarker(target, color, Vector3.Scale(target.transform.localScale, collider.size), TrainingMarkerShape.Cube, objectName);

            var zone = target.GetComponent<ToolTargetZone>() ?? target.AddComponent<ToolTargetZone>();
            var serialized = new SerializedObject(zone);
            serialized.FindProperty("targetId").stringValue = objectName;
            serialized.FindProperty("requiredTool").enumValueIndex = (int)requiredTool;
            serialized.FindProperty("emitsEventType").stringValue = eventType;
            serialized.FindProperty("stepId").stringValue = stepId;
            serialized.FindProperty("safetyCritical").boolValue = stepId == ProcedureStepIds.ValidatePolarity || stepId == ProcedureStepIds.VerifyConnections;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureProcedureCheckpoint(string objectName, string stepId, string eventType, Vector3 position, Color color, bool completeOnTriggerEnter = true)
        {
            var checkpoint = GameObject.Find(objectName);
            if (checkpoint == null)
            {
                checkpoint = GameObject.CreatePrimitive(PrimitiveType.Cube);
                checkpoint.name = objectName;
                checkpoint.transform.position = position;
                checkpoint.transform.localScale = new Vector3(0.28f, 0.08f, 0.28f);

                var material = CreateRuntimeMaterial($"MAT_{objectName}", color);
                checkpoint.GetComponent<MeshRenderer>().sharedMaterial = material;
            }

            var collider = checkpoint.GetComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(1.4f, 1.2f, 1.4f);
            ConfigureMarker(checkpoint, color, Vector3.Scale(checkpoint.transform.localScale, collider.size), TrainingMarkerShape.Cube, objectName);

            var system = checkpoint.GetComponent<ProcedureCheckpointSystem>() ?? checkpoint.AddComponent<ProcedureCheckpointSystem>();
            var serialized = new SerializedObject(system);
            serialized.FindProperty("stepId").stringValue = stepId;
            serialized.FindProperty("checkpointId").stringValue = objectName;
            serialized.FindProperty("completeOnTriggerEnter").boolValue = completeOnTriggerEnter;
            serialized.FindProperty("singleUse").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            var label = checkpoint.GetComponentInChildren<TextMesh>();
            if (label == null)
            {
                var labelObject = new GameObject("LBL_Checkpoint");
                labelObject.transform.SetParent(checkpoint.transform, false);
                labelObject.transform.localPosition = new Vector3(0f, 0.22f, 0f);
                labelObject.transform.localRotation = Quaternion.Euler(65f, 0f, 0f);
                labelObject.transform.localScale = Vector3.one * 0.08f;
                label = labelObject.AddComponent<TextMesh>();
                label.anchor = TextAnchor.MiddleCenter;
                label.alignment = TextAlignment.Center;
                label.fontSize = 32;
                label.color = Color.white;
            }

            label.text = $"{stepId}\n{eventType}";
            label.gameObject.SetActive(ShowDebugMarkersInScene || ShowDebugMarkersInPlay);
        }

        private static void EnsureHazardZone(string objectName, Vector3 position, Vector3 size)
        {
            var zone = GameObject.Find(objectName);
            if (zone == null)
            {
                zone = GameObject.CreatePrimitive(PrimitiveType.Cube);
                zone.name = objectName;
                zone.transform.position = position;
                zone.transform.localScale = size;

                var renderer = zone.GetComponent<MeshRenderer>();
                var material = CreateRuntimeMaterial($"MAT_{objectName}", new Color(1f, 0.08f, 0.04f, 0.18f));
                renderer.sharedMaterial = material;
                renderer.enabled = false;
            }

            var collider = zone.GetComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = Vector3.one;
            ConfigureMarker(zone, new Color(1f, 0.08f, 0.04f, 0.35f), size, TrainingMarkerShape.Cube, objectName);

            var hazard = zone.GetComponent<SafetyHazardZone>() ?? zone.AddComponent<SafetyHazardZone>();
            var serialized = new SerializedObject(hazard);
            serialized.FindProperty("hazardId").stringValue = objectName;
            serialized.FindProperty("hazardCode").stringValue = "electrical_hazard_zone_entry";
            serialized.FindProperty("learnerMessage").stringValue = "Zona electrica peligrosa. Mantente en el area segura de trabajo.";
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureActivationSwitch(string objectName, Vector3 position)
        {
            var switchObject = GameObject.Find(objectName);
            if (switchObject == null)
            {
                switchObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
                switchObject.name = objectName;
                switchObject.transform.position = position;
                switchObject.transform.localScale = new Vector3(0.18f, 0.28f, 0.08f);
                switchObject.GetComponent<MeshRenderer>().sharedMaterial = CreateRuntimeMaterial("MAT_DC_DisconnectSwitch", new Color(0.08f, 0.09f, 0.1f));

                var lever = GameObject.CreatePrimitive(PrimitiveType.Cube);
                lever.name = "Lever";
                lever.transform.SetParent(switchObject.transform, false);
                lever.transform.localPosition = new Vector3(0f, 0f, -0.72f);
                lever.transform.localRotation = Quaternion.Euler(0f, 0f, -25f);
                lever.transform.localScale = new Vector3(0.18f, 0.05f, 0.08f);
                lever.GetComponent<MeshRenderer>().sharedMaterial = CreateRuntimeMaterial("MAT_DC_DisconnectLever", new Color(0.85f, 0.08f, 0.06f));
                UnityEngine.Object.DestroyImmediate(lever.GetComponent<Collider>());
            }
        }

        private static void ConfigureMarker(GameObject target, Color color, Vector3 size, TrainingMarkerShape shape, string label)
        {
            var marker = target.GetComponent<TrainingMarkerVisual>() ?? target.AddComponent<TrainingMarkerVisual>();
            marker.Configure(color, size, shape, label, ShowDebugMarkersInScene, ShowDebugMarkersInPlay);

            foreach (var renderer in target.GetComponentsInChildren<Renderer>(true))
                renderer.enabled = ShowDebugMarkersInScene;
        }

        private static Material CreateRuntimeMaterial(string materialName, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Simple Lit") ??
                         Shader.Find("Universal Render Pipeline/Lit") ??
                         Shader.Find("Standard") ??
                         Shader.Find("Sprites/Default");
            var material = new Material(shader)
            {
                name = materialName
            };
            SetMaterialColor(material, color);
            return material;
        }

        private static void SetMaterialColor(Material material, Color color)
        {
            if (material == null)
                return;

            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
            material.color = color;
        }
    }
}

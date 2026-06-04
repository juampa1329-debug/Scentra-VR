using System.IO;
using System.Text;
using Scentra.PanelesVR.Electrical;
using Scentra.PanelesVR.EditorTools.AssetPipeline;
using Scentra.PanelesVR.Interactions;
using Scentra.PanelesVR.Tools;
using Scentra.PanelesVR.TrainingLoop;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Scentra.PanelesVR.EditorTools.QA
{
    public static class SolarScenarioInteractionAuditor
    {
        private const string ScenePath = "Assets/_Project/Scenes/Training/SCN_InstalacionPanelesVR_MVP.unity";
        private const string ReportPath = "Assets/_Project/Docs/QA/SolarScenarioInteractionAudit.md";
        private const string InteractableLayerName = "XRInteractable";
        private const string PanelObjectId = "xr_solarpanel_blender";

        [MenuItem("Scentra/QA/Audit And Repair Solar Scenario Interactions")]
        public static void AuditAndRepairSolarScenario()
        {
            if (File.Exists(ScenePath))
                EditorSceneManager.OpenScene(ScenePath);

            RepairOpenScene(true);
        }

        public static void RepairOpenScene(bool saveScene)
        {
            LayerUtility.EnsureLayer(InteractableLayerName);

            var report = new StringBuilder();
            report.AppendLine("# Solar Scenario Interaction Audit");
            report.AppendLine();
            report.AppendLine("| Object | Role | Manipulable | Rigidbody | Colliders | Repairs |");
            report.AppendLine("| --- | --- | --- | --- | --- | --- |");

            RepairPanel(report);
            RepairCable("INT_Cable_Positive", "xr_dc_cable_positive_blender", CablePolarity.Positive, report);
            RepairCable("INT_Cable_Negative", "xr_dc_cable_negative_blender", CablePolarity.Negative, report);
            RepairTool("TOOL_Drill", XRToolType.Drill, report);
            RepairTool("TOOL_Screwdriver", XRToolType.Screwdriver, report);
            RepairTool("TOOL_Wrench", XRToolType.Wrench, report);
            RepairTool("TOOL_Multimeter", XRToolType.Multimeter, report);
            RepairTool("TOOL_ElectricalPliers", XRToolType.ElectricalPliers, report);
            RepairFixedEquipment("ENV_ModularSolarRoof", "xr_modularsolarroof_blender", TrainingObjectCategory.Mount, report);
            RepairFixedEquipment("EQ_SolarInverter", "xr_solarinverter_blender", TrainingObjectCategory.Inverter, report);
            RepairFixedEquipment("EQ_DC_DisconnectSwitch", "eq_dc_disconnect_switch", TrainingObjectCategory.Generic, report);
            EnsurePanelSnapZone(report);
            EnsureElectricalSockets(report);

            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
            File.WriteAllText(ReportPath, report.ToString(), Encoding.UTF8);
            AssetDatabase.ImportAsset(ReportPath);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            if (saveScene)
                EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Solar scenario interaction audit complete. Report: {ReportPath}");
        }

        private static void RepairPanel(StringBuilder report)
        {
            var panel = GameObject.Find("INT_SolarPanel_ToInstall");
            if (panel == null)
            {
                AppendMissing(report, "INT_SolarPanel_ToInstall", "solar panel");
                return;
            }

            var repairs = new StringBuilder();
            EnsureTrainingObject(panel, PanelObjectId, TrainingObjectCategory.SolarPanel, repairs);
            EnsureDynamicGrabbable(panel, 8f, true, repairs);
            EnsureComponent<SolarPanelInteractable>(panel, repairs);
            EnsurePhysicalColliders(panel, true, repairs);
            SetLayerRecursive(panel, InteractableLayerName);
            AppendRow(report, panel, "solar panel", true, repairs);
        }

        private static void RepairCable(string objectName, string objectId, CablePolarity polarity, StringBuilder report)
        {
            var cable = GameObject.Find(objectName);
            if (cable == null)
            {
                AppendMissing(report, objectName, "electrical cable");
                return;
            }

            var repairs = new StringBuilder();
            EnsureTrainingObject(cable, objectId, TrainingObjectCategory.Cable, repairs);
            EnsureDynamicGrabbable(cable, 0.35f, true, repairs);
            EnsureCableRuntime(cable, objectId, polarity, repairs);
            EnsurePhysicalColliders(cable, true, repairs);
            SetLayerRecursive(cable, InteractableLayerName);
            AppendRow(report, cable, polarity == CablePolarity.Positive ? "positive cable" : "negative cable", true, repairs);
        }

        private static void RepairTool(string objectName, XRToolType toolType, StringBuilder report)
        {
            var toolObject = GameObject.Find(objectName);
            if (toolObject == null)
            {
                AppendMissing(report, objectName, "XR tool");
                return;
            }

            var repairs = new StringBuilder();
            EnsureTrainingObject(toolObject, objectName, TrainingObjectCategory.Tool, repairs);
            EnsureDynamicGrabbable(toolObject, 0.8f, true, repairs);
            EnsureToolRuntime(toolObject, objectName, toolType, repairs);
            EnsureGripPoint(toolObject.transform, repairs);
            EnsurePhysicalColliders(toolObject, true, repairs);
            SetLayerRecursive(toolObject, InteractableLayerName);
            AppendRow(report, toolObject, toolType.ToString(), true, repairs);
        }

        private static void RepairFixedEquipment(string objectName, string objectId, TrainingObjectCategory category, StringBuilder report)
        {
            var fixedObject = GameObject.Find(objectName);
            if (fixedObject == null)
            {
                AppendMissing(report, objectName, "fixed equipment");
                return;
            }

            var repairs = new StringBuilder();
            EnsureTrainingObject(fixedObject, objectId, category, repairs);
            RemoveGrabRuntime(fixedObject, repairs);
            EnsureFixedRigidbody(fixedObject, repairs);
            EnsurePhysicalColliders(fixedObject, false, repairs);
            AppendRow(report, fixedObject, "fixed equipment", false, repairs);
        }

        private static void EnsurePanelSnapZone(StringBuilder report)
        {
            var roof = GameObject.Find("ENV_ModularSolarRoof");
            if (roof == null)
            {
                AppendMissing(report, "SNAP_PanelInstall_01", "panel snap zone");
                return;
            }

            var repairs = new StringBuilder();
            var snapPoint = FindPanelSnapPoint(roof);
            if (snapPoint == null)
            {
                var snapObject = new GameObject("SNAP_PanelInstall_01");
                snapObject.transform.SetParent(roof.transform, false);
                snapObject.transform.localPosition = new Vector3(0f, 0.22f, 0f);
                snapObject.transform.localRotation = Quaternion.identity;
                snapPoint = snapObject.AddComponent<SnapPoint>();
                SetSnapPoint(snapPoint, "panel_slot_01", PanelObjectId);
                repairs.Append("created snap point; ");
            }
            else if (snapPoint.AcceptedObjectId != PanelObjectId)
            {
                SetSnapPoint(snapPoint, snapPoint.SnapPointId, PanelObjectId);
                repairs.Append("fixed accepted panel id; ");
            }

            EnsureComponent<PanelSnapZone>(snapPoint.gameObject, repairs);
            var trigger = snapPoint.GetComponent<SphereCollider>();
            if (trigger == null)
                trigger = snapPoint.gameObject.AddComponent<SphereCollider>();
            if (!trigger.isTrigger)
            {
                trigger.isTrigger = true;
                repairs.Append("snap collider set trigger; ");
            }

            if (trigger.radius < 0.65f)
            {
                trigger.radius = 0.65f;
                repairs.Append("snap radius normalized; ");
            }

            EditorUtility.SetDirty(snapPoint.gameObject);
            AppendRow(report, snapPoint.gameObject, "panel snap zone", false, repairs);
        }

        private static void EnsureElectricalSockets(StringBuilder report)
        {
            var inverter = GameObject.Find("EQ_SolarInverter");
            if (inverter == null)
                return;

            foreach (var socket in inverter.GetComponentsInChildren<ElectricalSocket>(true))
            {
                var repairs = new StringBuilder();
                var collider = socket.GetComponent<Collider>();
                if (collider == null)
                    collider = socket.gameObject.AddComponent<SphereCollider>();
                if (!collider.isTrigger)
                {
                    collider.isTrigger = true;
                    repairs.Append("socket collider set trigger; ");
                }

                var body = socket.GetComponent<Rigidbody>();
                if (body != null)
                {
                    body.isKinematic = true;
                    body.useGravity = false;
                    repairs.Append("socket rigidbody fixed; ");
                }

                EditorUtility.SetDirty(socket);
                AppendRow(report, socket.gameObject, "electrical socket", false, repairs);
            }
        }

        private static void EnsureDynamicGrabbable(GameObject target, float mass, bool continuousCollision, StringBuilder repairs)
        {
            var body = target.GetComponent<Rigidbody>();
            if (body == null)
                body = target.AddComponent<Rigidbody>();
            body.mass = mass;
            body.useGravity = true;
            body.isKinematic = false;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = continuousCollision ? CollisionDetectionMode.ContinuousSpeculative : CollisionDetectionMode.Discrete;
            body.maxAngularVelocity = 6f;

            var grab = target.GetComponent<XRGrabInteractable>();
            if (grab == null)
                grab = target.AddComponent<XRGrabInteractable>();
            grab.enabled = true;
            grab.throwOnDetach = true;

            var questGrab = target.GetComponent<QuestReadyGrabInteractable>();
            if (questGrab == null)
                questGrab = target.AddComponent<QuestReadyGrabInteractable>();
            questGrab.enabled = true;
            var serialized = new SerializedObject(questGrab);
            SetFloat(serialized, "mass", mass);
            SetBool(serialized, "useContinuousCollision", continuousCollision);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            var bridge = target.GetComponent<XRGrabEventBridge>();
            if (bridge == null)
                bridge = target.AddComponent<XRGrabEventBridge>();
            bridge.enabled = true;

            repairs.Append("dynamic XR grab configured; ");
            EditorUtility.SetDirty(target);
        }

        private static void EnsureFixedRigidbody(GameObject target, StringBuilder repairs)
        {
            var body = target.GetComponent<Rigidbody>();
            if (body == null)
                body = target.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.None;
            body.collisionDetectionMode = CollisionDetectionMode.Discrete;
            body.maxAngularVelocity = 0f;
            repairs.Append("fixed rigidbody configured; ");
            EditorUtility.SetDirty(target);
        }

        private static void RemoveGrabRuntime(GameObject target, StringBuilder repairs)
        {
            RemoveComponent<QuestReadyGrabInteractable>(target, repairs);
            RemoveComponent<XRGrabEventBridge>(target, repairs);
            RemoveComponent<XRGrabInteractable>(target, repairs);
        }

        private static void EnsureTrainingObject(GameObject target, string objectId, TrainingObjectCategory category, StringBuilder repairs)
        {
            var trainingObject = target.GetComponent<TrainingObject>();
            if (trainingObject == null)
                trainingObject = target.AddComponent<TrainingObject>();
            var serialized = new SerializedObject(trainingObject);
            SetString(serialized, "objectId", objectId);
            SetEnum(serialized, "category", (int)category);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            repairs.Append("training object normalized; ");
            EditorUtility.SetDirty(trainingObject);
        }

        private static void EnsureCableRuntime(GameObject target, string objectId, CablePolarity polarity, StringBuilder repairs)
        {
            var connector = target.GetComponent<CableConnector>();
            if (connector == null)
                connector = target.AddComponent<CableConnector>();
            var connectorSerialized = new SerializedObject(connector);
            SetString(connectorSerialized, "connectorId", objectId);
            SetEnum(connectorSerialized, "polarity", (int)polarity);
            SetString(connectorSerialized, "connectorFamily", "dc");
            SetBool(connectorSerialized, "energized", false);
            connectorSerialized.ApplyModifiedPropertiesWithoutUndo();

            var cable = target.GetComponent<ElectricalCable>();
            if (cable == null)
                cable = target.AddComponent<ElectricalCable>();
            var cableSerialized = new SerializedObject(cable);
            SetString(cableSerialized, "cableId", objectId);
            SetEnum(cableSerialized, "polarity", (int)polarity);
            SetString(cableSerialized, "cableFamily", "dc");
            SetBool(cableSerialized, "energized", false);
            cableSerialized.ApplyModifiedPropertiesWithoutUndo();

            repairs.Append("electrical cable runtime configured; ");
            EditorUtility.SetDirty(target);
        }

        private static void EnsureToolRuntime(GameObject target, string toolId, XRToolType toolType, StringBuilder repairs)
        {
            var tool = target.GetComponent<ToolInteractionSystem>();
            if (tool == null)
                tool = target.AddComponent<ToolInteractionSystem>();
            var serialized = new SerializedObject(tool);
            SetEnum(serialized, "toolType", (int)toolType);
            SetString(serialized, "toolId", toolId);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            repairs.Append("tool runtime configured; ");
            EditorUtility.SetDirty(tool);
        }

        private static T EnsureComponent<T>(GameObject target, StringBuilder repairs) where T : Component
        {
            var component = target.GetComponent<T>();
            if (component != null)
                return component;

            component = target.AddComponent<T>();
            repairs.Append($"{typeof(T).Name} added; ");
            EditorUtility.SetDirty(target);
            return component;
        }

        private static void EnsureGripPoint(Transform parent, StringBuilder repairs)
        {
            if (parent.Find("GripPoint") != null)
                return;

            var grip = new GameObject("GripPoint");
            grip.transform.SetParent(parent, false);
            grip.transform.localPosition = Vector3.zero;
            grip.transform.localRotation = Quaternion.identity;
            repairs.Append("grip point added; ");
        }

        private static void EnsurePhysicalColliders(GameObject target, bool dynamicObject, StringBuilder repairs)
        {
            var colliders = target.GetComponentsInChildren<Collider>(true);
            if (colliders.Length == 0)
            {
                target.AddComponent<BoxCollider>();
                repairs.Append("box collider added; ");
                colliders = target.GetComponentsInChildren<Collider>(true);
            }

            foreach (var collider in colliders)
            {
                if (ShouldKeepTrigger(collider))
                    continue;

                if (collider.isTrigger)
                {
                    collider.isTrigger = false;
                    repairs.Append($"{collider.name} solid collider; ");
                }

                if (collider is MeshCollider meshCollider && dynamicObject && !meshCollider.convex)
                {
                    meshCollider.convex = true;
                    repairs.Append($"{collider.name} convex mesh collider; ");
                }

                EditorUtility.SetDirty(collider);
            }
        }

        private static bool ShouldKeepTrigger(Collider collider)
        {
            if (collider.GetComponent<ElectricalSocket>() != null ||
                collider.GetComponent<CableSocket>() != null ||
                collider.GetComponent<PanelSnapZone>() != null)
                return true;

            var name = collider.gameObject.name;
            return name.StartsWith("CHK_") ||
                   name.StartsWith("TGT_") ||
                   name.StartsWith("HAZ_") ||
                   name.StartsWith("SOCKET_");
        }

        private static SnapPoint FindPanelSnapPoint(GameObject root)
        {
            foreach (var snapPoint in root.GetComponentsInChildren<SnapPoint>(true))
            {
                if (snapPoint.AcceptedObjectId == PanelObjectId)
                    return snapPoint;
            }

            return null;
        }

        private static void SetSnapPoint(SnapPoint snapPoint, string snapPointId, string acceptedObjectId)
        {
            var serialized = new SerializedObject(snapPoint);
            SetString(serialized, "snapPointId", snapPointId);
            SetString(serialized, "acceptedObjectId", acceptedObjectId);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(snapPoint);
        }

        private static void RemoveComponent<T>(GameObject target, StringBuilder repairs) where T : Component
        {
            var component = target.GetComponent<T>();
            if (component == null)
                return;

            Object.DestroyImmediate(component, true);
            repairs.Append($"{typeof(T).Name} removed from fixed object; ");
            EditorUtility.SetDirty(target);
        }

        private static void SetLayerRecursive(GameObject target, string layerName)
        {
            var layer = LayerMask.NameToLayer(layerName);
            if (layer < 0)
                return;

            foreach (var transform in target.GetComponentsInChildren<Transform>(true))
                transform.gameObject.layer = layer;
        }

        private static void AppendMissing(StringBuilder report, string objectName, string role)
        {
            report.AppendLine($"| {objectName} | {role} | missing | missing | missing | object not found |");
        }

        private static void AppendRow(StringBuilder report, GameObject target, string role, bool grabbable, StringBuilder repairs)
        {
            var body = target.GetComponent<Rigidbody>();
            var bodyText = body == null
                ? "none"
                : body.isKinematic
                    ? "kinematic"
                    : $"dynamic {body.mass:0.##}kg";
            var colliderText = target.GetComponentsInChildren<Collider>(true).Length.ToString();
            var repairText = repairs.Length == 0 ? "ok" : repairs.ToString();
            report.AppendLine($"| {target.name} | {role} | {(grabbable ? "yes" : "no")} | {bodyText} | {colliderText} | {Escape(repairText)} |");
        }

        private static string Escape(string text)
        {
            return text.Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
        }

        private static void SetString(SerializedObject serialized, string propertyName, string value)
        {
            var property = serialized.FindProperty(propertyName);
            if (property != null)
                property.stringValue = value;
        }

        private static void SetBool(SerializedObject serialized, string propertyName, bool value)
        {
            var property = serialized.FindProperty(propertyName);
            if (property != null)
                property.boolValue = value;
        }

        private static void SetFloat(SerializedObject serialized, string propertyName, float value)
        {
            var property = serialized.FindProperty(propertyName);
            if (property != null)
                property.floatValue = value;
        }

        private static void SetEnum(SerializedObject serialized, string propertyName, int value)
        {
            var property = serialized.FindProperty(propertyName);
            if (property != null)
                property.enumValueIndex = value;
        }
    }
}

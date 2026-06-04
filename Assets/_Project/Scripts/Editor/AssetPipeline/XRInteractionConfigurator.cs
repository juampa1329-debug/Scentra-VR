using Scentra.PanelesVR.AssetPipeline;
using Scentra.PanelesVR.Electrical;
using Scentra.PanelesVR.Interactions;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Scentra.PanelesVR.EditorTools.AssetPipeline
{
    public static class XRInteractionConfigurator
    {
        private const string InteractableLayerName = "XRInteractable";

        public static void Configure(GameObject root, string assetId, QuestAssetCategory category)
        {
            EnsureLayer(root, InteractableLayerName);
            ConfigureTrainingObject(root, assetId, category);
            ConfigureRigidbody(root, category);

            if (IsGrabbable(category))
                ConfigureGrabInteraction(root, category);

            ConfigureCableRuntimeComponents(root, assetId, category);
        }

        private static bool IsGrabbable(QuestAssetCategory category)
        {
            return category == QuestAssetCategory.SolarPanel ||
                   category == QuestAssetCategory.Cable ||
                   category == QuestAssetCategory.GrabbableTool;
        }

        private static void ConfigureGrabInteraction(GameObject root, QuestAssetCategory category)
        {
            if (root.GetComponent<XRGrabInteractable>() == null)
                root.AddComponent<XRGrabInteractable>();

            var questGrab = root.GetComponent<QuestReadyGrabInteractable>();
            if (questGrab == null)
                questGrab = root.AddComponent<QuestReadyGrabInteractable>();

            var serialized = new SerializedObject(questGrab);
            serialized.FindProperty("mass").floatValue = category == QuestAssetCategory.SolarPanel ? 8f : 1f;
            serialized.FindProperty("useContinuousCollision").boolValue = category == QuestAssetCategory.SolarPanel || category == QuestAssetCategory.Cable;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            if (root.GetComponent<XRGrabEventBridge>() == null)
                root.AddComponent<XRGrabEventBridge>();
        }

        private static void ConfigureTrainingObject(GameObject root, string assetId, QuestAssetCategory category)
        {
            var trainingObject = root.GetComponent<TrainingObject>();
            if (trainingObject == null)
                trainingObject = root.AddComponent<TrainingObject>();

            var serialized = new SerializedObject(trainingObject);
            serialized.FindProperty("objectId").stringValue = assetId;
            serialized.FindProperty("category").enumValueIndex = (int)MapCategory(category);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ConfigureRigidbody(GameObject root, QuestAssetCategory category)
        {
            var body = root.GetComponent<Rigidbody>();
            if (body == null)
                body = root.AddComponent<Rigidbody>();

            var grabbable = IsGrabbable(category);
            body.mass = category == QuestAssetCategory.SolarPanel ? 8f : 1f;
            body.useGravity = grabbable;
            body.isKinematic = !grabbable;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = grabbable ? CollisionDetectionMode.ContinuousSpeculative : CollisionDetectionMode.Discrete;
            body.maxAngularVelocity = 6f;
        }

        private static TrainingObjectCategory MapCategory(QuestAssetCategory category)
        {
            return category switch
            {
                QuestAssetCategory.SolarPanel => TrainingObjectCategory.SolarPanel,
                QuestAssetCategory.Cable => TrainingObjectCategory.Cable,
                QuestAssetCategory.Mount => TrainingObjectCategory.Mount,
                QuestAssetCategory.GrabbableTool => TrainingObjectCategory.Tool,
                QuestAssetCategory.Socket => TrainingObjectCategory.Inverter,
                _ => TrainingObjectCategory.Generic
            };
        }

        private static void ConfigureCableRuntimeComponents(GameObject root, string assetId, QuestAssetCategory category)
        {
            if (category == QuestAssetCategory.Cable)
            {
                var connector = root.GetComponent<CableConnector>();
                if (connector == null)
                    connector = root.AddComponent<CableConnector>();

                var serialized = new SerializedObject(connector);
                serialized.FindProperty("connectorId").stringValue = assetId;
                serialized.FindProperty("polarity").enumValueIndex = (int)InferPolarity(assetId);
                serialized.ApplyModifiedPropertiesWithoutUndo();

                var cable = root.GetComponent<ElectricalCable>();
                if (cable == null)
                    root.AddComponent<ElectricalCable>();
                return;
            }

            if (category != QuestAssetCategory.Socket || !assetId.Contains("terminal"))
            {
                if (category == QuestAssetCategory.Socket && assetId.Contains("inverter"))
                    ConfigureInverterSockets(root, assetId);
                return;
            }

            var socket = root.GetComponent<CableSocket>();
            if (socket == null)
                socket = root.AddComponent<CableSocket>();

            var collider = root.GetComponent<Collider>();
            if (collider != null)
                collider.isTrigger = true;

            var body = root.GetComponent<Rigidbody>();
            if (body != null)
            {
                body.isKinematic = true;
                body.useGravity = false;
            }

            var socketSerialized = new SerializedObject(socket);
            socketSerialized.FindProperty("socketId").stringValue = assetId;
            socketSerialized.FindProperty("expectedPolarity").enumValueIndex = (int)InferPolarity(assetId);
            socketSerialized.FindProperty("lockConnectorOnCorrectConnection").boolValue = true;
            socketSerialized.ApplyModifiedPropertiesWithoutUndo();

            ConfigureElectricalSocket(root, assetId, InferPolarity(assetId));
        }

        private static void ConfigureInverterSockets(GameObject root, string assetId)
        {
            CreateCableSocket(root.transform, $"{assetId}_pv_positive_socket", CablePolarity.Positive, new Vector3(-0.23f, -0.13f, -0.025f));
            CreateCableSocket(root.transform, $"{assetId}_pv_negative_socket", CablePolarity.Negative, new Vector3(-0.16f, -0.13f, -0.025f));
            CreateCableSocket(root.transform, $"{assetId}_battery_positive_socket", CablePolarity.Positive, new Vector3(-0.06f, -0.13f, -0.025f));
            CreateCableSocket(root.transform, $"{assetId}_battery_negative_socket", CablePolarity.Negative, new Vector3(0.015f, -0.13f, -0.025f));
        }

        private static void CreateCableSocket(Transform parent, string socketId, CablePolarity polarity, Vector3 localPosition)
        {
            var socketObject = new GameObject($"SOCKET_{socketId}");
            socketObject.transform.SetParent(parent, false);
            socketObject.transform.localPosition = localPosition;
            socketObject.transform.localRotation = Quaternion.identity;

            var collider = socketObject.AddComponent<SphereCollider>();
            collider.radius = 0.045f;
            collider.isTrigger = true;

            var socket = socketObject.AddComponent<CableSocket>();
            var serialized = new SerializedObject(socket);
            serialized.FindProperty("socketId").stringValue = socketId;
            serialized.FindProperty("expectedPolarity").enumValueIndex = (int)polarity;
            serialized.FindProperty("lockConnectorOnCorrectConnection").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            ConfigureElectricalSocket(socketObject, socketId, polarity);
        }

        private static void ConfigureElectricalSocket(GameObject socketObject, string socketId, CablePolarity polarity)
        {
            var electricalSocket = socketObject.GetComponent<ElectricalSocket>();
            if (electricalSocket == null)
                electricalSocket = socketObject.AddComponent<ElectricalSocket>();

            var serialized = new SerializedObject(electricalSocket);
            serialized.FindProperty("socketId").stringValue = socketId;
            serialized.FindProperty("expectedPolarity").enumValueIndex = (int)polarity;
            serialized.FindProperty("requiredCableFamily").stringValue = "dc";
            serialized.FindProperty("lockConnectorOnCorrectConnection").boolValue = true;
            serialized.FindProperty("requiresDeEnergizedConnection").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static CablePolarity InferPolarity(string assetId)
        {
            if (assetId.Contains("positive") || assetId.Contains("pos"))
                return CablePolarity.Positive;
            if (assetId.Contains("negative") || assetId.Contains("neg"))
                return CablePolarity.Negative;
            return CablePolarity.Unknown;
        }

        private static void EnsureLayer(GameObject root, string layerName)
        {
            LayerUtility.EnsureLayer(layerName);
            var layer = LayerMask.NameToLayer(layerName);
            if (layer < 0)
                return;

            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                transform.gameObject.layer = layer;
        }
    }
}

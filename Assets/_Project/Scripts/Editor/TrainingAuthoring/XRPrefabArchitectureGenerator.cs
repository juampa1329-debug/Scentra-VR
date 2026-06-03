using System.IO;
using Scentra.PanelesVR.Interactions;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Scentra.PanelesVR.EditorTools.TrainingAuthoring
{
    public static class XRPrefabArchitectureGenerator
    {
        [MenuItem("Scentra/XR/Create Base XR Prefab Set")]
        public static void CreateBasePrefabSet()
        {
            CreateToolBase();
            CreateSnapZoneBase();
            CreateSocketBase();
            CreateCableConnectorBase();
            CreateCableSocketBase();
            CreatePanelInstallTargetBase();
            CreateValidationZoneBase();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void CreateToolBase()
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            obj.name = "PF_Tool_Base";
            obj.transform.localScale = new Vector3(0.05f, 0.25f, 0.05f);
            obj.AddComponent<TrainingObject>();
            obj.AddComponent<Rigidbody>();
            obj.AddComponent<QuestReadyGrabInteractable>();
            obj.AddComponent<InteractableTool>();
            SaveAndDestroy(obj, "Assets/_Project/Prefabs/Training/Tools/PF_Tool_Base.prefab");
        }

        private static void CreateSnapZoneBase()
        {
            var obj = new GameObject("PF_SnapZone_Base");
            var collider = obj.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(0.5f, 0.2f, 0.5f);
            obj.AddComponent<SnapZone>();
            SaveAndDestroy(obj, "Assets/_Project/Prefabs/Training/Mounts/PF_SnapZone_Base.prefab");
        }

        private static void CreateSocketBase()
        {
            var obj = new GameObject("PF_XRSocket_Base");
            var collider = obj.AddComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = 0.2f;
            obj.AddComponent<XRSocketInteractor>();
            obj.AddComponent<TrainingSocketInteractor>();
            SaveAndDestroy(obj, "Assets/_Project/Prefabs/XR/Interactors/PF_XRSocket_Base.prefab");
        }

        private static void CreateCableConnectorBase()
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obj.name = "PF_CableConnector_Base";
            obj.transform.localScale = Vector3.one * 0.08f;
            obj.AddComponent<TrainingObject>();
            obj.AddComponent<Rigidbody>();
            obj.AddComponent<QuestReadyGrabInteractable>();
            obj.AddComponent<CableConnector>();
            SaveAndDestroy(obj, "Assets/_Project/Prefabs/Training/Cables/PF_CableConnector_Base.prefab");
        }

        private static void CreateCableSocketBase()
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obj.name = "PF_CableSocket_Base";
            obj.transform.localScale = Vector3.one * 0.12f;
            var collider = obj.GetComponent<SphereCollider>();
            collider.isTrigger = true;
            obj.AddComponent<CableSocket>();
            SaveAndDestroy(obj, "Assets/_Project/Prefabs/Training/Cables/PF_CableSocket_Base.prefab");
        }

        private static void CreatePanelInstallTargetBase()
        {
            var obj = new GameObject("PF_PanelInstallTarget_Base");
            var collider = obj.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(1.2f, 0.2f, 0.7f);
            obj.AddComponent<PanelInstallTarget>();
            SaveAndDestroy(obj, "Assets/_Project/Prefabs/Training/SolarPanels/PF_PanelInstallTarget_Base.prefab");
        }

        private static void CreateValidationZoneBase()
        {
            var obj = new GameObject("PF_ValidationZone_Base");
            var collider = obj.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = Vector3.one;
            obj.AddComponent<TriggerValidationZone>();
            SaveAndDestroy(obj, "Assets/_Project/Prefabs/Systems/PF_ValidationZone_Base.prefab");
        }

        private static void SaveAndDestroy(GameObject obj, string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            PrefabUtility.SaveAsPrefabAsset(obj, path);
            Object.DestroyImmediate(obj);
        }
    }
}

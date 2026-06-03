using Scentra.PanelesVR.Interactions;
using Scentra.PanelesVR.Procedure;
using UnityEngine;

namespace Scentra.PanelesVR.TrainingLoop
{
    public sealed class TrainingLoopManager : MonoBehaviour
    {
        [SerializeField] private string panelObjectId = "xr_solarpanel_blender";
        [SerializeField] private float snapZoneTriggerRadius = 0.75f;

        private void Awake()
        {
            EnsureSingletonComponent<PanelPlacementValidator>();
            EnsureSingletonComponent<MultiStepProcedureManager>();
            EnsureSingletonComponent<ProcedureProgressTracker>();
            EnsureSingletonComponent<ScoreUpdateTrigger>();
            EnsureSingletonComponent<VisualFeedbackSystem>();
            EnsureSingletonComponent<ProceduralFeedbackManager>();
        }

        private void Start()
        {
            ConfigureSolarPanels();
            ConfigurePanelSnapZones();
        }

        private void ConfigureSolarPanels()
        {
            foreach (var trainingObject in FindObjectsByType<TrainingObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (trainingObject.ObjectId != panelObjectId && trainingObject.Category != TrainingObjectCategory.SolarPanel)
                    continue;

                if (trainingObject.GetComponent<SolarPanelInteractable>() == null)
                    trainingObject.gameObject.AddComponent<SolarPanelInteractable>();
            }
        }

        private void ConfigurePanelSnapZones()
        {
            foreach (var snapPoint in FindObjectsByType<SnapPoint>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (snapPoint.AcceptedObjectId != panelObjectId)
                    continue;

                var collider = snapPoint.GetComponent<SphereCollider>();
                if (collider == null)
                    collider = snapPoint.gameObject.AddComponent<SphereCollider>();

                collider.isTrigger = true;
                collider.radius = Mathf.Max(collider.radius, snapZoneTriggerRadius);

                if (snapPoint.GetComponent<PanelSnapZone>() == null)
                    snapPoint.gameObject.AddComponent<PanelSnapZone>();
            }
        }

        private void EnsureSingletonComponent<TComponent>() where TComponent : Component
        {
            if (FindFirstObjectByType<TComponent>() != null)
                return;

            gameObject.AddComponent<TComponent>();
        }
    }
}

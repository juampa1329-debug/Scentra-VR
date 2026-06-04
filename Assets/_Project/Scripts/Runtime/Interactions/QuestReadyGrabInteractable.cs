using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Scentra.PanelesVR.Interactions
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(XRGrabInteractable))]
    [RequireComponent(typeof(TrainingObject))]
    [RequireComponent(typeof(XRGrabEventBridge))]
    public sealed class QuestReadyGrabInteractable : MonoBehaviour
    {
        [SerializeField] private float mass = 1f;
        [SerializeField] private bool useContinuousCollision;

        private void Reset()
        {
            Configure();
        }

        private void Awake()
        {
            Configure();
        }

        private void Configure()
        {
            var body = GetComponent<Rigidbody>();
            body.mass = mass;
            body.useGravity = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = useContinuousCollision
                ? CollisionDetectionMode.ContinuousSpeculative
                : CollisionDetectionMode.Discrete;
            body.maxAngularVelocity = 6f;

            var grab = GetComponent<XRGrabInteractable>();
            grab.throwOnDetach = true;
        }
    }
}

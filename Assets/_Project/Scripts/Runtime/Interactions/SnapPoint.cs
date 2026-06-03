using UnityEngine;

namespace Scentra.PanelesVR.Interactions
{
    public sealed class SnapPoint : MonoBehaviour
    {
        [SerializeField] private string snapPointId = "snap_point";
        [SerializeField] private string acceptedObjectId = "training_object";

        public string SnapPointId => snapPointId;
        public string AcceptedObjectId => acceptedObjectId;
        public Pose Pose => new(transform.position, transform.rotation);
    }
}

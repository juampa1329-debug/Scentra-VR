using UnityEngine;

namespace Scentra.PanelesVR.XR
{
    public sealed class XRInteractionLayerManager : MonoBehaviour
    {
        [SerializeField] private string rigId = "quest_xr_origin";

        public string RigId => rigId;
    }
}

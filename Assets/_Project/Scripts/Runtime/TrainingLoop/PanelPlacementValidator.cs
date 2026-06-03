using Scentra.PanelesVR.Interactions;
using UnityEngine;

namespace Scentra.PanelesVR.TrainingLoop
{
    public sealed class PanelPlacementValidator : MonoBehaviour
    {
        [SerializeField] private float maxPositionErrorMeters = 0.08f;
        [SerializeField] private float maxAngleErrorDegrees = 12f;

        public PlacementEvent Validate(TrainingObject panel, SnapPoint snapPoint, bool sequenceValid)
        {
            var placement = new PlacementEvent
            {
                PanelObjectId = panel != null ? panel.ObjectId : string.Empty,
                SnapZoneId = snapPoint != null ? snapPoint.SnapPointId : string.Empty,
                SequenceValid = sequenceValid
            };

            if (panel == null || snapPoint == null)
            {
                placement.ErrorCode = "panel_outside_zone";
                return placement;
            }

            placement.PositionErrorMeters = Vector3.Distance(panel.transform.position, snapPoint.transform.position);
            placement.AngleErrorDegrees = Quaternion.Angle(panel.transform.rotation, snapPoint.transform.rotation);

            var correctPanel = panel.ObjectId == snapPoint.AcceptedObjectId;
            var aligned = placement.PositionErrorMeters <= maxPositionErrorMeters &&
                          placement.AngleErrorDegrees <= maxAngleErrorDegrees;

            placement.Correct = correctPanel && aligned && sequenceValid;
            if (!correctPanel)
                placement.ErrorCode = "wrong_panel_object";
            else if (!sequenceValid)
                placement.ErrorCode = "incorrect_installation_sequence";
            else if (!aligned)
                placement.ErrorCode = placement.PositionErrorMeters > maxPositionErrorMeters ? "panel_outside_zone" : "panel_misaligned";

            return placement;
        }
    }
}

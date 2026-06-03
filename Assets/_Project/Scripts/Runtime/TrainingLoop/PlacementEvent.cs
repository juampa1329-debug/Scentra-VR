using System;
using System.Collections.Generic;

namespace Scentra.PanelesVR.TrainingLoop
{
    [Serializable]
    public sealed class PlacementEvent
    {
        public string PanelObjectId;
        public string SnapZoneId;
        public bool Correct;
        public string ErrorCode;
        public float PositionErrorMeters;
        public float AngleErrorDegrees;
        public bool SequenceValid;

        public Dictionary<string, string> ToMetadata()
        {
            return new Dictionary<string, string>
            {
                { "snap_zone_id", SnapZoneId },
                { "position_error_m", PositionErrorMeters.ToString("0.000") },
                { "angle_error_deg", AngleErrorDegrees.ToString("0.0") },
                { "sequence_valid", SequenceValid.ToString() }
            };
        }
    }
}

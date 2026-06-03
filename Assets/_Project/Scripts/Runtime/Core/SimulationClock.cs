using UnityEngine;

namespace Scentra.PanelesVR.Core
{
    public sealed class SimulationClock : MonoBehaviour
    {
        private float _startTime;

        public float ElapsedSeconds => Time.time - _startTime;

        private void Awake()
        {
            _startTime = Time.time;
        }
    }
}

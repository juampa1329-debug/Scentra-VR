using System.Collections.Generic;

namespace Scentra.PanelesVR.Safety
{
    public sealed class SafetyScoringEngine
    {
        private const float MinorPenalty = 5f;
        private const float CriticalPenalty = 20f;
        private readonly List<SafetyValidationResult> _violations = new();

        public float CurrentScore { get; private set; } = 100f;
        public int ViolationCount => _violations.Count;
        public int CriticalViolationCount { get; private set; }

        public void Register(SafetyValidationResult result)
        {
            if (result.Safe)
                return;

            _violations.Add(result);
            if (result.Critical)
                CriticalViolationCount++;

            CurrentScore = UnityEngine.Mathf.Clamp(
                CurrentScore - (result.Critical ? CriticalPenalty : MinorPenalty),
                0f,
                100f);
        }
    }
}

namespace Scentra.PanelesVR.Tools
{
    public sealed class ToolUsageEvaluator
    {
        private const float WrongToolPenalty = 12f;
        private const float UnsafeHandlingPenalty = 8f;

        public int CorrectUses { get; private set; }
        public int IncorrectUses { get; private set; }
        public int UnsafeUses { get; private set; }
        public float ToolScore { get; private set; } = 100f;

        public void RegisterToolUse(bool correct)
        {
            if (correct)
            {
                CorrectUses++;
                return;
            }

            IncorrectUses++;
            ToolScore = UnityEngine.Mathf.Clamp(ToolScore - WrongToolPenalty, 0f, 100f);
        }

        public void RegisterUnsafeHandling()
        {
            UnsafeUses++;
            ToolScore = UnityEngine.Mathf.Clamp(ToolScore - UnsafeHandlingPenalty, 0f, 100f);
        }
    }
}

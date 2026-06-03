namespace Scentra.PanelesVR.Assessment
{
    public static class ScoreMath
    {
        public static float ClampScore(float value)
        {
            if (value < 0f)
                return 0f;
            if (value > 100f)
                return 100f;
            return value;
        }
    }
}

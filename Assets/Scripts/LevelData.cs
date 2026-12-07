public static class LevelData
{
    public static int GetAuthenticCount(int level)
    {
        return 3 + 2 * UnityEngine.Mathf.Clamp(level, 1, 3);
    }

    public static int GetFakeCount(int level)
    {
        int safeLevel = UnityEngine.Mathf.Clamp(level, 1, 3);
        // Level 1 needs three copies so the third-error defeat rule can be reached.
        if (safeLevel == 1) return 3;
        return 2 * safeLevel;
    }

    public static float GetTimeLimit(int level)
    {
        switch (UnityEngine.Mathf.Clamp(level, 1, 3))
        {
            case 1: return 45f;
            case 2: return 30f;
            default: return 20f;
        }
    }
}

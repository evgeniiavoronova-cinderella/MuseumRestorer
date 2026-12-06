public static class LevelData
{
    public static int GetAuthenticCount(int level)
    {
        return 3 + 2 * UnityEngine.Mathf.Clamp(level, 1, 3);
    }

    public static int GetFakeCount(int level)
    {
        return 2 * UnityEngine.Mathf.Clamp(level, 1, 3);
    }
}

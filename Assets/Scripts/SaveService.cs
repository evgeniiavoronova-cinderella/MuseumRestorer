using UnityEngine;

public static class SaveService
{
    private const string UnlockedLevelKey = "MR_Unlocked";
    private const string VolumeKey = "MR_Volume";

    public static int GetUnlockedLevel()
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(UnlockedLevelKey, 1), 1, 3);
    }

    public static void SetUnlockedLevel(int level)
    {
        PlayerPrefs.SetInt(UnlockedLevelKey, Mathf.Clamp(level, 1, 3));
        PlayerPrefs.Save();
    }

    public static int GetBestScore(int level)
    {
        return PlayerPrefs.GetInt("MR_Best_" + level, 0);
    }

    public static int SaveBestScore(int level, int score)
    {
        int best = Mathf.Max(GetBestScore(level), score);
        PlayerPrefs.SetInt("MR_Best_" + level, best);
        PlayerPrefs.Save();
        return best;
    }

    private const string TutorialSeenKey = "MR_TutorialSeen";

    public static bool HasSeenTutorial()
    {
        return PlayerPrefs.GetInt(TutorialSeenKey, 0) == 1;
    }

    public static void SetTutorialSeen()
    {
        PlayerPrefs.SetInt(TutorialSeenKey, 1);
        PlayerPrefs.Save();
    }

    public static float GetVolume()
    {
        return Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 0.8f));
    }

    public static void SetVolume(float value)
    {
        PlayerPrefs.SetFloat(VolumeKey, Mathf.Clamp01(value));
        PlayerPrefs.Save();
    }
}

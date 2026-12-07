using UnityEngine;

public static class SaveService
{
    private const string UnlockedLevelKey = "MR_Unlocked";
    private const string VolumeKey = "MR_Volume";
    private const string CharacterColorKey = "MR_CharacterColor";
    private const string CharacterGenderKey = "MR_CharacterGender";

    public static int GetCharacterColor() => Mathf.Clamp(PlayerPrefs.GetInt(CharacterColorKey, 0), 0, 2);
    public static void SetCharacterColor(int value) { PlayerPrefs.SetInt(CharacterColorKey, Mathf.Clamp(value, 0, 2)); PlayerPrefs.Save(); }
    public static int GetCharacterGender() => Mathf.Clamp(PlayerPrefs.GetInt(CharacterGenderKey, 0), 0, 1);
    public static void SetCharacterGender(int value) { PlayerPrefs.SetInt(CharacterGenderKey, Mathf.Clamp(value, 0, 1)); PlayerPrefs.Save(); }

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


    // Bonus points and collected items belong only to the current play session.
    private static int sessionBonusPoints = 0;
    private static string sessionCollection = "";

    public static void ResetSessionProgress()
    {
        sessionBonusPoints = 0;
        sessionCollection = "";
    }

    public static int GetBonusPoints() { return sessionBonusPoints; }

    public static void AddBonusPoints(int amount)
    {
        sessionBonusPoints = Mathf.Max(0, sessionBonusPoints + amount);
    }

    public static bool SpendBonusPoints(int amount)
    {
        if (amount < 0 || GetBonusPoints() < amount) return false;
        sessionBonusPoints -= amount;
        return true;
    }

    public static string GetCollection()
    {
        return sessionCollection;
    }

    public static bool AddCollectionItem(string itemId)
    {
        string current = GetCollection();
        string[] entries = current.Split(new char[] { '|' }, System.StringSplitOptions.RemoveEmptyEntries);
        foreach (string entry in entries) if (entry == itemId) return false;
        sessionCollection = string.IsNullOrEmpty(current) ? itemId : current + "|" + itemId;
        return true;
    }

    public static int GetCollectionCount()
    {
        return GetCollection().Split(new char[] { '|' }, System.StringSplitOptions.RemoveEmptyEntries).Length;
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

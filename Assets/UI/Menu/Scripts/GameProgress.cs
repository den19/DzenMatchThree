using UnityEngine;

/// <summary>
/// Local gameplay progress and statistics persisted via PlayerPrefs.
/// </summary>
public static class GameProgress
{
    const string GamesPlayedKey = "StatsGamesPlayed";
    const string BestScoreKey = "StatsBestScore";
    const string TotalMatchesKey = "StatsTotalMatches";
    const string LevelsClearedMaskKey = "StatsLevelsClearedMask";
    const string HighestUnlockedKey = "StatsHighestUnlocked";
    const string LastPlayedLevelKey = "StatsLastPlayedLevel";

    public const int LevelCount = 10;

    public static int GamesPlayed
    {
        get => PlayerPrefs.GetInt(GamesPlayedKey, 0);
        private set
        {
            PlayerPrefs.SetInt(GamesPlayedKey, Mathf.Max(0, value));
            PlayerPrefs.Save();
        }
    }

    public static int BestScore
    {
        get => PlayerPrefs.GetInt(BestScoreKey, 0);
        private set
        {
            PlayerPrefs.SetInt(BestScoreKey, Mathf.Max(0, value));
            PlayerPrefs.Save();
        }
    }

    public static int TotalMatches
    {
        get => PlayerPrefs.GetInt(TotalMatchesKey, 0);
        private set
        {
            PlayerPrefs.SetInt(TotalMatchesKey, Mathf.Max(0, value));
            PlayerPrefs.Save();
        }
    }

    public static int HighestUnlockedLevel
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt(HighestUnlockedKey, 0), 0, LevelCount - 1);
        private set
        {
            PlayerPrefs.SetInt(HighestUnlockedKey, Mathf.Clamp(value, 0, LevelCount - 1));
            PlayerPrefs.Save();
        }
    }

    public static int LastPlayedLevel
    {
        get => Mathf.Clamp(PlayerPrefs.GetInt(LastPlayedLevelKey, 0), 0, LevelCount - 1);
        private set
        {
            PlayerPrefs.SetInt(LastPlayedLevelKey, Mathf.Clamp(value, 0, LevelCount - 1));
            PlayerPrefs.Save();
        }
    }

    public static bool IsLevelUnlocked(int levelIndex)
    {
        return levelIndex >= 0 && levelIndex <= HighestUnlockedLevel;
    }

    public static bool IsLevelCleared(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= LevelCount)
        {
            return false;
        }

        int mask = PlayerPrefs.GetInt(LevelsClearedMaskKey, 0);
        return (mask & (1 << levelIndex)) != 0;
    }

    public static int ClearedLevelCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < LevelCount; i++)
            {
                if (IsLevelCleared(i))
                {
                    count++;
                }
            }

            return count;
        }
    }

    public static void RecordGameStarted(int levelIndex)
    {
        GamesPlayed = GamesPlayed + 1;
        LastPlayedLevel = levelIndex;
    }

    public static void RecordScore(int score)
    {
        if (score > BestScore)
        {
            BestScore = score;
        }
    }

    public static void RecordMatch()
    {
        TotalMatches = TotalMatches + 1;
    }

    public static void RecordLevelCompleted(int levelIndex, int score)
    {
        RecordScore(score);

        int mask = PlayerPrefs.GetInt(LevelsClearedMaskKey, 0);
        mask |= 1 << levelIndex;
        PlayerPrefs.SetInt(LevelsClearedMaskKey, mask);
        PlayerPrefs.Save();

        if (levelIndex + 1 < LevelCount)
        {
            HighestUnlockedLevel = Mathf.Max(HighestUnlockedLevel, levelIndex + 1);
        }
    }
}

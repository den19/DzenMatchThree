using UnityEngine;

/// <summary>
/// Game settings persisted via PlayerPrefs.
/// </summary>
public static class GameSettings
{
    const string SoundKey = "SoundEnabled";
    const string VibrationKey = "VibrationEnabled";
    const string DifficultyKey = "Difficulty";

    public const int DifficultyEasy = 0;
    public const int DifficultyMedium = 1;
    public const int DifficultyHard = 2;

    public static bool SoundEnabled
    {
        get => PlayerPrefs.GetInt(SoundKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(SoundKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public static bool VibrationEnabled
    {
        get => PlayerPrefs.GetInt(VibrationKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(VibrationKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public static int Difficulty
    {
        get => PlayerPrefs.GetInt(DifficultyKey, DifficultyMedium);
        set
        {
            PlayerPrefs.SetInt(DifficultyKey, Mathf.Clamp(value, DifficultyEasy, DifficultyHard));
            PlayerPrefs.Save();
        }
    }

    public static string GetDifficultyLabel(int difficulty)
    {
        switch (difficulty)
        {
            case DifficultyEasy: return "Easy";
            case DifficultyHard: return "Hard";
            default: return "Medium";
        }
    }

    public static int ApplyDifficultyToScoreThreshold(int baseThreshold)
    {
        switch (Difficulty)
        {
            case DifficultyEasy:
                return Mathf.RoundToInt(baseThreshold * 0.85f);
            case DifficultyHard:
                return Mathf.RoundToInt(baseThreshold * 1.15f);
            default:
                return baseThreshold;
        }
    }
}

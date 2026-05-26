using UnityEngine;

/// <summary>
/// Game settings persisted via PlayerPrefs.
/// </summary>
public static class GameSettings
{
    const string SoundKey = "SoundEnabled";
    const string MasterVolumeKey = "MasterVolume";
    const string VibrationModeKey = "VibrationMode";
    const string LegacyVibrationKey = "VibrationEnabled";
    const string DifficultyKey = "Difficulty";

    public const int VibrationModeOff = 0;
    public const int VibrationModeOn = 1;
    public const int VibrationModeCount = 9;

    public const int DifficultyEasy = 0;
    public const int DifficultyMedium = 1;
    public const int DifficultyHard = 2;

    public static readonly string[] VibrationModeLabels =
    {
        "Off",
        "On",
        "1 second",
        "2 seconds",
        "5 seconds",
        "10 seconds",
        "20 seconds",
        "40 seconds",
        "80 seconds"
    };

    public static bool SoundEnabled
    {
        get => PlayerPrefs.GetInt(SoundKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(SoundKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public static float MasterVolume
    {
        get => Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumeKey, 1f));
        set
        {
            PlayerPrefs.SetFloat(MasterVolumeKey, Mathf.Clamp01(value));
            PlayerPrefs.Save();
        }
    }

    public static float GetEffectiveVolume()
    {
        return SoundEnabled ? MasterVolume : 0f;
    }

    /// <summary>Placeholder until a separate music volume setting is added.</summary>
    public static float GetMusicVolume()
    {
        return GetEffectiveVolume();
    }

    public static int VibrationMode
    {
        get => ReadVibrationMode();
        set
        {
            PlayerPrefs.SetInt(VibrationModeKey, Mathf.Clamp(value, VibrationModeOff, VibrationModeCount - 1));
            PlayerPrefs.Save();
        }
    }

    public static bool VibrationEnabled => GetVibrationDurationSeconds() > 0f;

    public static int Difficulty
    {
        get => PlayerPrefs.GetInt(DifficultyKey, DifficultyMedium);
        set
        {
            PlayerPrefs.SetInt(DifficultyKey, Mathf.Clamp(value, DifficultyEasy, DifficultyHard));
            PlayerPrefs.Save();
        }
    }

    static int ReadVibrationMode()
    {
        if (PlayerPrefs.HasKey(VibrationModeKey))
        {
            return Mathf.Clamp(PlayerPrefs.GetInt(VibrationModeKey, VibrationModeOn), VibrationModeOff, VibrationModeCount - 1);
        }

        if (PlayerPrefs.HasKey(LegacyVibrationKey))
        {
            int mode = PlayerPrefs.GetInt(LegacyVibrationKey, 1) == 0 ? VibrationModeOff : VibrationModeOn;
            PlayerPrefs.SetInt(VibrationModeKey, mode);
            PlayerPrefs.DeleteKey(LegacyVibrationKey);
            PlayerPrefs.Save();
            return mode;
        }

        return VibrationModeOn;
    }

    public static float GetVibrationDurationSeconds()
    {
        switch (VibrationMode)
        {
            case VibrationModeOff:
                return 0f;
            case VibrationModeOn:
                return 0.5f;
            case 2:
                return 1f;
            case 3:
                return 2f;
            case 4:
                return 5f;
            case 5:
                return 10f;
            case 6:
                return 20f;
            case 7:
                return 40f;
            case 8:
                return 80f;
            default:
                return 0.5f;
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

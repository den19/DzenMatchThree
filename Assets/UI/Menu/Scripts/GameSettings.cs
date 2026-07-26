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

    public const float MaxVibrationDurationSeconds = 2f;

    public const int VibrationModeOff = 0;
    public const int VibrationModeOn = 1;
    public const int VibrationModeCount = 4;

    public const int DifficultyEasy = 0;
    public const int DifficultyMedium = 1;
    public const int DifficultyHard = 2;

    public static readonly string[] VibrationModeLabels = MenuRu.VibrationModeLabels;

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
            int stored = PlayerPrefs.GetInt(VibrationModeKey, VibrationModeOn);
            // Collapse legacy long-duration modes (5–80s) into the 2s cap option.
            if (stored >= VibrationModeCount)
            {
                stored = VibrationModeCount - 1;
                PlayerPrefs.SetInt(VibrationModeKey, stored);
                PlayerPrefs.Save();
            }

            return Mathf.Clamp(stored, VibrationModeOff, VibrationModeCount - 1);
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
        float duration;
        switch (VibrationMode)
        {
            case VibrationModeOff:
                duration = 0f;
                break;
            case VibrationModeOn:
                duration = 0.5f;
                break;
            case 2:
                duration = 1f;
                break;
            case 3:
                duration = 2f;
                break;
            default:
                duration = 0.5f;
                break;
        }

        return Mathf.Min(duration, MaxVibrationDurationSeconds);
    }

    public static string GetDifficultyLabel(int difficulty)
    {
        switch (difficulty)
        {
            case DifficultyEasy: return MenuRu.Easy;
            case DifficultyHard: return MenuRu.Hard;
            default: return MenuRu.Medium;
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

using System;
using System.Text;
using UnityEngine;

/// <summary>
/// Player display name and internal id for local profile and future server sync.
/// </summary>
public static class GameProfile
{
    const string DisplayNameKey = "PlayerDisplayName";
    const string PlayerIdKey = "PlayerId";
    const string NameSetupCompleteKey = "PlayerNameSetupComplete";

    const int MinNameLength = 3;
    const int MaxNameLength = 16;
    const int PlayerIdLength = 8;

    public static bool HasDisplayName =>
        PlayerPrefs.GetInt(NameSetupCompleteKey, 0) == 1 && !string.IsNullOrWhiteSpace(DisplayName);

    public static string DisplayName
    {
        get => PlayerPrefs.GetString(DisplayNameKey, string.Empty);
        set
        {
            string trimmed = NormalizeName(value);
            PlayerPrefs.SetString(DisplayNameKey, trimmed);
            PlayerPrefs.SetInt(NameSetupCompleteKey, string.IsNullOrEmpty(trimmed) ? 0 : 1);
            PlayerPrefs.Save();
        }
    }

    public static string PlayerId
    {
        get
        {
            if (!PlayerPrefs.HasKey(PlayerIdKey))
            {
                PlayerPrefs.SetString(PlayerIdKey, GeneratePlayerId());
                PlayerPrefs.Save();
            }

            return PlayerPrefs.GetString(PlayerIdKey, string.Empty);
        }
    }

    public static bool TrySetDisplayName(string value, out string error)
    {
        string trimmed = NormalizeName(value);
        if (trimmed.Length < MinNameLength)
        {
            error = $"Имя должно быть не короче {MinNameLength} символов.";
            return false;
        }

        if (trimmed.Length > MaxNameLength)
        {
            error = $"Имя должно быть не длиннее {MaxNameLength} символов.";
            return false;
        }

        DisplayName = trimmed;
        error = null;
        return true;
    }

    static string NormalizeName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        return value.Trim();
    }

    static string GeneratePlayerId()
    {
        const string alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var builder = new StringBuilder(PlayerIdLength);
        byte[] bytes = Guid.NewGuid().ToByteArray();
        for (int i = 0; i < PlayerIdLength; i++)
        {
            builder.Append(alphabet[bytes[i % bytes.Length] % alphabet.Length]);
        }

        return builder.ToString();
    }
}

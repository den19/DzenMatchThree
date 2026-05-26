using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Upgrades SettingsMenu from On/Off vibration toggles to the vibration dropdown.
/// </summary>
[InitializeOnLoad]
public static class MenuSettingsSceneUpgrader
{
    const string SettingsScenePath = "Assets/UI/Menu/Scenes/SettingsMenu.unity";
    const string SessionKey = "MenuSettingsVibrationDropdownUpgraded_v3";

    static MenuSettingsSceneUpgrader()
    {
        EditorApplication.delayCall += TryAutoUpgrade;
    }

    [MenuItem("Tools/Menu/Upgrade Settings Vibration Dropdown")]
    public static void UpgradeFromMenu()
    {
        UpgradeIfNeeded(force: true);
    }

    static void TryAutoUpgrade()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        UpgradeIfNeeded(force: false);
    }

    static void UpgradeIfNeeded(bool force)
    {
        if (!force && SessionState.GetBool(SessionKey, false))
        {
            return;
        }

        if (!File.Exists(SettingsScenePath))
        {
            return;
        }

        if (!force && !SceneNeedsUpgrade())
        {
            SessionState.SetBool(SessionKey, true);
            return;
        }

        MenuScenesBuilder.BuildSettingsMenuOnly();
        SessionState.SetBool(SessionKey, true);
    }

    static bool SceneNeedsUpgrade()
    {
        string yaml = File.ReadAllText(SettingsScenePath);
        return yaml.Contains("vibrationOnButton:")
            || !yaml.Contains("vibrationDropdown:")
            || !yaml.Contains("RectMask2D")
            || yaml.Contains("m_PreferredHeight: 40");
    }
}

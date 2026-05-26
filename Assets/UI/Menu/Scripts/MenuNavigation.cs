using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Central navigation helpers for menu scenes.
/// </summary>
public static class MenuNavigation
{
    public const string MainMenu = "MainMenu";
    public const string LevelSelect = "LevelSelectMenu";
    public const string Settings = "SettingsMenu";
    public const string About = "AboutMenu";
    public const string Achievements = "AchievementsMenu";
    public const string Statistics = "StatisticsMenu";

    public static void GoTo(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("MenuNavigation.GoTo: scene name is empty.");
            return;
        }

        if (MenuTransition.Instance != null)
        {
            MenuTransition.LoadScene(sceneName);
            return;
        }

        MenuAudio.PlayNavigate();
        SceneManager.LoadScene(sceneName);
    }

    public static void GoToMainMenu() => GoTo(MainMenu);

    public static void GoToLevelSelect() => GoTo(LevelSelect);

    public static void GoToSettings() => GoTo(Settings);

    public static void GoToAbout() => GoTo(About);

    public static void GoToAchievements() => GoTo(Achievements);

    public static void GoToStatistics() => GoTo(Statistics);

    public static void RequestPlay()
    {
        if (!GameProfile.HasDisplayName)
        {
            MenuPlayerNamePrompt prompt = Object.FindFirstObjectByType<MenuPlayerNamePrompt>();
            if (prompt != null)
            {
                prompt.Show(GoToLevelSelect);
                return;
            }

            Debug.LogWarning("MenuNavigation.RequestPlay: name prompt missing, opening level select.");
        }

        GoToLevelSelect();
    }

    public static void StartLevel(int levelIndex)
    {
        if (!GameProgress.IsLevelUnlocked(levelIndex))
        {
            Debug.LogWarning("MenuNavigation.StartLevel: level is locked: " + levelIndex);
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("MenuNavigation.StartLevel: GameManager.Instance is null.");
            return;
        }

        MenuTransition.FadeOutThen(() => GameManager.Instance.LoadLevel(levelIndex));
    }

    public static void Quit()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitGame();
            return;
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

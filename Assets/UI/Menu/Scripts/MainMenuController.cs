using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Row 1")]
    public Button playButton;
    public Button settingsButton;
    public Button quitButton;

    [Header("Row 2")]
    public Button aboutButton;
    public Button achievementsButton;
    public Button statisticsButton;

    [Header("First Play")]
    public MenuPlayerNamePrompt playerNamePrompt;

    void Start()
    {
        AutoBindIfNeeded();

        Bind(playButton, MenuNavigation.RequestPlay);
        Bind(settingsButton, MenuNavigation.GoToSettings);
        Bind(quitButton, MenuNavigation.Quit);
        Bind(aboutButton, MenuNavigation.GoToAbout);
        Bind(achievementsButton, MenuNavigation.GoToAchievements);
        Bind(statisticsButton, MenuNavigation.GoToStatistics);

        StatsSyncCoordinator.TrySync();
    }

    void AutoBindIfNeeded()
    {
        playButton ??= FindButton("BtnPlay");
        settingsButton ??= FindButton("BtnSettings");
        quitButton ??= FindButton("BtnQuit");
        aboutButton ??= FindButton("BtnAbout");
        achievementsButton ??= FindButton("BtnAchievements");
        statisticsButton ??= FindButton("BtnStatistics");
        playerNamePrompt ??= FindFirstObjectByType<MenuPlayerNamePrompt>();
        if (playerNamePrompt == null)
        {
            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas != null)
            {
                playerNamePrompt = canvas.gameObject.GetComponent<MenuPlayerNamePrompt>();
                if (playerNamePrompt == null)
                {
                    playerNamePrompt = canvas.gameObject.AddComponent<MenuPlayerNamePrompt>();
                }
            }
        }
    }

    static Button FindButton(string objectName)
    {
        var go = GameObject.Find(objectName);
        return go != null ? go.GetComponent<Button>() : null;
    }

    static void Bind(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null)
        {
            Debug.LogWarning("MainMenuController: a button reference is missing.");
            return;
        }

        button.onClick.AddListener(action);
    }
}

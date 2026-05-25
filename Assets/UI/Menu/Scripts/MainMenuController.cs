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

    void Start()
    {
        AutoBindIfNeeded();

        Bind(playButton, MenuNavigation.StartGame);
        Bind(settingsButton, MenuNavigation.GoToSettings);
        Bind(quitButton, MenuNavigation.Quit);
        Bind(aboutButton, MenuNavigation.GoToAbout);
        Bind(achievementsButton, MenuNavigation.GoToAchievements);
        Bind(statisticsButton, MenuNavigation.GoToStatistics);
    }

    void AutoBindIfNeeded()
    {
        playButton ??= FindButton("BtnPlay");
        settingsButton ??= FindButton("BtnSettings");
        quitButton ??= FindButton("BtnQuit");
        aboutButton ??= FindButton("BtnAbout");
        achievementsButton ??= FindButton("BtnAchievements");
        statisticsButton ??= FindButton("BtnStatistics");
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

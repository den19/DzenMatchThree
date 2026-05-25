using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuSettingsController : MonoBehaviour
{
    [Header("Sound")]
    public Button soundOnButton;
    public Button soundOffButton;
    public GameObject soundOnLine;
    public GameObject soundOffLine;

    [Header("Vibration")]
    public Button vibrationOnButton;
    public Button vibrationOffButton;
    public GameObject vibrationOnLine;
    public GameObject vibrationOffLine;

    [Header("Difficulty")]
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;
    public GameObject easyLine;
    public GameObject mediumLine;
    public GameObject hardLine;

    void Start()
    {
        Bind(soundOnButton, () => SetSound(true));
        Bind(soundOffButton, () => SetSound(false));
        Bind(vibrationOnButton, () => SetVibration(true));
        Bind(vibrationOffButton, () => SetVibration(false));
        Bind(easyButton, () => SetDifficulty(GameSettings.DifficultyEasy));
        Bind(mediumButton, () => SetDifficulty(GameSettings.DifficultyMedium));
        Bind(hardButton, () => SetDifficulty(GameSettings.DifficultyHard));
        RefreshUi();
    }

    static void Bind(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
        {
            button.onClick.AddListener(action);
        }
    }

    void SetSound(bool enabled)
    {
        GameSettings.SoundEnabled = enabled;
        RefreshUi();
    }

    void SetVibration(bool enabled)
    {
        GameSettings.VibrationEnabled = enabled;
        RefreshUi();
    }

    void SetDifficulty(int difficulty)
    {
        GameSettings.Difficulty = difficulty;
        RefreshUi();
    }

    void RefreshUi()
    {
        SetToggleLines(soundOnLine, soundOffLine, GameSettings.SoundEnabled);
        SetToggleLines(vibrationOnLine, vibrationOffLine, GameSettings.VibrationEnabled);

        SetChoiceLines(
            easyLine,
            mediumLine,
            hardLine,
            GameSettings.Difficulty);
    }

    static void SetToggleLines(GameObject onLine, GameObject offLine, bool enabled)
    {
        if (onLine != null)
        {
            onLine.SetActive(enabled);
        }

        if (offLine != null)
        {
            offLine.SetActive(!enabled);
        }
    }

    static void SetChoiceLines(GameObject easy, GameObject medium, GameObject hard, int selected)
    {
        if (easy != null)
        {
            easy.SetActive(selected == GameSettings.DifficultyEasy);
        }

        if (medium != null)
        {
            medium.SetActive(selected == GameSettings.DifficultyMedium);
        }

        if (hard != null)
        {
            hard.SetActive(selected == GameSettings.DifficultyHard);
        }
    }
}

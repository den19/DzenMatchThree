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
    public TMP_Dropdown vibrationDropdown;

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
        Bind(easyButton, () => SetDifficulty(GameSettings.DifficultyEasy));
        Bind(mediumButton, () => SetDifficulty(GameSettings.DifficultyMedium));
        Bind(hardButton, () => SetDifficulty(GameSettings.DifficultyHard));

        if (vibrationDropdown != null)
        {
            vibrationDropdown.onValueChanged.AddListener(SetVibrationMode);
            StyleVibrationDropdown();
        }

        RefreshUi();
    }

    void StyleVibrationDropdown()
    {
        if (vibrationDropdown.captionText != null)
        {
            MenuUiFonts.ApplyToText(vibrationDropdown.captionText);
            vibrationDropdown.captionText.color = new Color(0.08f, 0.1f, 0.16f, 1f);
        }

        if (vibrationDropdown.itemText != null)
        {
            MenuUiFonts.ApplyToText(vibrationDropdown.itemText);
            vibrationDropdown.itemText.color = Color.white;
        }
    }

    void OnDestroy()
    {
        if (vibrationDropdown != null)
        {
            vibrationDropdown.onValueChanged.RemoveListener(SetVibrationMode);
        }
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

    void SetVibrationMode(int mode)
    {
        GameSettings.VibrationMode = mode;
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

        if (vibrationDropdown != null)
        {
            vibrationDropdown.SetValueWithoutNotify(GameSettings.VibrationMode);
            vibrationDropdown.RefreshShownValue();
        }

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

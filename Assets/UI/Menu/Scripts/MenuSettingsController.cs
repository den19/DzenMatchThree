using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuSettingsController : MonoBehaviour
{
    static readonly Color VolumeDisabledColor = new Color(0.45f, 0.45f, 0.45f, 0.55f);

    [Header("Sound")]
    public Button soundOnButton;
    public Button soundOffButton;
    public GameObject soundOnLine;
    public GameObject soundOffLine;
    public Slider volumeSlider;
    public TMP_Text volumeValueLabel;
    public CanvasGroup volumeSliderGroup;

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

        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }

        if (vibrationDropdown != null)
        {
            vibrationDropdown.onValueChanged.AddListener(SetVibrationMode);
            StyleVibrationDropdown();
        }

        StyleVolumeControls();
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

    void StyleVolumeControls()
    {
        if (volumeValueLabel != null)
        {
            MenuUiFonts.ApplyToText(volumeValueLabel);
        }
    }

    void OnDestroy()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
        }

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

    void SetMasterVolume(float value)
    {
        GameSettings.MasterVolume = value;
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

        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
            volumeSlider.interactable = GameSettings.SoundEnabled;
        }

        if (volumeSliderGroup != null)
        {
            volumeSliderGroup.alpha = GameSettings.SoundEnabled ? 1f : 0.45f;
            volumeSliderGroup.interactable = GameSettings.SoundEnabled;
            volumeSliderGroup.blocksRaycasts = GameSettings.SoundEnabled;
        }

        if (volumeValueLabel != null)
        {
            volumeValueLabel.text = Mathf.RoundToInt(GameSettings.MasterVolume * 100f) + "%";
            volumeValueLabel.color = GameSettings.SoundEnabled ? Color.white : VolumeDisabledColor;
        }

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

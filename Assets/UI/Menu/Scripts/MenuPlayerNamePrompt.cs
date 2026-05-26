using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mandatory first-play name entry dialog on MainMenu.
/// </summary>
public class MenuPlayerNamePrompt : MonoBehaviour
{
    [SerializeField] Canvas rootCanvas;
    [SerializeField] GameObject dialogRoot;
    [SerializeField] TMP_InputField nameInput;
    [SerializeField] TMP_Text errorLabel;
    [SerializeField] Button confirmButton;

    Action onConfirmed;

    void Awake()
    {
        if (dialogRoot == null)
        {
            BuildDialog();
        }

        HideImmediate();
        if (confirmButton != null)
        {
            confirmButton.onClick.AddListener(Confirm);
        }
    }

    public void Show(Action confirmedCallback)
    {
        onConfirmed = confirmedCallback;
        if (dialogRoot != null)
        {
            dialogRoot.SetActive(true);
        }

        if (nameInput != null)
        {
            nameInput.text = GameProfile.DisplayName;
            nameInput.Select();
            nameInput.ActivateInputField();
        }

        if (errorLabel != null)
        {
            errorLabel.text = string.Empty;
        }
    }

    void Confirm()
    {
        string value = nameInput != null ? nameInput.text : string.Empty;
        if (!GameProfile.TrySetDisplayName(value, out string error))
        {
            if (errorLabel != null)
            {
                errorLabel.text = error;
            }

            return;
        }

        HideImmediate();
        onConfirmed?.Invoke();
        onConfirmed = null;
    }

    void HideImmediate()
    {
        if (dialogRoot != null)
        {
            dialogRoot.SetActive(false);
        }
    }

    void BuildDialog()
    {
        rootCanvas = GetComponentInParent<Canvas>();
        if (rootCanvas == null)
        {
            rootCanvas = FindFirstObjectByType<Canvas>();
        }

        if (rootCanvas == null)
        {
            Debug.LogError("MenuPlayerNamePrompt: Canvas not found.");
            return;
        }

        dialogRoot = new GameObject("PlayerNameDialog", typeof(RectTransform));
        dialogRoot.transform.SetParent(rootCanvas.transform, false);
        dialogRoot.transform.SetAsLastSibling();

        RectTransform dialogRect = dialogRoot.GetComponent<RectTransform>();
        dialogRect.anchorMin = Vector2.zero;
        dialogRect.anchorMax = Vector2.one;
        dialogRect.offsetMin = Vector2.zero;
        dialogRect.offsetMax = Vector2.zero;

        GameObject dim = CreatePanel(dialogRoot.transform, "Dim", new Color(0f, 0f, 0f, 0.72f));

        GameObject card = CreatePanel(dim.transform, "Card", new Color(0.101960786f, 0.12156863f, 0.18039216f, 0.96f));
        RectTransform cardRect = card.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = new Vector2(760f, 420f);
        cardRect.anchoredPosition = Vector2.zero;

        TMP_Text title = CreateText(card.transform, "Title", "Enter your name", 34, TextAlignmentOptions.Center);
        RectTransform titleRect = title.rectTransform;
        titleRect.anchorMin = new Vector2(0.08f, 0.72f);
        titleRect.anchorMax = new Vector2(0.92f, 0.92f);
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;

        GameObject inputGo = new GameObject("NameInput", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(TMP_InputField));
        inputGo.transform.SetParent(card.transform, false);
        RectTransform inputRect = inputGo.GetComponent<RectTransform>();
        inputRect.anchorMin = new Vector2(0.08f, 0.48f);
        inputRect.anchorMax = new Vector2(0.92f, 0.66f);
        inputRect.offsetMin = Vector2.zero;
        inputRect.offsetMax = Vector2.zero;
        inputGo.GetComponent<Image>().color = new Color(0.15f, 0.17f, 0.25f, 1f);

        GameObject textArea = new GameObject("Text Area", typeof(RectTransform));
        textArea.transform.SetParent(inputGo.transform, false);
        Stretch(textArea.GetComponent<RectTransform>());

        GameObject placeholderGo = new GameObject("Placeholder", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        placeholderGo.transform.SetParent(textArea.transform, false);
        Stretch(placeholderGo.GetComponent<RectTransform>());
        TMP_Text placeholder = placeholderGo.GetComponent<TextMeshProUGUI>();
        placeholder.text = "Your name";
        placeholder.fontSize = 28;
        placeholder.color = new Color(1f, 1f, 1f, 0.45f);
        MenuUiFonts.ApplyToText(placeholder);

        GameObject textGo = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(textArea.transform, false);
        Stretch(textGo.GetComponent<RectTransform>());
        TMP_Text inputText = textGo.GetComponent<TextMeshProUGUI>();
        inputText.fontSize = 28;
        inputText.color = Color.white;
        MenuUiFonts.ApplyToText(inputText);

        nameInput = inputGo.GetComponent<TMP_InputField>();
        nameInput.textViewport = textArea.GetComponent<RectTransform>();
        nameInput.textComponent = inputText;
        nameInput.placeholder = placeholder;
        nameInput.characterLimit = 16;

        errorLabel = CreateText(card.transform, "Error", string.Empty, 24, TextAlignmentOptions.Center);
        RectTransform errorRect = errorLabel.rectTransform;
        errorRect.anchorMin = new Vector2(0.08f, 0.34f);
        errorRect.anchorMax = new Vector2(0.92f, 0.44f);
        errorRect.offsetMin = Vector2.zero;
        errorRect.offsetMax = Vector2.zero;
        errorLabel.color = new Color(1f, 0.55f, 0.45f, 1f);

        confirmButton = CreateGoldButton(card.transform, "Confirm");
        RectTransform buttonRect = confirmButton.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.28f, 0.1f);
        buttonRect.anchorMax = new Vector2(0.72f, 0.28f);
        buttonRect.offsetMin = Vector2.zero;
        buttonRect.offsetMax = Vector2.zero;
    }

    static GameObject CreatePanel(Transform parent, string name, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>());
        go.GetComponent<Image>().color = color;
        return go;
    }

    static TMP_Text CreateText(Transform parent, string name, string text, float size, TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TMP_Text tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.alignment = alignment;
        tmp.color = Color.white;
        MenuUiFonts.ApplyToText(tmp);
        return tmp;
    }

    static Button CreateGoldButton(Transform parent, string label)
    {
        GameObject go = new GameObject("ConfirmButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.color = MenuUiColors.GoldPrimary;
        image.sprite = Resources.GetBuiltinResource<Sprite>("UI/Skin/UISprite.psd");
        image.type = Image.Type.Sliced;

        Button button = go.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = MenuUiColors.GoldHighlight;
        colors.pressedColor = MenuUiColors.GoldPressed;
        button.colors = colors;

        TMP_Text text = CreateText(go.transform, "Label", label, 28, TextAlignmentOptions.Center);
        Stretch(text.rectTransform);
        return button;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}

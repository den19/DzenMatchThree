using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Optional display-name dialog (does not block Play).
/// Dialog UI is built lazily on Show so Awake is safe even when unused.
/// </summary>
public class MenuPlayerNamePrompt : MonoBehaviour
{
    [SerializeField] Canvas rootCanvas;
    [SerializeField] GameObject dialogRoot;
    [SerializeField] TMP_InputField nameInput;
    [SerializeField] TMP_Text errorLabel;
    [SerializeField] Button confirmButton;
    [SerializeField] Button skipButton;

    Action onConfirmed;
    bool buttonsBound;

    static Sprite whiteSprite;

    void Awake()
    {
        HideImmediate();
        BindButtonsIfReady();
    }

    public void Show(Action confirmedCallback)
    {
        onConfirmed = confirmedCallback;
        if (dialogRoot == null)
        {
            BuildDialog();
        }

        BindButtonsIfReady();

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
        if (string.IsNullOrWhiteSpace(value))
        {
            Skip();
            return;
        }

        if (!GameProfile.TrySetDisplayName(value, out string error))
        {
            if (errorLabel != null)
            {
                errorLabel.text = error;
            }

            return;
        }

        Complete();
    }

    void Skip()
    {
        Complete();
    }

    void Complete()
    {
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

    void BindButtonsIfReady()
    {
        if (buttonsBound)
        {
            return;
        }

        if (confirmButton == null && skipButton == null)
        {
            return;
        }

        if (confirmButton != null)
        {
            confirmButton.onClick.AddListener(Confirm);
        }

        if (skipButton != null)
        {
            skipButton.onClick.AddListener(Skip);
        }

        buttonsBound = true;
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
        cardRect.sizeDelta = new Vector2(760f, 440f);
        cardRect.anchoredPosition = Vector2.zero;

        TMP_Text title = CreateText(card.transform, "Title", MenuRu.EnterNameTitle, 34, TextAlignmentOptions.Center);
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
        Image inputImage = inputGo.GetComponent<Image>();
        inputImage.sprite = GetWhiteSprite();
        inputImage.type = Image.Type.Simple;
        inputImage.color = new Color(0.15f, 0.17f, 0.25f, 1f);

        GameObject textArea = new GameObject("Text Area", typeof(RectTransform));
        textArea.transform.SetParent(inputGo.transform, false);
        Stretch(textArea.GetComponent<RectTransform>());

        GameObject placeholderGo = new GameObject("Placeholder", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        placeholderGo.transform.SetParent(textArea.transform, false);
        Stretch(placeholderGo.GetComponent<RectTransform>());
        TMP_Text placeholder = placeholderGo.GetComponent<TextMeshProUGUI>();
        placeholder.text = MenuRu.EnterNamePlaceholder;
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

        confirmButton = CreateGoldButton(card.transform, "ConfirmButton", MenuRu.Confirm);
        RectTransform buttonRect = confirmButton.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.08f, 0.1f);
        buttonRect.anchorMax = new Vector2(0.48f, 0.28f);
        buttonRect.offsetMin = Vector2.zero;
        buttonRect.offsetMax = Vector2.zero;

        skipButton = CreateGoldButton(card.transform, "SkipButton", MenuRu.Skip);
        RectTransform skipRect = skipButton.GetComponent<RectTransform>();
        skipRect.anchorMin = new Vector2(0.52f, 0.1f);
        skipRect.anchorMax = new Vector2(0.92f, 0.28f);
        skipRect.offsetMin = Vector2.zero;
        skipRect.offsetMax = Vector2.zero;
        skipButton.GetComponent<Image>().color = new Color(0.28f, 0.32f, 0.42f, 1f);
    }

    static GameObject CreatePanel(Transform parent, string name, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>());
        Image image = go.GetComponent<Image>();
        image.sprite = GetWhiteSprite();
        image.type = Image.Type.Simple;
        image.color = color;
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

    static Button CreateGoldButton(Transform parent, string objectName, string label)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.sprite = GetWhiteSprite();
        image.type = Image.Type.Simple;
        image.color = MenuUiColors.GoldPrimary;

        Button button = go.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = MenuUiColors.GoldHighlight;
        colors.pressedColor = MenuUiColors.GoldPressed;
        button.colors = colors;

        TMP_Text text = CreateText(go.transform, "Label", label, 28, TextAlignmentOptions.Center);
        Stretch(text.rectTransform);
        return button;
    }

    /// <summary>
    /// Unity 6 no longer exposes UI/Skin/UISprite.psd via Resources.GetBuiltinResource.
    /// A 1x1 white sprite is enough for solid-color UI Images.
    /// </summary>
    static Sprite GetWhiteSprite()
    {
        if (whiteSprite != null)
        {
            return whiteSprite;
        }

        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.name = "MenuUiWhite";
        tex.hideFlags = HideFlags.HideAndDontSave;
        tex.SetPixel(0, 0, Color.white);
        tex.Apply(false, false);
        whiteSprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 100f);
        whiteSprite.name = "MenuUiWhiteSprite";
        whiteSprite.hideFlags = HideFlags.HideAndDontSave;
        return whiteSprite;
    }

    static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}

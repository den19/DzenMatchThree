using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Level select with preview thumbs, status badges, and dynamic rows for GameProgress.LevelCount.
/// </summary>
public class MenuLevelSelectController : MonoBehaviour
{
    static readonly Color LockedColor = new Color(0.72f, 0.72f, 0.76f, 0.95f);
    static readonly Color ClearedColor = new Color(1f, 0.95f, 0.75f, 1f);
    static readonly Color OpenColor = Color.white;
    static readonly Color ClearedButtonColor = new Color(0.42f, 0.34f, 0.18f, 0.92f);
    static readonly Color OpenButtonColor = new Color(0.22f, 0.24f, 0.34f, 0.92f);
    static readonly Color LockedButtonColor = new Color(0.18f, 0.18f, 0.22f, 0.88f);
    static readonly Color PreviewDim = new Color(0.55f, 0.55f, 0.6f, 1f);

    const float RowHeight = 128f;
    const float PreviewSize = 96f;

    static Sprite whiteSprite;

    [SerializeField] Button[] levelButtons = new Button[0];
    [SerializeField] CanvasGroup[] levelButtonGroups = new CanvasGroup[0];

    RawImage[] previewImages;
    TMP_Text[] statusLabels;
    bool built;
    bool scrollReady;

    void Awake()
    {
        EnsureScrollHost();
        EnsureRows();
    }

    void Start()
    {
        EnsureScrollHost();
        EnsureRows();
        WireButtons();
        RefreshAll();
    }

    void OnEnable()
    {
        if (built)
        {
            RefreshAll();
        }
    }

    void EnsureScrollHost()
    {
        if (scrollReady || GetComponentInParent<ScrollRect>() != null)
        {
            scrollReady = true;
            return;
        }

        Transform panel = transform.parent;
        if (panel == null)
        {
            return;
        }

        GameObject viewportGo = new GameObject("LevelSelectViewport", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Mask));
        viewportGo.transform.SetParent(panel, false);
        viewportGo.transform.SetSiblingIndex(transform.GetSiblingIndex());
        RectTransform viewportRect = viewportGo.GetComponent<RectTransform>();
        StretchFull(viewportRect);
        Image viewportImage = viewportGo.GetComponent<Image>();
        viewportImage.sprite = GetWhiteSprite();
        viewportImage.color = new Color(1f, 1f, 1f, 0.02f);
        viewportImage.raycastTarget = true;
        viewportGo.GetComponent<Mask>().showMaskGraphic = false;

        transform.SetParent(viewportGo.transform, false);
        RectTransform contentRect = GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = new Vector2(0f, 0f);

        ContentSizeFitter fitter = GetComponent<ContentSizeFitter>();
        if (fitter == null)
        {
            fitter = gameObject.AddComponent<ContentSizeFitter>();
        }

        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scroll = panel.gameObject.GetComponent<ScrollRect>();
        if (scroll == null)
        {
            scroll = panel.gameObject.AddComponent<ScrollRect>();
        }

        scroll.viewport = viewportRect;
        scroll.content = contentRect;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 40f;
        scrollReady = true;
    }

    void EnsureRows()
    {
        if (built && levelButtons != null && levelButtons.Length == GameProgress.LevelCount)
        {
            return;
        }

        // Drop legacy beige stub rows from the baked scene; rebuild polished cards.
        // Detach first so Destroy (deferred) does not leave stale children in this layout.
        int legacyCount = transform.childCount;
        for (int i = legacyCount - 1; i >= 0; i--)
        {
            Transform legacy = transform.GetChild(i);
            legacy.SetParent(null, false);
            Destroy(legacy.gameObject);
        }

        levelButtons = new Button[GameProgress.LevelCount];
        levelButtonGroups = new CanvasGroup[GameProgress.LevelCount];
        previewImages = new RawImage[GameProgress.LevelCount];
        statusLabels = new TMP_Text[GameProgress.LevelCount];

        VerticalLayoutGroup layout = GetComponent<VerticalLayoutGroup>();
        if (layout != null)
        {
            layout.spacing = 14f;
            layout.padding = new RectOffset(24, 24, 16, 24);
            layout.childControlHeight = true;
            layout.childForceExpandHeight = false;
        }

        for (int i = 0; i < GameProgress.LevelCount; i++)
        {
            CreateLevelRow(i);
        }

        built = true;
    }

    void CreateLevelRow(int index)
    {
        GameObject row = new GameObject("Row_Level_" + (index + 1), typeof(RectTransform), typeof(LayoutElement), typeof(CanvasGroup));
        row.transform.SetParent(transform, false);
        LayoutElement rowLayout = row.GetComponent<LayoutElement>();
        rowLayout.minHeight = RowHeight;
        rowLayout.preferredHeight = RowHeight;
        rowLayout.flexibleWidth = 1f;

        CanvasGroup group = row.GetComponent<CanvasGroup>();
        levelButtonGroups[index] = group;

        GameObject buttonGo = new GameObject("LevelButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonGo.transform.SetParent(row.transform, false);
        StretchFull(buttonGo.GetComponent<RectTransform>());

        Image bg = buttonGo.GetComponent<Image>();
        bg.sprite = GetWhiteSprite();
        bg.type = Image.Type.Simple;
        bg.color = OpenButtonColor;

        Button button = buttonGo.GetComponent<Button>();
        button.targetGraphic = bg;
        buttonGo.AddComponent<MenuButtonSfx>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1f, 0.92f, 0.7f, 1f);
        colors.pressedColor = new Color(0.85f, 0.75f, 0.45f, 1f);
        colors.disabledColor = new Color(0.45f, 0.45f, 0.5f, 0.7f);
        button.colors = colors;
        levelButtons[index] = button;

        HorizontalLayoutGroup h = buttonGo.AddComponent<HorizontalLayoutGroup>();
        h.padding = new RectOffset(12, 16, 12, 12);
        h.spacing = 14f;
        h.childAlignment = TextAnchor.MiddleLeft;
        h.childControlWidth = false;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = true;

        GameObject previewGo = new GameObject("Preview", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage), typeof(LayoutElement));
        previewGo.transform.SetParent(buttonGo.transform, false);
        LayoutElement previewLayout = previewGo.GetComponent<LayoutElement>();
        previewLayout.minWidth = PreviewSize;
        previewLayout.preferredWidth = PreviewSize;
        previewLayout.minHeight = PreviewSize;
        previewLayout.preferredHeight = PreviewSize;

        RawImage preview = previewGo.GetComponent<RawImage>();
        preview.texture = LoadPreview(index);
        preview.color = Color.white;
        preview.raycastTarget = false;
        previewImages[index] = preview;

        GameObject textCol = new GameObject("TextCol", typeof(RectTransform), typeof(LayoutElement), typeof(VerticalLayoutGroup));
        textCol.transform.SetParent(buttonGo.transform, false);
        LayoutElement textLayout = textCol.GetComponent<LayoutElement>();
        textLayout.flexibleWidth = 1f;
        textLayout.minWidth = 120f;

        VerticalLayoutGroup v = textCol.GetComponent<VerticalLayoutGroup>();
        v.spacing = 4f;
        v.childAlignment = TextAnchor.MiddleLeft;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;

        CreateTmp(textCol.transform, "Title", "Уровень " + (index + 1), 30f, FontStyles.Bold);
        statusLabels[index] = CreateTmp(textCol.transform, "Status", "", 22f, FontStyles.Normal);
    }

    void WireButtons()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelIndex = i;
            Button button = levelButtons[i];
            if (button == null)
            {
                continue;
            }

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => MenuNavigation.StartLevel(levelIndex));
        }
    }

    void RefreshAll()
    {
        for (int i = 0; i < GameProgress.LevelCount; i++)
        {
            RefreshLevelButton(i);
        }
    }

    void RefreshLevelButton(int index)
    {
        if (index < 0 || index >= levelButtons.Length || levelButtons[index] == null)
        {
            return;
        }

        bool unlocked = GameProgress.IsLevelUnlocked(index);
        bool cleared = GameProgress.IsLevelCleared(index);
        levelButtons[index].interactable = unlocked;

        if (index < levelButtonGroups.Length && levelButtonGroups[index] != null)
        {
            levelButtonGroups[index].alpha = unlocked ? 1f : 0.62f;
            levelButtonGroups[index].interactable = unlocked;
            levelButtonGroups[index].blocksRaycasts = unlocked;
        }

        Image image = levelButtons[index].GetComponent<Image>();
        if (image != null)
        {
            if (!unlocked)
            {
                image.color = LockedButtonColor;
            }
            else if (cleared)
            {
                image.color = ClearedButtonColor;
            }
            else
            {
                image.color = OpenButtonColor;
            }
        }

        if (previewImages != null && index < previewImages.Length && previewImages[index] != null)
        {
            previewImages[index].color = unlocked ? Color.white : PreviewDim;
        }

        if (statusLabels != null && index < statusLabels.Length && statusLabels[index] != null)
        {
            TMP_Text status = statusLabels[index];
            if (!unlocked)
            {
                status.text = MenuRu.Locked;
                status.color = LockedColor;
            }
            else if (cleared)
            {
                status.text = MenuRu.Cleared;
                status.color = ClearedColor;
            }
            else
            {
                status.text = "Открыт  ·  новая сцена";
                status.color = OpenColor;
            }

            MenuUiFonts.ApplyToText(status);
        }

        TMP_Text title = levelButtons[index].transform.Find("TextCol/Title")?.GetComponent<TMP_Text>();
        if (title != null)
        {
            title.text = "Уровень " + (index + 1);
            title.color = !unlocked ? LockedColor : OpenColor;
            MenuUiFonts.ApplyToText(title);
        }
    }

    static Texture2D LoadPreview(int index)
    {
        return Resources.Load<Texture2D>("LevelPreviews/level" + (index + 1));
    }

    static TMP_Text CreateTmp(Transform parent, string name, string text, float size, FontStyles style)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI label = go.GetComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.fontStyle = style;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.color = Color.white;
        label.enableWordWrapping = false;
        label.overflowMode = TextOverflowModes.Ellipsis;
        label.raycastTarget = false;
        MenuUiFonts.ApplyToText(label);
        return label;
    }

    static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
    }

    static Sprite GetWhiteSprite()
    {
        if (whiteSprite != null)
        {
            return whiteSprite;
        }

        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.name = "LevelSelectWhite";
        tex.hideFlags = HideFlags.HideAndDontSave;
        tex.SetPixel(0, 0, Color.white);
        tex.Apply(false, false);
        whiteSprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 100f);
        whiteSprite.name = "LevelSelectWhiteSprite";
        whiteSprite.hideFlags = HideFlags.HideAndDontSave;
        return whiteSprite;
    }
}

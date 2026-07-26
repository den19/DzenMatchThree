using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Places the Russian game title in a top safe-area band on the main menu canvas
/// so it stays readable without covering the hero meditation art.
/// </summary>
public class MainMenuBrandTitle : MonoBehaviour
{
    const string TitleObjectName = "BrandTitle";
    const string LabelObjectName = "TitleLabel";

    [SerializeField] float fontSize = 52f;
    [SerializeField] float bandHeight = 148f;

    static Sprite whiteSprite;

    void Start()
    {
        EnsureTitle();
    }

    void EnsureTitle()
    {
        RectTransform canvasRoot = ResolveCanvasRoot();
        if (canvasRoot == null)
        {
            return;
        }

        DestroyMisplacedTitles(canvasRoot);

        Transform existing = canvasRoot.Find(TitleObjectName);
        if (existing != null)
        {
            ConfigureTitleRoot(existing.gameObject, canvasRoot);
            return;
        }

        GameObject titleGo = new GameObject(TitleObjectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        titleGo.layer = canvasRoot.gameObject.layer;
        titleGo.transform.SetParent(canvasRoot, false);

        Transform topHero = canvasRoot.Find("TopHero");
        int insertIndex = topHero != null ? topHero.GetSiblingIndex() + 1 : canvasRoot.childCount;
        titleGo.transform.SetSiblingIndex(insertIndex);

        ConfigureTitleRoot(titleGo, canvasRoot);
    }

    void ConfigureTitleRoot(GameObject titleGo, RectTransform canvasRoot)
    {
        // Strip legacy TMP-on-root layout from earlier polish.
        TextMeshProUGUI legacyText = titleGo.GetComponent<TextMeshProUGUI>();
        if (legacyText != null)
        {
            Destroy(legacyText);
        }

        Image band = titleGo.GetComponent<Image>();
        if (band == null)
        {
            band = titleGo.AddComponent<Image>();
        }

        RectTransform rect = titleGo.GetComponent<RectTransform>();
        float topInset = ResolveTopSafeInset(canvasRoot);

        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -topInset);
        rect.sizeDelta = new Vector2(0f, bandHeight);
        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;

        band.sprite = GetWhiteSprite();
        band.type = Image.Type.Simple;
        band.color = new Color(0.055f, 0.065f, 0.11f, 0.78f);
        band.raycastTarget = false;

        TMP_Text text = EnsureLabel(titleGo);
        text.text = MenuRu.GameTitle;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        text.enableWordWrapping = true;
        text.raycastTarget = false;

        MenuUiFonts.ApplyToText(text);
        ApplyReadableContrast(text);
    }

    static TMP_Text EnsureLabel(GameObject titleGo)
    {
        Transform labelTf = titleGo.transform.Find(LabelObjectName);
        if (labelTf != null)
        {
            TMP_Text existing = labelTf.GetComponent<TMP_Text>();
            if (existing != null)
            {
                return existing;
            }
        }

        GameObject labelGo = new GameObject(LabelObjectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        labelGo.layer = titleGo.layer;
        labelGo.transform.SetParent(titleGo.transform, false);

        RectTransform labelRect = labelGo.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(28f, 10f);
        labelRect.offsetMax = new Vector2(-28f, -10f);
        labelRect.pivot = new Vector2(0.5f, 0.5f);

        return labelGo.GetComponent<TextMeshProUGUI>();
    }

    static void ApplyReadableContrast(TMP_Text text)
    {
        if (text == null || text.font == null)
        {
            return;
        }

        // fontMaterial clones the shared material so outline/underlay do not mutate the asset.
        Material mat = text.fontMaterial;
        if (mat == null)
        {
            return;
        }

        text.outlineColor = new Color32(8, 10, 22, 235);
        text.outlineWidth = 0.28f;

        mat.EnableKeyword("UNDERLAY_ON");
        mat.SetColor("_UnderlayColor", new Color(0f, 0f, 0f, 0.65f));
        mat.SetFloat("_UnderlayOffsetX", 0.6f);
        mat.SetFloat("_UnderlayOffsetY", -0.8f);
        mat.SetFloat("_UnderlayDilate", 0.35f);
        mat.SetFloat("_UnderlaySoftness", 0.25f);

        text.UpdateMeshPadding();
        text.ForceMeshUpdate();
    }

    static void DestroyMisplacedTitles(RectTransform canvasRoot)
    {
        Transform topHero = canvasRoot.Find("TopHero");
        if (topHero == null)
        {
            return;
        }

        Transform misplaced = topHero.Find(TitleObjectName);
        if (misplaced != null)
        {
            Destroy(misplaced.gameObject);
        }
    }

    static RectTransform ResolveCanvasRoot()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        return canvas != null ? canvas.transform as RectTransform : null;
    }

    static float ResolveTopSafeInset(RectTransform canvasRoot)
    {
        if (canvasRoot == null || Screen.height <= 0)
        {
            return 12f;
        }

        float canvasHeight = canvasRoot.rect.height;
        if (canvasHeight <= 1f)
        {
            return 12f;
        }

        Rect safe = Screen.safeArea;
        float topPixels = Mathf.Max(0f, Screen.height - safe.yMax);
        float inset = topPixels * (canvasHeight / Screen.height);
        return Mathf.Max(12f, inset);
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
        tex.name = "BrandTitleWhite";
        tex.hideFlags = HideFlags.HideAndDontSave;
        tex.SetPixel(0, 0, Color.white);
        tex.Apply(false, false);
        whiteSprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 100f);
        whiteSprite.name = "BrandTitleWhiteSprite";
        whiteSprite.hideFlags = HideFlags.HideAndDontSave;
        return whiteSprite;
    }
}

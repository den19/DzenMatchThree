using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One-time Level 1 hint: swipe two neighboring candies.
/// </summary>
public class FirstRunTutorialOverlay : MonoBehaviour
{
    const string SeenKey = "TutorialSwipeSeen";

    [SerializeField] float autoHideSeconds = 6f;

    GameObject overlayRoot;
    float hideAt = -1f;

    void Start()
    {
        if (PlayerPrefs.GetInt(SeenKey, 0) == 1)
        {
            return;
        }

        if (GameManager.Instance == null || GameManager.Instance.GetCurrentLevelIndex() != 0)
        {
            return;
        }

        Show();
    }

    void Update()
    {
        if (overlayRoot == null || !overlayRoot.activeSelf)
        {
            return;
        }

        if (Time.unscaledTime < hideAt - autoHideSeconds + 0.35f)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Dismiss();
            return;
        }

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Dismiss();
            return;
        }

        if (hideAt > 0f && Time.unscaledTime >= hideAt)
        {
            Dismiss();
        }
    }

    void Show()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            return;
        }

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        overlayRoot = new GameObject("FirstRunTutorialOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        overlayRoot.transform.SetParent(canvas.transform, false);
        overlayRoot.transform.SetAsLastSibling();

        RectTransform rootRect = overlayRoot.GetComponent<RectTransform>();
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        Image dim = overlayRoot.GetComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.55f);

        Button button = overlayRoot.GetComponent<Button>();
        button.onClick.AddListener(Dismiss);

        GameObject card = new GameObject("Card", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        card.transform.SetParent(overlayRoot.transform, false);
        RectTransform cardRect = card.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.18f);
        cardRect.anchorMax = new Vector2(0.5f, 0.18f);
        cardRect.sizeDelta = new Vector2(820f, 210f);
        cardRect.anchoredPosition = Vector2.zero;
        card.GetComponent<Image>().color = new Color(0.1f, 0.12f, 0.18f, 0.94f);

        GameObject titleGo = new GameObject("Title", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        titleGo.transform.SetParent(card.transform, false);
        RectTransform titleRect = titleGo.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.06f, 0.38f);
        titleRect.anchorMax = new Vector2(0.94f, 0.92f);
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;
        Text title = titleGo.GetComponent<Text>();
        if (font != null)
        {
            title.font = font;
        }

        title.fontSize = 34;
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.color = Color.white;
        title.horizontalOverflow = HorizontalWrapMode.Wrap;
        title.verticalOverflow = VerticalWrapMode.Truncate;
        title.text = MenuRu.TutorialSwipe;

        GameObject hintGo = new GameObject("Hint", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        hintGo.transform.SetParent(card.transform, false);
        RectTransform hintRect = hintGo.GetComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0.06f, 0.08f);
        hintRect.anchorMax = new Vector2(0.94f, 0.38f);
        hintRect.offsetMin = Vector2.zero;
        hintRect.offsetMax = Vector2.zero;
        Text hint = hintGo.GetComponent<Text>();
        if (font != null)
        {
            hint.font = font;
        }

        hint.fontSize = 24;
        hint.alignment = TextAnchor.MiddleCenter;
        hint.color = new Color(1f, 0.9f, 0.55f, 1f);
        hint.text = MenuRu.TutorialTapToContinue;

        hideAt = Time.unscaledTime + Mathf.Max(2f, autoHideSeconds);
    }

    void Dismiss()
    {
        PlayerPrefs.SetInt(SeenKey, 1);
        PlayerPrefs.Save();
        if (overlayRoot != null)
        {
            Destroy(overlayRoot);
            overlayRoot = null;
        }
    }
}

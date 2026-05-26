using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if !UNITY_EDITOR
using UnityEngine.Rendering;
#endif

/// <summary>
/// Full-screen fade overlay for menu scene loads. Menu content stays visible underneath.
/// </summary>
public class MenuTransition : MonoBehaviour
{
    public static MenuTransition Instance { get; private set; }
    public static bool IsTransitioning { get; private set; }

    [SerializeField] float fadeInDuration = 0.28f;
    [SerializeField] float fadeOutDuration = 0.22f;
    [SerializeField] float fadeInFallbackSeconds = 0.75f;

    CanvasGroup overlayGroup;
    Image overlayImage;
    Coroutine fadeInFallbackRoutine;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void InitDotween()
    {
        DOTween.Init();
    }

    void Awake()
    {
        Instance = this;
        EnsureOverlay();
        overlayGroup.alpha = 1f;
        overlayGroup.blocksRaycasts = true;
    }

    void OnDestroy()
    {
        if (fadeInFallbackRoutine != null)
        {
            StopCoroutine(fadeInFallbackRoutine);
        }

        if (Instance == this)
        {
            Instance = null;
        }

        IsTransitioning = false;
    }

    void Start()
    {
        IsTransitioning = false;
        FadeOverlayTo(0f, fadeInDuration, null);
        fadeInFallbackRoutine = StartCoroutine(EnsureFadeInCompletes());
        StartCoroutine(ReleaseSplashWhenReady());
    }

    void EnsureOverlay()
    {
        if (overlayGroup != null)
        {
            return;
        }

        Transform existing = transform.Find("MenuFadeOverlay");
        if (existing != null)
        {
            overlayGroup = existing.GetComponent<CanvasGroup>();
            overlayImage = existing.GetComponent<Image>();
            return;
        }

        GameObject overlayGo = new GameObject("MenuFadeOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        overlayGo.transform.SetParent(transform, false);
        overlayGo.transform.SetAsLastSibling();

        RectTransform rect = overlayGo.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        overlayImage = overlayGo.GetComponent<Image>();
        overlayImage.color = new Color(0.0627451f, 0.07450981f, 0.11764706f, 1f);
        overlayImage.raycastTarget = true;

        overlayGroup = overlayGo.GetComponent<CanvasGroup>();
        overlayGroup.alpha = 1f;
        overlayGroup.interactable = false;
        overlayGroup.blocksRaycasts = true;
    }

    IEnumerator EnsureFadeInCompletes()
    {
        yield return new WaitForSecondsRealtime(fadeInFallbackSeconds);
        if (overlayGroup != null && overlayGroup.alpha > 0.01f)
        {
            overlayGroup.DOKill();
            overlayGroup.alpha = 0f;
            overlayGroup.blocksRaycasts = false;
        }

        fadeInFallbackRoutine = null;
    }

    IEnumerator ReleaseSplashWhenReady()
    {
        yield return null;
        yield return null;

#if !UNITY_EDITOR
        if (SplashScreen.isFinished)
        {
            yield break;
        }

        SplashScreen.Stop(SplashScreen.StopBehavior.StopImmediate);
#endif
    }

    public static void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            return;
        }

        MenuAudio.PlayNavigate();
        FadeOutThen(() => SceneManager.LoadScene(sceneName));
    }

    public static void FadeOutThen(Action action)
    {
        if (Instance == null)
        {
            action?.Invoke();
            return;
        }

        Instance.FadeOut(action);
    }

    void FadeOut(Action onComplete)
    {
        if (IsTransitioning)
        {
            return;
        }

        IsTransitioning = true;
        if (fadeInFallbackRoutine != null)
        {
            StopCoroutine(fadeInFallbackRoutine);
            fadeInFallbackRoutine = null;
        }

        FadeOverlayTo(1f, fadeOutDuration, () =>
        {
            onComplete?.Invoke();
        });
    }

    void FadeOverlayTo(float targetAlpha, float duration, Action onComplete)
    {
        EnsureOverlay();
        overlayGroup.DOKill();
        overlayGroup.blocksRaycasts = targetAlpha > 0.01f;
        overlayGroup.DOFade(targetAlpha, duration)
            .SetEase(targetAlpha > overlayGroup.alpha ? Ease.InQuad : Ease.OutQuad)
            .SetUpdate(true)
            .OnComplete(() => onComplete?.Invoke());
    }
}

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Fade overlay for menu scene loads.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class MenuTransition : MonoBehaviour
{
    public static MenuTransition Instance { get; private set; }
    public static bool IsTransitioning { get; private set; }

    [SerializeField] float fadeInDuration = 0.28f;
    [SerializeField] float fadeOutDuration = 0.22f;

    CanvasGroup canvasGroup;

    void Awake()
    {
        Instance = this;
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        IsTransitioning = false;
    }

    void Start()
    {
        IsTransitioning = false;
        canvasGroup.DOFade(1f, fadeInDuration)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true);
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
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;
        canvasGroup.DOKill();
        canvasGroup.DOFade(0f, fadeOutDuration)
            .SetEase(Ease.InQuad)
            .SetUpdate(true)
            .OnComplete(() => onComplete?.Invoke());
    }
}

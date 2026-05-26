using UnityEngine;

/// <summary>
/// Shared UI sounds for menu scenes. Respects GameSettings.SoundEnabled.
/// </summary>
public class MenuAudio : MonoBehaviour
{
    static MenuAudio instance;

    [SerializeField] AudioClip clickClip;
    [SerializeField] AudioClip navigateClip;
    [SerializeField] [Range(0f, 1f)] float clickVolume = 0.85f;
    [SerializeField] [Range(0f, 1f)] float navigateVolume = 0.7f;

    AudioSource source;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }

        instance = this;
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    public static void PlayClick()
    {
        if (!GameAudio.CanPlay || instance == null || instance.clickClip == null)
        {
            return;
        }

        instance.source.PlayOneShot(instance.clickClip, instance.clickVolume * GameAudio.EffectiveVolume);
    }

    public static void PlayNavigate()
    {
        if (!GameAudio.CanPlay || instance == null || instance.navigateClip == null)
        {
            return;
        }

        instance.source.PlayOneShot(instance.navigateClip, instance.navigateVolume * GameAudio.EffectiveVolume);
    }
}

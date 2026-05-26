using UnityEngine;

/// <summary>
/// Shared gameplay/menu audio helpers. Respects GameSettings sound toggle and master volume.
/// </summary>
public static class GameAudio
{
    public static float EffectiveVolume => GameSettings.GetEffectiveVolume();

    public static float MusicVolume => GameSettings.GetMusicVolume();

    public static bool CanPlay => EffectiveVolume > 0f;

    public static void PlayOneShot(AudioSource source, AudioClip clip, float baseVolume = 1f)
    {
        if (source == null || clip == null || !CanPlay)
        {
            return;
        }

        source.PlayOneShot(clip, baseVolume * EffectiveVolume);
    }

    public static void Play(AudioSource source)
    {
        if (source == null || !CanPlay)
        {
            return;
        }

        source.volume = EffectiveVolume;
        source.Play();
    }
}

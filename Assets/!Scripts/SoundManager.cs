using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioClip crincleAudioClip;
    AudioSource crincle;

    void Awake()
    {
        crincle = AddAudio(crincleAudioClip);
    }

    AudioSource AddAudio(AudioClip audioClip)
    {
        AudioSource audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.clip = audioClip;
        audioSource.spatialBlend = 0f;
        return audioSource;
    }

    public void PlayCrincle()
    {
        GameAudio.PlayOneShot(crincle, crincleAudioClip);
    }
}

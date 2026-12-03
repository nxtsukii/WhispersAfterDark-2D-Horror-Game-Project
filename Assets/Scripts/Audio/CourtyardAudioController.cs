using System.Collections;
using UnityEngine;

public class CourtyardAudioController : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource ambienceSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource endingMusicSource;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip leavesClip;
    [SerializeField] private AudioClip ratClip;
    [SerializeField] private AudioClip gateClip;

    public void StartAmbience()
    {
        if (ambienceSource == null || ambienceSource.isPlaying)
            return;

        float targetVolume = ambienceSource.volume;

        ambienceSource.volume = 0f;
        ambienceSource.Play();

        StartCoroutine(
            AudioFade.To(ambienceSource, targetVolume, 1.2f)
        );
    }

    public void FadeOutAmbience(float duration)
    {
        if (ambienceSource != null)
            StartCoroutine(StopAmbience(duration));
    }

    private IEnumerator StopAmbience(float duration)
    {
        yield return AudioFade.To(
            ambienceSource, 0f, duration
        );

        if (ambienceSource != null)
            ambienceSource.Stop();
    }

    private void PlaySound(AudioClip clip, float volume)
    {
        if (sfxSource == null || clip == null)
            return;

        sfxSource.Stop();
        sfxSource.clip = clip;
        sfxSource.volume = volume;
        sfxSource.Play();
    }

    public void PlayLeaves()
    {
        PlaySound(leavesClip, 0.9f);
    }

    public void PlayRat()
    {
        PlaySound(ratClip, 1f);
    }

    public void PlayGate()
    {
        PlaySound(gateClip, 1f);
    }

    public void PlayEndingMusic()
    {
        if (endingMusicSource != null)
            endingMusicSource.Play();
    }
}
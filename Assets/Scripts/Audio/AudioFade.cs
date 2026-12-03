using System.Collections;
using UnityEngine;

public static class AudioFade
{
    public static IEnumerator To(
        AudioSource source,
        float targetVolume,
        float duration)
    {
        if (source == null)
            yield break;

        float startVolume = source.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (source == null)
                yield break;

            elapsed += Time.unscaledDeltaTime;

            source.volume = Mathf.Lerp(
                startVolume,
                targetVolume,
                Mathf.Clamp01(elapsed / duration)
            );

            yield return null;
        }

        if (source != null)
            source.volume = targetVolume;
    }
}
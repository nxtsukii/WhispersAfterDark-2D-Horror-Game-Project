using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFade : MonoBehaviour
{
    private Image fadeImage;

    private void Awake()
    {
        fadeImage = GetComponent<Image>();
        SetAlpha(0f);
    }

    public void SetAlpha(float alpha)
    {
        fadeImage.color = new Color(
            0f, 0f, 0f, Mathf.Clamp01(alpha)
        );
    }

    public IEnumerator FadeTo(float targetAlpha, float duration)
    {
        float startAlpha = fadeImage.color.a;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = elapsedTime / duration;

            float alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                progress
            );

            SetAlpha(alpha);

            yield return null;
        }

        SetAlpha(targetAlpha);
    }
}
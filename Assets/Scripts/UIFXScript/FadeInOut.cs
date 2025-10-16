using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class FadeInOut : MonoBehaviour
{
    private Image targetImage;
    public float fadeDuration = 1f;
    public void Awake()
    {
        targetImage = GetComponent<Image>();
        // Start with a fully transparent image
        targetImage.color = new Color(targetImage.color.r, targetImage.color.g, targetImage.color.b, 0f);
    }
    private void Start()
    {
        StartCoroutine(FadeEffect());
    }
    IEnumerator FadeEffect()
    {
        yield return StartCoroutine(FadeTo(1.0f));
        yield return StartCoroutine(FadeTo(0.0f));
        StartCoroutine(FadeEffect());
    }
    IEnumerator FadeTo(float alpha)
    {
        // Lerping alpha over time
        float currentAlpha = targetImage.color.a;
        float t = 0f;

        while (t < 1)
        {
            t += Time.deltaTime / fadeDuration;
            targetImage.color = new Color(targetImage.color.r, targetImage.color.g, targetImage.color.b, Mathf.Lerp(currentAlpha, alpha, t));
            yield return null;
        }
    }
}


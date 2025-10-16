using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ColorChange : MonoBehaviour
{
    private Image targetImage;
    public Color targetColor;
    public float colorChangeDuration = 2f;
    private void Awake()
    {
        targetImage = GetComponent<Image>();
    }
    void Start()
    {
        // Call the ColorChange function after a delay
        Invoke("ChangeColor", 2f);
    }

    void ChangeColor()
    {
        StartCoroutine(ColorTo(targetColor));
    }

    IEnumerator ColorTo(Color color)
    {
        float t = 0f;
        Color startColor = targetImage.color;

        while (t < 1)
        {
            t += Time.deltaTime / colorChangeDuration;
            targetImage.color = Color.Lerp(startColor, color, t);
            yield return null;
        }
    }
}


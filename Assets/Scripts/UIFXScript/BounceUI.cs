using UnityEngine;

public class BounceUI : MonoBehaviour
{
    private RectTransform targetRectTransform;
    private float initialHeight;
    public float bounceHeight = 50f;
    public float bounceSpeed = 2f;


    private void Awake()
    {
        targetRectTransform = GetComponent<RectTransform>();
        initialHeight = targetRectTransform.anchoredPosition.y;
    }


    void Update()
    {
        // Bounce the RectTransform vertically
        targetRectTransform.anchoredPosition = new Vector2(targetRectTransform.anchoredPosition.x,
            initialHeight + Mathf.Sin(Time.time * bounceSpeed) * bounceHeight);

    }
}


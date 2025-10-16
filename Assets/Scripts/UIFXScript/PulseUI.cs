using UnityEngine;

public class PulseUI : MonoBehaviour
{
    private RectTransform targetRectTransform;
    public float startingDelay = 0f;
    public float minScale = 0.8f;
    public float maxScale = 1.2f;
    public float pulseSpeed = 1.5f;
    float t = 0;


    private void Awake()
    {
        targetRectTransform = GetComponent<RectTransform>();
    }


    void Update()
    {
        if (startingDelay > 0)
            startingDelay -= Time.deltaTime;
        else
        {
            // Pulse the RectTransform in size
            t += Time.deltaTime;
            float scale = Mathf.PingPong(t * pulseSpeed, maxScale - minScale) + minScale;
            targetRectTransform.localScale = new Vector3(scale, scale, 1f);
        }
    }
}


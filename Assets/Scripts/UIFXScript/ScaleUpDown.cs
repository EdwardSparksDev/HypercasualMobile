using UnityEngine;
using System.Collections;

public class ScaleUpDown : MonoBehaviour
{
    private RectTransform targetRectTransform;
    public float scaleDuration = 1f;
    public Vector3 targetScale;
    [Tooltip("Time to wait until new animation")]
    public float waitingTime;
    WaitForSeconds time;

    private void Awake()
    {
        targetRectTransform = GetComponent<RectTransform>();
        time=new WaitForSeconds(waitingTime);
    }
    void Start()
    {
        // Start with the smallest scale
        targetRectTransform.localScale = Vector3.zero;

        StartCoroutine(ScaleAnimation());
    }
    IEnumerator ScaleAnimation()
    {
        yield return ScaleTo(targetScale);
        yield return time;
        yield return ScaleTo(Vector3.zero);
        yield return time;
        StartCoroutine(ScaleAnimation());   
    }
    IEnumerator ScaleTo(Vector3 targetScale)
    {
        float t = 0f;
        Vector3 startScale = targetRectTransform.localScale;

        while (t < 1)
        {
            t += Time.deltaTime / scaleDuration;
            targetRectTransform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }
    }
}


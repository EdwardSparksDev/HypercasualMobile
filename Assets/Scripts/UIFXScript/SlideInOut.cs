using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class SlideInOut : MonoBehaviour
{
    private RectTransform targetRectTransform;
    public float slideDuration = 1f;
    public Vector3 slidePosition;
    Vector3 startAnchoredposition;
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
        // Move the RectTransform to the starting position
        startAnchoredposition= targetRectTransform.anchoredPosition;
        Debug.Log(targetRectTransform.anchoredPosition);
        StartCoroutine(Slide());
    }
    IEnumerator Slide()
    {
        yield return SlideTo(startAnchoredposition);
        yield return time;
        yield return SlideTo(slidePosition);
        yield return time;
        StartCoroutine(Slide());
    }
    IEnumerator SlideTo(Vector3 targetPosition)
    {
        float t = 0f;
        Vector3 startPosition = targetRectTransform.anchoredPosition;

        while (t < 1)
        {
            t += Time.deltaTime / slideDuration;
            targetRectTransform.anchoredPosition = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }
    }
}


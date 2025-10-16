using UnityEngine;

public class RotateUI : MonoBehaviour
{
    private RectTransform targetRectTransform;
    public float rotationSpeed = 45f;
    private void Awake()
    {
        targetRectTransform = GetComponent<RectTransform>();
    }
    void Update()
    {
        // Rotate the RectTransform continuously
        targetRectTransform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
    }
}

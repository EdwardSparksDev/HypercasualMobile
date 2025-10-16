using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;


public class PlayerController : MonoBehaviour
{
    #region Data

    #region Local
    Camera mainCam;
    Fruit equippedFruit;

    float controllerCenter;
    float normalLeftBound;
    float normalRightBound;
    float fruitRadius;
    Vector3 touchWorldPosition;
    float xDragOffset;
    float xDragClamped;


    bool blockDrop;
    bool dropping;
    bool touchStarted;
    bool dragging;
    #endregion


    #region Serialized
    [Header("Settings")]
    [SerializeField] LayerMask blockingLayers;
    [SerializeField] float containerWidth;

    [Header("References")]
    [SerializeField] Transform controller;
    [SerializeField] Transform fruitSpawn;
    [SerializeField] Transform fruitsContainer;
    [SerializeField] GameObject trajectory;
    [SerializeField] AudioClip ac_FruitDropped;
    #endregion


    #region Events
    public static Action<GameObject> equipNewFruit;
    #endregion

    #endregion


    #region Mono
    private void Awake()
    {
        if (!EnhancedTouchSupport.enabled)
            EnhancedTouchSupport.Enable();

        mainCam = Camera.main;
        controllerCenter = controller.position.x;
        normalLeftBound = -containerWidth + controllerCenter;
        normalRightBound = containerWidth + controllerCenter;
    }


    private void OnEnable()
    {
        equipNewFruit += OnUpdateEquippedFruit;

        GesturesNotifier.onTapStarted += OnTapStarted;
        GesturesNotifier.onDragStarted += OnDragStarted;
        GesturesNotifier.onDragPerformed += OnDragPerformed;

        Touch.onFingerUp += OnFingerUp;
    }


    private void OnDisable()
    {
        equipNewFruit -= OnUpdateEquippedFruit;

        GesturesNotifier.onTapStarted -= OnTapStarted;
        GesturesNotifier.onDragStarted -= OnDragStarted;
        GesturesNotifier.onDragPerformed -= OnDragPerformed;

        Touch.onFingerUp -= OnFingerUp;
    }
    #endregion


    #region Methods
    private void OnUpdateEquippedFruit(GameObject fruit)
    {
        equippedFruit = fruit.GetComponent<Fruit>();

        fruit.transform.parent = fruitSpawn;
        fruit.transform.position = fruitSpawn.position;
        fruitRadius = fruit.GetComponent<CircleCollider2D>().radius * fruit.transform.localScale.x;

        controller.position = new Vector3(
            Mathf.Clamp(controller.position.x, normalLeftBound + fruitRadius, normalRightBound - fruitRadius),
            controller.position.y, controller.position.z);

        trajectory.SetActive(true);
    }


    private void OnTapStarted()
    {
        touchStarted = true;
        blockDrop = CheckForBlockingLayers();

        if (blockDrop) return;

        CalculateTouchOffset();
    }


    private void OnDragStarted()
    {
        if (!touchStarted)
        {
            dragging = true;
            CalculateTouchOffset();
        }
    }


    private void OnDragPerformed()
    {
        if (blockDrop) return;

        touchWorldPosition = new Vector3(GesturesNotifier.DragPosition.x, GesturesNotifier.DragPosition.y, -mainCam.transform.position.z);
        touchWorldPosition = mainCam.ScreenToWorldPoint(touchWorldPosition);
        xDragClamped = Mathf.Clamp(touchWorldPosition.x + xDragOffset,
            normalLeftBound + fruitRadius, normalRightBound - fruitRadius);
        controller.position = new Vector3(xDragClamped, controller.position.y, controller.position.z);
    }


    private void OnFingerUp(Finger finger)
    {
        if (finger.index == 0)
        {
            if (!touchStarted && !dragging)
            {
                blockDrop = CheckForBlockingLayers();
                if (blockDrop) return;
            }

            AttemptDrop();
        }
    }


    private void AttemptDrop()
    {
        touchStarted = false;
        dragging = false;

        if (blockDrop) return;
        blockDrop = true;

        if (equippedFruit != null)
        {
            SoundManager.Instance.PlaySound2D(E_MixerTypes.SFX, ac_FruitDropped, equippedFruit.name);

            equippedFruit.transform.parent = fruitsContainer;
            equippedFruit.ToggleFruit(true);
            equippedFruit = null;
            trajectory.SetActive(false);

            FruitsSpawner.getNextFruit?.Invoke();
        }
    }


    private void CalculateTouchOffset()
    {
        Vector2 touchPosition = Input.touches[0].position;
        touchWorldPosition = new Vector3(touchPosition.x, touchPosition.y, -mainCam.transform.position.z);
        touchWorldPosition = mainCam.ScreenToWorldPoint(touchWorldPosition);
        xDragOffset = controller.position.x - touchWorldPosition.x;
    }


    private bool CheckForBlockingLayers()
    {
        if (Input.touches.Length == 0) return false;

        PointerEventData eventData = new PointerEventData(EventSystem.current);

        List<RaycastResult> results = new List<RaycastResult>();
        eventData.position = Input.touches[0].position;
        EventSystem.current.RaycastAll(eventData, results);

        for (int i = 0; i < results.Count; i++)
            if ((blockingLayers.value & (1 << results[i].gameObject.layer)) > 0)
                return true;

        return false;
    }
    #endregion
}

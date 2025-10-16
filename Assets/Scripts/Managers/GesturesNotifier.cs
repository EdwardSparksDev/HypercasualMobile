using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;


public class GesturesNotifier : Singleton<GesturesNotifier>
{
    #region Data

    #region Local
    static readonly float cosFourtyFive = Mathf.Cos(45f);


    DATA_GesturesNotifierSettings loadedGesturesSettings;


    bool touchesReset;


    //TAP
    bool attemptingTap;
    float tapStartingTime;
    Vector2 lastTapTemporaryPosition;

    static float lastTapDuration = -1;
    static Vector2 lastTapPosition = Vector2.zero;


    //MULTI TAP
    bool attemptingMultiTap;
    bool holdingMultiTap;
    float multiTapStartingTime;
    float multiTapTimer;
    int multiTapCounter;
    Vector2 lastMultiTapTemporaryPosition;

    static float lastMultiTapDuration = -1;
    static Vector2 lastMultiTapPosition = Vector2.zero;


    //SLOW TAP
    bool attemptingSlowTap;
    Coroutine slowTapCR;
    WaitForSeconds slowTapDelayWFS;
    float slowTapStartingTime;
    bool slowTapReady;
    Vector2 lastSlowTapTemporaryPosition;

    static float lastSlowTapDuration = -1;
    static Vector2 lastSlowTapPosition = Vector2.zero;


    //DRAG
    bool dragTriggered;
    Vector2 dragStartingPosition;
    Vector2 dragPreviousPosition;
    Vector2 dragVector;

    static float dragSpeed = -1;
    static Vector2 dragPosition = Vector2.zero;
    static Vector2 dragDirection = Vector2.zero;


    //SWIPE
    bool swipeTriggered;
    bool swipeStopped;
    float swipeStartingTime;
    float swipeCurrentSqrSpeed;
    Vector2 swipePreviousPosition;
    Vector2 swipeVector;

    static float swipeSpeed = -1;
    static float lastSwipeDuration = -1;
    static Vector2 swipeDirection = Vector2.zero;


    //PINCH
    bool pinching;
    bool pinchingMovementStarted;
    bool pinchingIn;
    float pinchPreviousSqrDistance;
    float pinchCurrentSqrDistance;

    static float pinchDistance = -1;
    static Vector2 pinchCenter = Vector2.zero;


    //ROTATE
    bool rotating;
    bool rotationStarted;
    bool rotatingClockwise;
    Vector2 rotationPreviousVector;
    Vector2 rotationCurrentVector;

    static float rotationDelta = -1;
    static float totalRotation = -1;
    static Vector2 rotationCenter = Vector2.zero;


    //Local static settings variables
    static int activeTouches;
    static float maxTapDuration;
    static int multiTapCount;
    static float maxMultiTapSpacing;
    static float maxMultiTapDuration;
    static float minSlowTapDuration;
    static float dragTriggerDistance;
    static float swipeTriggerSpeed;
    #endregion


    #region Serialized
    [Header("Settings")]
    [SerializeField] DATA_GesturesNotifierSettings gesturesSettings;

    [Space(10), Header("Enabled Inputs")]
    [Tooltip("Enable Tap gesture detection.")]
    [SerializeField] bool tap = true;
    [Tooltip("Enable Multi Tap gesture detection.")]
    [SerializeField] bool multiTap = true;
    [Tooltip("Enable Slow Tap gesture detection.")]
    [SerializeField] bool slowTap = true;
    [Tooltip("Enable Drag gesture detection.")]
    [SerializeField] bool drag = true;
    [Tooltip("Enable Swipe gesture detection.")]
    [SerializeField] bool swipe = true;
    [Tooltip("Enable Pinch gesture detection.")]
    [SerializeField] bool pinch = true;
    [Tooltip("Enable Rotate gesture detection.")]
    [SerializeField] bool rotate = true;


    [Space(10), Header("Gestures Interactions")]
    [Tooltip("Should Tap, Multi Tap and Slow Tap interact with each other. By performing one of these gestures, the others will get canceled.")]
    [SerializeField] bool tapsInteraction;
    [Tooltip("Should Drag and Swipe interact with each other. By performing one of these gestures, the other will get canceled.")]
    [SerializeField] bool dragSwipeInteraction;
    #endregion


    #region Events
    //TAP
    public static Action onTapStarted;
    public static Action onTapCanceled;
    public static Action onTapPerformed;

    //MULTI TAP
    public static Action onMultiTapStarted;
    public static Action onMultiTapPerformed;
    public static Action onMultiTapCanceled;

    //SLOW TAP
    public static Action onSlowTapStarted;
    public static Action onSlowTapPerformed;
    public static Action onSlowTapCanceled;

    //DRAG
    public static Action onDragStarted;
    public static Action onDragPerformed;
    public static Action onDragEnded;

    //SWIPE
    public static Action onSwipePerformed;
    public static Action onSwipeStopped;
    public static Action onSwipeLifted;

    public static Action onSwipeUpPerformed;
    public static Action onSwipeDownPerformed;
    public static Action onSwipeRightPerformed;
    public static Action onSwipeLeftPerformed;

    //PINCH
    public static Action onPinchStarted;
    public static Action onPinchPerformed;
    public static Action onPinchEnded;

    public static Action onPinchInStarted;
    public static Action onPinchInPerformed;
    public static Action onPinchInEnded;

    public static Action onPinchOutStarted;
    public static Action onPinchOutPerformed;
    public static Action onPinchOutEnded;

    //ROTATE
    public static Action onRotateStarted;
    public static Action onRotatePerformed;
    public static Action onRotateEnded;

    public static Action onRotateClockwiseStarted;
    public static Action onRotateClockwisePerformed;
    public static Action onRotateClockwiseEnded;

    public static Action onRotateCounterclockwiseStarted;
    public static Action onRotateCounterclockwisePerformed;
    public static Action onRotateCounterclockwiseEnded;
    #endregion


    #region Properties
    //General
    public static int ActiveTouches => activeTouches;

    //Settings
    public static float MaxTapDuration => maxTapDuration;
    public static int MultiTapCount => multiTapCount;
    public static float MaxMultiTapSpacing => maxMultiTapSpacing;
    public static float MaxMultiTapDuration => maxMultiTapDuration;
    public static float MinSlowTapDuration => minSlowTapDuration;
    public static float DragTriggerDistance => dragTriggerDistance;
    public static float SwipeTriggerSpeed => swipeTriggerSpeed;

    //Tap
    public static float LastTapDuration => lastTapDuration;
    public static Vector2 LastTapPosition => lastTapPosition;

    //Multi Tap
    public static float LastMultiTapDuration => lastMultiTapDuration;
    public static Vector2 LastMultiTapPosition => lastMultiTapPosition;

    //Slow Tap
    public static float LastSlowTapDuration => lastSlowTapDuration;
    public static Vector2 LastSlowTapPosition => lastSlowTapPosition;

    //Drag
    public static float DragSpeed => dragSpeed;
    public static Vector2 DragPosition => dragPosition;
    public static Vector2 DragDirection => dragDirection;

    //Swipe
    public static float SwipeSpeed => swipeSpeed;
    public static float LastSwipeDuration => lastSwipeDuration;
    public static Vector2 SwipeDirection => swipeDirection;

    //Pinch
    public static float PinchDistance => pinchDistance;
    public static Vector2 PinchCenter => pinchCenter;

    //Rotate
    public static float RotationDelta => rotationDelta;
    public static float TotalRotation => totalRotation;
    public static Vector2 RotationCenter => rotationCenter;
    #endregion

    #endregion


    #region Mono
#if UNITY_EDITOR
    private void OnValidate()
    {
        if (loadedGesturesSettings != gesturesSettings)
        {
            if (loadedGesturesSettings != null)
                loadedGesturesSettings.onSettingsChanged -= OnUpdateGesturesSettings;
            gesturesSettings.onSettingsChanged += OnUpdateGesturesSettings;
            OnUpdateGesturesSettings();

            loadedGesturesSettings = gesturesSettings;
        }
    }
#endif


    protected override void Awake()
    {
        base.Awake();

        if (gesturesSettings == null)
            Debug.LogError("The GestureNotifier is missing its settings!");

        EnhancedTouchSupport.Enable();
    }


    private void OnEnable()
    {
        Touch.onFingerDown += OnTouchStarted;
        Touch.onFingerMove += OnTouchMoved;
        Touch.onFingerUp += OnTouchEnded;
    }


    private void OnDisable()
    {
        Touch.onFingerDown -= OnTouchStarted;
        Touch.onFingerMove -= OnTouchMoved;
        Touch.onFingerUp -= OnTouchEnded;
    }
    #endregion


    #region Methods

    #region Settings
    private void OnUpdateGesturesSettings()
    {
        maxTapDuration = gesturesSettings.MaxTapDuration;

        multiTapCount = gesturesSettings.MultiTapCount;
        maxMultiTapSpacing = gesturesSettings.MaxMultiTapSpacing;
        maxMultiTapDuration = gesturesSettings.MaxMultiTapDuration;

        minSlowTapDuration = gesturesSettings.MinSlowTapDuration;
        slowTapDelayWFS = new WaitForSeconds(minSlowTapDuration);

        dragTriggerDistance = gesturesSettings.DragTriggerDistance;

        swipeTriggerSpeed = gesturesSettings.SwipeTriggerSpeed;
    }


    private void PrintSettingsUpdates()
    {
        print("Loaded updated settings:\nmaxTapDuration\t\t" + MaxTapDuration + "\nmultiTapCount\t\t" + MultiTapCount +
            "\nmaxMultiTapSpacing\t" + MaxMultiTapSpacing + "\nmaxMultiTapDuration\t" + MaxMultiTapDuration +
            "\nminSlowTapDuration\t" + MinSlowTapDuration + "\ndragTriggerDistance\t" + dragTriggerDistance +
            "\nswipeTriggerSpeed\t" + swipeTriggerSpeed + "\n");
    }
    #endregion


    #region InputDetection
    private void OnTouchStarted(Finger finger)
    {
        activeTouches++;

        if (activeTouches == 1)
        {
            if (touchesReset)
            {
                touchesReset = false;

                IsTapStarted();
                IsSlowTapStarted();
                IsMultiTapStarted();

                IsSwipeStarted();
                IsDragStarted();
            }
        }
        else if (activeTouches == 2)
        {
            IsPinchStarted();
            IsRotateStarted();
        }
    }


    private void OnTouchMoved(Finger finger)
    {
        TrackSwipe();
        TrackDrag();
        TrackPinch();
        TrackRotate();
    }


    private void OnTouchEnded(Finger finger)
    {
        activeTouches--;

        if (activeTouches == 0)
        {
            touchesReset = true;

            IsTapPerformed();
            IsMultiTapPerformed();
            IsSlowTapPerformed();

            IsSwipeEnded();
            IsDragEnded();
        }
        if (activeTouches != 2)
        {
            IsPinchEnded();
            IsRotateEnded();
        }
    }
    #endregion


    #region Gestures

    #region Tap
    private void IsTapStarted()
    {
        if (!tap) return;

        if (tapsInteraction && multiTap && attemptingMultiTap) return;

        attemptingTap = true;
        lastTapTemporaryPosition = Touch.activeTouches[0].screenPosition;
        tapStartingTime = Time.time;

        StartCoroutine(TapTrackingCR());

        onTapStarted?.Invoke();
    }


    private IEnumerator TapTrackingCR()
    {
        while (attemptingTap)
        {
            if (Time.time - tapStartingTime >= maxTapDuration)
            {
                onTapCanceled?.Invoke();

                attemptingTap = false;
            }

            yield return null;
        }
    }


    private void IsTapPerformed()
    {
        if (!tap) return;

        if (Time.time - tapStartingTime < gesturesSettings.MaxTapDuration)
        {
            attemptingTap = false;

            if (tapsInteraction) return;

            lastTapPosition = lastTapTemporaryPosition;
            lastTapDuration = Time.time - tapStartingTime;

            onTapPerformed?.Invoke();
        }
    }
    #endregion


    #region MultiTap
    private void IsMultiTapStarted()
    {
        if (!multiTap) return;

        multiTapCounter++;
        holdingMultiTap = true;
        lastMultiTapTemporaryPosition = Touch.activeTouches[0].screenPosition;
        multiTapTimer = Time.time;

        if (tapsInteraction && multiTapCounter == 2)
        {
            onTapCanceled?.Invoke();

            attemptingTap = false;
        }

        if (!attemptingMultiTap)
        {
            attemptingMultiTap = true;
            multiTapStartingTime = Time.time;

            StartCoroutine(MultiTapTrackingCR());

            onMultiTapStarted?.Invoke();
        }
    }


    private IEnumerator MultiTapTrackingCR()
    {
        while (attemptingMultiTap)
        {
            if (holdingMultiTap)
            {
                if (Time.time - multiTapTimer >= maxMultiTapDuration)
                {
                    onMultiTapCanceled?.Invoke();

                    ResetMultiTap(false);
                }
            }
            else
            {
                if (Time.time - multiTapTimer >= maxMultiTapSpacing)
                {
                    onMultiTapCanceled?.Invoke();

                    ResetMultiTap(true);
                }
            }

            yield return null;
        }
    }


    private void IsMultiTapPerformed()
    {
        if (!multiTap) return;

        holdingMultiTap = false;
        multiTapTimer = Time.time;

        if (multiTapCounter == multiTapCount)
        {
            ResetMultiTap(false);

            lastMultiTapPosition = lastMultiTapTemporaryPosition;
            lastMultiTapDuration = Time.time - multiTapStartingTime;

            onMultiTapPerformed?.Invoke();
        }
    }


    private void ResetMultiTap(bool checkSingleTap)
    {
        if (tapsInteraction && checkSingleTap && multiTapCounter == 1)
        {
            lastTapPosition = lastTapTemporaryPosition;
            lastTapDuration = Time.time - tapStartingTime - maxMultiTapSpacing;

            onTapPerformed?.Invoke();
        }

        attemptingMultiTap = false;
        multiTapCounter = 0;
    }
    #endregion


    #region SlowTap
    private void IsSlowTapStarted()
    {
        if (!slowTap) return;

        if (tapsInteraction && multiTap && attemptingMultiTap) return;

        attemptingSlowTap = true;
        slowTapReady = false;
        lastSlowTapTemporaryPosition = Touch.activeTouches[0].screenPosition;
        slowTapStartingTime = Time.time;

        slowTapCR = StartCoroutine(SlowTapTrackingCR());

        onSlowTapStarted?.Invoke();
    }


    private IEnumerator SlowTapTrackingCR()
    {
        yield return slowTapDelayWFS;
        slowTapReady = true;
    }


    private void IsSlowTapPerformed()
    {
        if (!slowTap) return;

        if (!attemptingSlowTap) return;
        attemptingSlowTap = false;

        if (slowTapReady)
        {
            lastSlowTapPosition = lastSlowTapTemporaryPosition;
            lastSlowTapDuration = Time.time - slowTapStartingTime;

            onSlowTapPerformed?.Invoke();
        }
        else
        {
            if (slowTapCR != null)
                StopCoroutine(slowTapCR);

            onSlowTapCanceled?.Invoke();
        }
    }
    #endregion


    #region Drag
    private void IsDragStarted()
    {
        if (!drag) return;

        dragTriggered = false;
        dragStartingPosition = Touch.activeTouches[0].screenPosition;
        dragPreviousPosition = dragStartingPosition;
    }


    private void TrackDrag()
    {
        if (!drag) return;

        if (dragSwipeInteraction && swipe && swipeTriggered) return;

        if (!dragTriggered && Vector2.SqrMagnitude(Touch.activeTouches[0].screenPosition - dragStartingPosition) < Mathf.Pow(dragTriggerDistance, 2)) return;

        if (!dragTriggered)
        {
            dragTriggered = true;

            onDragStarted?.Invoke();
        }

        dragPosition = Touch.activeTouches[0].screenPosition;
        dragVector = dragPosition - dragPreviousPosition;
        dragDirection = dragVector.normalized;
        dragSpeed = dragVector.magnitude;

        onDragPerformed?.Invoke();

        dragPreviousPosition = dragPosition;
    }


    private void IsDragEnded()
    {
        if (!drag) return;

        if (dragSwipeInteraction && swipeTriggered) return;

        if (dragTriggered)
            onDragEnded?.Invoke();
    }
    #endregion


    #region Swipe
    private void IsSwipeStarted()
    {
        if (!swipe) return;

        swipeTriggered = false;
        swipeStopped = false;
        lastSwipeDuration = -1;
        swipePreviousPosition = Touch.activeTouches[0].screenPosition;
    }


    private void TrackSwipe()
    {
        if (!swipe) return;

        if (dragSwipeInteraction && drag && dragTriggered) return;

        if (swipeStopped) return;

        swipeVector = Touch.activeTouches[0].screenPosition - swipePreviousPosition;
        swipeCurrentSqrSpeed = swipeVector.sqrMagnitude;

        if (swipeCurrentSqrSpeed < Mathf.Pow(swipeTriggerSpeed, 2))
        {
            if (swipeTriggered)
            {
                swipeStopped = true;

                lastSwipeDuration = Time.time - swipeStartingTime;

                onSwipeStopped?.Invoke();
            }

            return;
        }

        if (!swipeTriggered)
        {
            swipeSpeed = swipeVector.magnitude;
            swipeStartingTime = Time.time;
            swipeDirection = swipeVector.normalized;

            onSwipePerformed?.Invoke();
        }

        swipePreviousPosition = Touch.activeTouches[0].screenPosition;

        if (!swipeTriggered)
        {
            swipeTriggered = true;
            TriggerSwipeDirectionalEvent();
        }
    }


    private void TriggerSwipeDirectionalEvent()
    {
        float upAffinity = Vector2.Dot(swipeDirection, Vector2.up);
        float rightAffinity = Vector2.Dot(swipeDirection, Vector2.right);

        if (upAffinity > cosFourtyFive)
            onSwipeUpPerformed?.Invoke();
        else if (upAffinity < -cosFourtyFive)
            onSwipeDownPerformed?.Invoke();
        else
        {
            if (rightAffinity >= cosFourtyFive)
                onSwipeRightPerformed?.Invoke();
            else
                onSwipeLeftPerformed?.Invoke();
        }
    }


    private void IsSwipeEnded()
    {
        if (!swipe) return;

        if (dragSwipeInteraction && dragTriggered) return;

        if (swipeTriggered)
        {
            if (lastSwipeDuration < 0)
                lastSwipeDuration = Time.time - swipeStartingTime;

            onSwipeLifted?.Invoke();
        }
    }
    #endregion


    #region Pinch
    private void IsPinchStarted()
    {
        if (!pinch) return;

        pinching = true;
        pinchingMovementStarted = false;

        pinchPreviousSqrDistance = Vector2.SqrMagnitude(Touch.activeTouches[1].screenPosition - Touch.activeTouches[0].screenPosition);
        pinchCenter = (Touch.activeTouches[0].screenPosition + Touch.activeTouches[1].screenPosition) / 2;
        pinchDistance = Mathf.Sqrt(pinchPreviousSqrDistance);

        onPinchStarted?.Invoke();
    }


    private void TrackPinch()
    {
        if (!pinch) return;

        if (!pinching) return;

        pinchCurrentSqrDistance = Vector2.SqrMagnitude(Touch.activeTouches[1].screenPosition - Touch.activeTouches[0].screenPosition);
        pinchCenter = (Touch.activeTouches[0].screenPosition + Touch.activeTouches[1].screenPosition) / 2;
        pinchDistance = Mathf.Sqrt(pinchCurrentSqrDistance);

        if (pinchCurrentSqrDistance < pinchPreviousSqrDistance)
        {
            if (!pinchingIn || !pinchingMovementStarted)
            {
                pinchingIn = true;

                if (pinchingMovementStarted)
                    onPinchOutEnded?.Invoke();
                onPinchInStarted?.Invoke();
            }

            onPinchInPerformed?.Invoke();
            onPinchPerformed?.Invoke();
        }
        else if (pinchCurrentSqrDistance > pinchPreviousSqrDistance)
        {
            if (pinchingIn || !pinchingMovementStarted)
            {
                pinchingIn = false;

                if (pinchingMovementStarted)
                    onPinchInEnded?.Invoke();
                onPinchOutStarted?.Invoke();
            }

            onPinchOutPerformed?.Invoke();
            onPinchPerformed?.Invoke();
        }

        pinchPreviousSqrDistance = pinchCurrentSqrDistance;

        if (!pinchingMovementStarted)
            pinchingMovementStarted = true;
    }


    private void IsPinchEnded()
    {
        if (!pinch) return;

        if (!pinching) return;

        pinching = false;

        if (pinchingIn)
            onPinchInEnded?.Invoke();
        else
            onPinchOutEnded?.Invoke();

        onPinchEnded?.Invoke();
    }
    #endregion


    #region Rotate
    private void IsRotateStarted()
    {
        if (!rotate) return;

        rotating = true;
        rotationStarted = false;

        rotationCenter = (Touch.activeFingers[0].screenPosition + Touch.activeFingers[1].screenPosition) / 2;
        rotationPreviousVector = (Touch.activeFingers[0].screenPosition - rotationCenter).normalized;
        totalRotation = 0;

        onRotateStarted?.Invoke();
    }


    private void TrackRotate()
    {
        if (!rotate) return;

        if (!rotating) return;

        rotationCenter = (Touch.activeFingers[0].screenPosition + Touch.activeFingers[1].screenPosition) / 2;
        rotationCurrentVector = (Touch.activeFingers[0].screenPosition - rotationCenter).normalized;

        rotationDelta = Mathf.Asin(Mathf.Clamp(Vector3.Cross(rotationPreviousVector, rotationCurrentVector).z, -1f, 1f)) * Mathf.Rad2Deg;
        totalRotation += rotationDelta;

        if (rotationDelta > 0)
        {
            if (rotatingClockwise || !rotationStarted)
            {
                rotatingClockwise = false;

                if (rotationStarted)
                    onRotateClockwiseEnded.Invoke();
                onRotateCounterclockwiseStarted?.Invoke();
            }

            onRotateCounterclockwisePerformed?.Invoke();
            onRotatePerformed?.Invoke();
        }
        else if (rotationDelta < 0)
        {
            if (!rotatingClockwise || !rotationStarted)
            {
                rotatingClockwise = true;

                if (rotationStarted)
                    onRotateCounterclockwiseEnded.Invoke();
                onRotateClockwiseStarted?.Invoke();
            }

            onRotateClockwisePerformed?.Invoke();
            onRotatePerformed?.Invoke();
        }

        rotationPreviousVector = rotationCurrentVector;

        if (!rotationStarted && rotationDelta != 0)
            rotationStarted = true;
    }


    private void IsRotateEnded()
    {
        if (!rotate) return;

        if (!rotating) return;

        rotating = false;

        if (rotatingClockwise)
            onRotateClockwiseEnded?.Invoke();
        else
            onRotateCounterclockwiseEnded?.Invoke();

        onRotateEnded?.Invoke();
    }
    #endregion

    #endregion

    #endregion
}

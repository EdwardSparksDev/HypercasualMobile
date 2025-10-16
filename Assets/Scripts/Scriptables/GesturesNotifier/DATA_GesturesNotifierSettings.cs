using System;
using UnityEngine;


[CreateAssetMenu(fileName = "GesturesNotifier.inputsettings", menuName = "Scriptable Objects/Touch/GesturesNotifierSettings")]
public class DATA_GesturesNotifierSettings : ScriptableObject
{
    #region Data

    #region Serialized
    [Header("Tap")]
    [Tooltip("Time (in seconds) within with a control has to be released again for it to register as a tap. If the control is held for longer than this time, the tap is canceled.")]
    [SerializeField, Min(0)] float maxTapDuration;

    [Header("MultiTap")]
    [Tooltip("How many taps need to be performed in succession. Two means double-tap, three means triple-tap, and so on.")]
    [SerializeField, Min(2)] int multiTapCount;
    [Tooltip("The maximum delay (in seconds) allowed between each tap. If this time is exceeded, the multi-tap is canceled.")]
    [SerializeField, Min(0)] float maxMultiTapSpacing;
    [Tooltip("Time (in seconds) within with a control has to be released again for it to register as a tap. If the control is held for longer than this time, the tap is canceled.")]
    [SerializeField, Min(0)] float maxMultiTapDuration;

    [Header("SlowTap")]
    [Tooltip("Minimum time (in seconds) that a control has to be held for it to register as a slow tap. If the control is released before this time, the slow tap is canceled.")]
    [SerializeField, Min(0)] float minSlowTapDuration;

    [Header("Drag")]
    [Tooltip("Minimum distance to travel before triggering the drag event. It works as a deadzone around the initial touched point.")]
    [SerializeField, Min(0)] float dragTriggerDistance;

    [Header("Swipe")]
    [Tooltip("Miniumum speed to be surpassed in order to trigger the swipe event.")]
    [SerializeField, Min(0)] float swipeTriggerSpeed;
    #endregion


    #region Events
    public Action onSettingsChanged;
    #endregion


    #region Properties
    public float MaxTapDuration => maxTapDuration;
    public int MultiTapCount => multiTapCount;
    public float MaxMultiTapSpacing => maxMultiTapSpacing;
    public float MaxMultiTapDuration => maxMultiTapDuration;
    public float MinSlowTapDuration => minSlowTapDuration;
    public float DragTriggerDistance => dragTriggerDistance;
    public float SwipeTriggerSpeed => swipeTriggerSpeed;
    #endregion

    #endregion


    #region Mono
    private void OnValidate()
    {
        onSettingsChanged?.Invoke();
    }
    #endregion
}

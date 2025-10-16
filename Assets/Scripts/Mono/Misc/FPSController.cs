using TMPro;
using UnityEngine;


public class FPSController : MonoBehaviour
{
    #region Data
    TMP_Text txt_Button;
    #endregion


    #region Mono
    private void Awake()
    {
        txt_Button = GetComponentInChildren<TMP_Text>();

        txt_Button.text = $"{GameManager.CurrentFPS} FPS";
    }


    private void OnEnable()
    {
        GameManager.fpsChanged += OnFpsChanged;
    }


    private void OnDisable()
    {
        GameManager.fpsChanged -= OnFpsChanged;
    }
    #endregion


    #region Methods
    public void ChangeFPS()
    {
        GameManager.changeFps?.Invoke();
    }


    private void OnFpsChanged(int value)
    {
        txt_Button.text = $"{value} FPS";
    }
    #endregion
}

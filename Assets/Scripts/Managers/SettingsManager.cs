using System;
using UnityEngine;

public class SettingsManager : Singleton<SettingsManager>
{
    #region DATA
    public MobileSettings currentSettings;

    //ACTIONS

    public static Action<bool> changedNotificationEnabled;
    public static Action<bool> changedVibrationEnabled;

    public static Action<float> changedMusicVolume;
    public static Action<float> changedSFXVolume;

    public static Action<E_Languages> changedLanguage;
    public static Action<E_GraphicQuality> changedGraphicQuality;

    #endregion

    #region METHODS
    protected override void Awake()
    {
        //LoadFileToCurrentSettings
        base.Awake();
        currentSettings = new MobileSettings();
    }

    private void OnEnable()
    {
        changedMusicVolume += OnChangeMusicVolume;
        changedSFXVolume += OnChangeSFXVolume;
    }

    private void OnDisable()
    {
        changedMusicVolume -= OnChangeMusicVolume;
        changedSFXVolume -= OnChangeSFXVolume;
    }

    public void OnChangeMusicVolume(float value) { currentSettings.musicVolume = value; Debug.Log($"Changed music volume to : {currentSettings.musicVolume}"); }
    public void OnChangeSFXVolume(float value) { currentSettings.sfxVolume = value; Debug.Log($"Changed sfx volume to : {currentSettings.sfxVolume}"); }
    public void ChangeNotificationEnabled()
    {
        currentSettings.enableNotification = !currentSettings.enableNotification;
        changedNotificationEnabled?.Invoke(currentSettings.enableNotification);
        Debug.Log($"Changed notification to : {currentSettings.enableNotification}");
    }
    public void ChangeVibrationEnabled()
    {
        currentSettings.enableVibration = !currentSettings.enableVibration;
        changedVibrationEnabled?.Invoke(currentSettings.enableVibration);
        Debug.Log($"Changed vibration to : {currentSettings.enableVibration}");
    }
    public void ChangeGraphicQuality()
    {
        currentSettings.graphicQuality++;
        if (currentSettings.graphicQuality > E_GraphicQuality.HIGH)
            currentSettings.graphicQuality = E_GraphicQuality.LOW;
        QualitySettings.SetQualityLevel((int)currentSettings.graphicQuality);
        changedGraphicQuality?.Invoke(currentSettings.graphicQuality);
        Debug.Log($"Changed graphic quality to : {currentSettings.graphicQuality}");
    }
    public void ChangeLanguage()
    {
        currentSettings.language++;
        if (currentSettings.language > E_Languages.AUSTRIAN)
            currentSettings.language = E_Languages.ITALIAN;
        changedLanguage?.Invoke(currentSettings.language);
        Debug.Log($"Changed Language to : {currentSettings.language}");
    }
    #endregion
}

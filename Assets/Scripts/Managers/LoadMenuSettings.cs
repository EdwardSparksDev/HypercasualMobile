using System;
using UnityEngine;
using UnityEngine.UI;

public class LoadMenuSettings : MonoBehaviour
{
    #region DATA

    [SerializeField] private GameObject enabledVibrationButton, disabledVibrationButton;
    [SerializeField] private GameObject enabledNotificationButton, disabledNotificationButton;
    [SerializeField] private GameObject lowSettingsTxt, mediumSettingsTxt, highSettingsTxt;
    [SerializeField] private Image languageIcon;
    [SerializeField] private Slider musicVolumeSlider, sfxVolumeSlider;
    [SerializeField] private LanguageSpriteAssociation[] spriteLanguageAssociation;

    #endregion


    #region MONOBEHAVIOUR

    private void OnEnable()
    {
        SettingsManager.changedGraphicQuality += OnChangedGraphicQuality;
        SettingsManager.changedLanguage += OnChangedLanguage;
    }

    private void OnDisable()
    {
        SettingsManager.changedGraphicQuality -= OnChangedGraphicQuality;
        SettingsManager.changedLanguage -= OnChangedLanguage;
        
    }
    private void Start()
    {
        musicVolumeSlider.onValueChanged.AddListener(ChangeMusicSliderVolume);
        sfxVolumeSlider.onValueChanged.AddListener(ChangeSFXSliderVolume);

        ResetButtonStates();
        LoadSettingsStates();
    }

    #endregion


    #region METHODS

    private void ChangeMusicSliderVolume(float valueChanged)
    {
        SettingsManager.changedMusicVolume?.Invoke(valueChanged);
    }
    private void ChangeSFXSliderVolume(float valueChanged)
    {
        SettingsManager.changedSFXVolume?.Invoke(valueChanged);
    }
    private void ResetButtonStates()
    {
        enabledVibrationButton.SetActive(false);
        disabledVibrationButton.SetActive(false);
        enabledNotificationButton.SetActive(false);
        disabledNotificationButton.SetActive(false);
        lowSettingsTxt.SetActive(false);
        mediumSettingsTxt.SetActive(false);
        highSettingsTxt.SetActive(false);
    }

    private void LoadSettingsStates()
    {
        MobileSettings currentSettings = currentSettings = SettingsManager.Instance.currentSettings;

        if(currentSettings.enableNotification)
            enabledNotificationButton.SetActive(true);
        else
            disabledNotificationButton.SetActive(true);

        if(currentSettings.enableVibration)
            enabledVibrationButton.SetActive(true);
        else
            disabledVibrationButton.SetActive(false);

        musicVolumeSlider.value = currentSettings.musicVolume;
        sfxVolumeSlider.value = currentSettings.sfxVolume;

        OnChangedLanguage(currentSettings.language);
        OnChangedGraphicQuality(currentSettings.graphicQuality);
    }


    private void OnChangedLanguage(E_Languages languages)
    {
        foreach (LanguageSpriteAssociation element in spriteLanguageAssociation)
        {
            if (element.language == languages)
            {   
                languageIcon.sprite = element.sprite;
                break;
            }
        }
    }

    private void OnChangedGraphicQuality(E_GraphicQuality quality)
    {
        lowSettingsTxt.SetActive(false);
        mediumSettingsTxt.SetActive(false);
        highSettingsTxt.SetActive(false);

        switch (quality)
        {
            case E_GraphicQuality.LOW:
                lowSettingsTxt.SetActive(true);
                break;
            case E_GraphicQuality.MEDIUM:
                mediumSettingsTxt.SetActive(true);
                break;
            case E_GraphicQuality.HIGH:
                highSettingsTxt.SetActive(true);
                break;
        }
    }

 
    #endregion

    [Serializable]
    internal struct LanguageSpriteAssociation
    {
        public E_Languages language;
        public Sprite sprite;
    }

}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobileSettings
{
    public E_GraphicQuality graphicQuality;
    public bool enableNotification;
    public bool enableVibration;
    public E_Languages language;
    public float musicVolume;
    public float sfxVolume;

    public MobileSettings()
    {
        graphicQuality = E_GraphicQuality.MEDIUM;
        enableNotification = true;
        enableVibration = true;
        language = E_Languages.ENGLISH;
        musicVolume = 1f;
        sfxVolume = 1f;
    }
    public MobileSettings(E_GraphicQuality graphicQuality, bool enableNotification, bool enableVibration, E_Languages language, float musicVolume, float sfxVolume)
    {
        this.graphicQuality = graphicQuality;
        this.enableNotification = enableNotification;
        this.enableVibration = enableVibration;
        this.language = language;
        this.musicVolume = musicVolume;
        this.sfxVolume = sfxVolume;
    }
}

using UnityEngine;

public class AudioSourceSettings
{
    #region Data
    public bool loop = false;
    public int priority = 128;
    public float volume = 1;
    public float pitch = 1;
    public float stereoPan = 0;
    public float spatialBlend = 0;
    public float reverbZoneMix = 1;

    public float dopplerLevel = 0;
    public float spread = 0;
    public AudioRolloffMode rolloffMode = AudioRolloffMode.Logarithmic;
    public float minDistance = 1;
    public float maxDistance = 500;

    public bool fadeIn = false;
    public float fadeInTime = 0;
    public bool fadeOut = false;
    public float fadeOutTime = 0;
    #endregion
}

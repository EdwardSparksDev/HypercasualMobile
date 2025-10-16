using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


public class MuteButton : MonoBehaviour
{
    #region Data
    [Header("Settings")]
    [SerializeField] string audioMixerGroupRef;

    [Header("References")]
    [SerializeField] AudioMixer masterMixer;
    [SerializeField] Image img_RedBar;
    #endregion


    #region Mono
    private void Awake()
    {
        img_RedBar.gameObject.SetActive(false);
    }


    private void OnEnable()
    {
        float mixerGroupVolume;
        masterMixer.GetFloat(audioMixerGroupRef, out mixerGroupVolume);
        img_RedBar.gameObject.SetActive(mixerGroupVolume == 0f);
    }
    #endregion


    #region Methods
    public void ToggleMixerGroupVolume()
    {
        img_RedBar.gameObject.SetActive(!img_RedBar.gameObject.activeSelf);
        masterMixer.SetFloat(audioMixerGroupRef, img_RedBar.gameObject.activeSelf ? 0 : 1);
    }
    #endregion
}

using UnityEngine;


public class SoundInjector : MonoBehaviour
{
    #region Data
    [Header("Settings")]
    [SerializeField] E_MixerTypes mixer;
    [SerializeField] AudioClip clip;
    [SerializeField] string referenceTag;

    [Space(10), SerializeField] bool looping;
    [SerializeField, Range(0, 1)] float volume;
    #endregion


    #region Mono
    private void Start()
    {
        SoundManager.Instance.PlaySound2D(E_MixerTypes.MUSIC, clip, referenceTag,
            looping ? new AudioSourceSettings { loop = true, volume = volume } : null);
    }
    #endregion
}

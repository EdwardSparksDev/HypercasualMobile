using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;


public class SoundManager : Singleton<SoundManager>
{
    #region Data

    #region Local
    List<Transform> mixerParents;

    List<AudioSource> musicSources;
    List<AudioSource> sfxSources;
    List<AudioSource> dialogueSources;
    List<AudioSource> uiSources;

    Dictionary<string, AudioSource> playingMusicSources;
    Dictionary<string, AudioSource> playingSfxSources;
    Dictionary<string, AudioSource> playingDialogueSources;
    Dictionary<string, AudioSource> playingUiSources;

    Dictionary<AudioSource, Coroutine> fadeInPairs;
    Dictionary<AudioSource, Coroutine> fadeOutPairs;
    #endregion


    #region Serialized
    [Header("Mixers")]
    [SerializeField] AudioMixerGroup musicMixerGroup;
    [SerializeField] AudioMixerGroup sfxMixerGroup;
    [SerializeField] AudioMixerGroup dialogueMixerGroup;
    [SerializeField] AudioMixerGroup uiMixerGroup;

    [Space(10), Header("Settings")]
    [SerializeField] int preloadedMusicChannels;
    [SerializeField] int preloadedSFXChannels;
    [SerializeField] int preloadedDialogueChannels;
    [SerializeField] int preloadedUiChannels;
    #endregion

    #endregion


    #region Mono
    protected override void Awake()
    {
        base.Awake();

        InitializeAllChannels();
    }
    #endregion


    #region Methods

    #region Initialization
    private void InitializeAllChannels()
    {
        mixerParents = new List<Transform>();

        InitializeAudioChannels(musicMixerGroup, preloadedMusicChannels, ref musicSources);
        playingMusicSources = new Dictionary<string, AudioSource>();

        InitializeAudioChannels(sfxMixerGroup, preloadedSFXChannels, ref sfxSources);
        playingSfxSources = new Dictionary<string, AudioSource>();

        InitializeAudioChannels(dialogueMixerGroup, preloadedDialogueChannels, ref dialogueSources);
        playingDialogueSources = new Dictionary<string, AudioSource>();

        InitializeAudioChannels(uiMixerGroup, preloadedUiChannels, ref uiSources);
        playingUiSources = new Dictionary<string, AudioSource>();

        fadeInPairs = new Dictionary<AudioSource, Coroutine>();
        fadeOutPairs = new Dictionary<AudioSource, Coroutine>();
    }


    private void InitializeAudioChannels(AudioMixerGroup mixerGroup, int preloadCount, ref List<AudioSource> sourcesHolder)
    {
        sourcesHolder = new List<AudioSource>();

        GameObject channelsGroup = new GameObject(mixerGroup.name);
        channelsGroup.transform.parent = transform;
        channelsGroup.isStatic = true;

        mixerParents.Add(channelsGroup.transform);

        for (int i = 0; i < preloadCount; i++)
            AddAudioSource(mixerGroup, i, channelsGroup.transform, ref sourcesHolder);
    }


    private void AddAudioSource(AudioMixerGroup mixerGroup, int index, Transform parent, ref List<AudioSource> sourcesHolder)
    {
        AudioSource audioSource = new GameObject(mixerGroup.name + "_AudioSource_" + index).AddComponent<AudioSource>();
        audioSource.transform.parent = parent.transform;
        if (mixerGroup != null)
            audioSource.outputAudioMixerGroup = mixerGroup;
        audioSource.gameObject.isStatic = true;

        sourcesHolder.Add(audioSource);
    }
    #endregion


    #region Interaction
    public void PlaySound2D(E_MixerTypes mixerType, AudioClip clip, string referenceTag, AudioSourceSettings settings = null)
    {
        FreeIdleAudioSourcesByMixerType(mixerType);

        AudioSource source = GetAudioSource(mixerType, referenceTag);
        source.clip = clip;

        if (settings == null)
            settings = new AudioSourceSettings();
        settings.spatialBlend = 0;
        LoadAudioSourceSettings(ref source, ref settings);

        GetPlayingAudioSources(mixerType)[referenceTag] = source;
        source.Play();
    }


    public void PlaySoundAtLocation(E_MixerTypes mixerType, AudioClip clip, Vector3 position, string referenceTag, AudioSourceSettings settings = null)
    {
        FreeIdleAudioSourcesByMixerType(mixerType);

        AudioSource source = GetAudioSource(mixerType, referenceTag);
        source.transform.position = position;
        source.clip = clip;

        if (settings == null)
            settings = new AudioSourceSettings();
        LoadAudioSourceSettings(ref source, ref settings);

        GetPlayingAudioSources(mixerType)[referenceTag] = source;
        source.Play();
    }


    public void StopSound(E_MixerTypes mixerType, string referenceTag)
    {
        if (GetPlayingAudioSources(mixerType).ContainsKey(referenceTag))
        {
            AudioSource source = GetPlayingAudioSources(mixerType)[referenceTag];
            source.Stop();

            if (fadeInPairs.ContainsKey(source))
            {
                StopCoroutine(fadeInPairs[source]);
                fadeInPairs.Remove(source);
            }

            if (fadeOutPairs.ContainsKey(source))
            {
                StopCoroutine(fadeOutPairs[source]);
                fadeOutPairs.Remove(source);
            }
        }

        FreeIdleAudioSourcesByMixerType(mixerType);
    }
    #endregion


    #region Utility
    private void LoadAudioSourceSettings(ref AudioSource source, ref AudioSourceSettings settings)
    {
        source.loop = settings.loop;
        source.priority = settings.priority;
        source.volume = settings.volume;
        source.pitch = settings.pitch;
        source.panStereo = settings.stereoPan;
        source.spatialBlend = settings.spatialBlend;
        source.reverbZoneMix = settings.reverbZoneMix;

        source.dopplerLevel = settings.dopplerLevel;
        source.spread = settings.spread;
        source.rolloffMode = settings.rolloffMode;
        source.minDistance = settings.minDistance;
        source.maxDistance = settings.maxDistance;

        if (settings.fadeIn)
        {
            if (settings.pitch <= 0)
                Debug.LogError("Negative pitch values will disable the fadeIn functionality!");
            else
            {
                if (fadeInPairs.ContainsKey(source))
                    StopCoroutine(fadeInPairs[source]);
                fadeInPairs[source] = StartCoroutine(FadeInCR(source, settings.volume, settings.fadeInTime));
            }
        }

        if (settings.fadeOut)
        {
            if (settings.pitch <= 0)
                Debug.LogError("Negative pitch values will disable the fadeOut functionality!");
            else
            {
                if (fadeOutPairs.ContainsKey(source))
                    StopCoroutine(fadeOutPairs[source]);
                fadeOutPairs[source] = StartCoroutine(FadeOutCR(source, settings.volume, settings.fadeOutTime));
            }
        }
    }


    private void FreeIdleAudioSources(ref Dictionary<string, AudioSource> playingSources)
    {
        List<string> toBeDeleted = new List<string>();

        foreach (KeyValuePair<string, AudioSource> pair in playingSources)
            if (!pair.Value.isPlaying)
                toBeDeleted.Add(pair.Key);

        for (int i = 0; i < toBeDeleted.Count; i++)
            playingSources.Remove(toBeDeleted[i]);
    }


    private void FreeIdleAudioSourcesByMixerType(E_MixerTypes mixerType)
    {
        switch (mixerType)
        {
            case E_MixerTypes.MUSIC:
                FreeIdleAudioSources(ref playingMusicSources);
                break;

            case E_MixerTypes.SFX:
                FreeIdleAudioSources(ref playingSfxSources);
                break;

            case E_MixerTypes.DIALOGUE:
                FreeIdleAudioSources(ref playingDialogueSources);
                break;

            case E_MixerTypes.UI:
                FreeIdleAudioSources(ref playingUiSources);
                break;

            default:
                throw new System.Exception($"Mixer type \"{mixerType}\" has not been implemented in FreeIdleAudioSourcesByMixerType(E_MixerTypes)!");
        }
    }


    private ref Dictionary<string, AudioSource> GetPlayingAudioSources(E_MixerTypes mixerType)
    {
        switch (mixerType)
        {
            case E_MixerTypes.MUSIC:
                return ref playingMusicSources;

            case E_MixerTypes.SFX:
                return ref playingSfxSources;

            case E_MixerTypes.DIALOGUE:
                return ref playingDialogueSources;

            case E_MixerTypes.UI:
                return ref playingUiSources;

            default:
                throw new System.Exception($"Missing playing sources Dictionary for the mixer type \"{mixerType}\"!");
        }
    }


    private AudioSource GetAudioSource(E_MixerTypes mixerType, string referenceTag)
    {
        //Check if the referenceTag is already being used
        Dictionary<string, AudioSource> playingSources = GetPlayingAudioSources(mixerType);

        if (playingSources.ContainsKey(referenceTag))
        {
            Debug.LogWarning($"The referenceTag \"{referenceTag}\" is already being used and it's currently being overwritten.");
            return playingSources[referenceTag];
        }

        //If the referenceTag is not being used, check if an already existing audioSource of type <mixerType> is available, else instantiate it
        return GetAvailableAudioSource(mixerType);
    }


    private AudioSource GetAvailableAudioSource(E_MixerTypes mixerType)
    {
        switch (mixerType)
        {
            case E_MixerTypes.MUSIC:
                return GetAvailableAudioSourceByMixerType(mixerType, musicMixerGroup, ref musicSources);

            case E_MixerTypes.SFX:
                return GetAvailableAudioSourceByMixerType(mixerType, sfxMixerGroup, ref sfxSources);

            case E_MixerTypes.DIALOGUE:
                return GetAvailableAudioSourceByMixerType(mixerType, dialogueMixerGroup, ref dialogueSources);

            case E_MixerTypes.UI:
                return GetAvailableAudioSourceByMixerType(mixerType, uiMixerGroup, ref uiSources);

            default:
                throw new System.Exception($"Mixer type \"{mixerType}\" has not been implemented in GetAvailableAudioSource(E_MixerTypes)!");
        }
    }


    private AudioSource GetAvailableAudioSourceByMixerType(E_MixerTypes mixerType, AudioMixerGroup mixerGroup, ref List<AudioSource> sources)
    {
        //Get first available audio source of type <mixerType> which is not currently playing (if available)
        for (int i = 0; i < sources.Count; i++)
            if (!sources[i].isPlaying)
                return sources[i];

        //Else instantiate and return new AudioSource of type <mixerType>
        AddAudioSource(mixerGroup, sources.Count, mixerParents[(int)mixerType], ref sources);
        return sources[sources.Count - 1];
    }
    #endregion


    #region Fading
    private IEnumerator FadeInCR(AudioSource source, float targetVolume, float fadeInTime)
    {
        source.volume = 0;

        float t = 0;
        while (t < fadeInTime)
        {
            t += Time.deltaTime * source.pitch;
            source.volume = Mathf.Lerp(0, targetVolume, t / fadeInTime);
            yield return null;
        }

        if (source.loop)
        {
            yield return new WaitForSeconds(source.clip.length - fadeInTime);

            Coroutine cr = fadeInPairs[source];
            fadeInPairs[source] = StartCoroutine(FadeInCR(source, targetVolume, fadeInTime));
            StopCoroutine(cr);
        }
        else
            fadeInPairs.Remove(source);
    }


    private IEnumerator FadeOutCR(AudioSource source, float startingVolume, float fadeOutTime)
    {
        yield return new WaitForSeconds(source.clip.length - fadeOutTime);

        float t = 0;
        while (t < fadeOutTime)
        {
            t += Time.deltaTime * source.pitch;
            source.volume = Mathf.Lerp(startingVolume, 0, t / fadeOutTime);
            yield return null;
        }

        if (source.loop)
        {
            Coroutine cr = fadeOutPairs[source];
            fadeOutPairs[source] = StartCoroutine(FadeOutCR(source, startingVolume, fadeOutTime));
            StopCoroutine(cr);
        }
        else
            fadeOutPairs.Remove(source);
    }
    #endregion

    #endregion
}

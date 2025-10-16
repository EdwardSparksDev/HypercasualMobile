using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Advertisements;


public class AdsManager : Singleton<AdsManager>, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    #region Data

    #region Local
    Coroutine bannerCR;

    bool showingBanner;
    #endregion


    #region Serialized
    [Header("Settings")]
    [Tooltip("Should testMode be enabled. It is usually required only during developement.")]
    [SerializeField] bool testMode;

    [Tooltip("The iOS game ID provided by the Unity Game Services platform.")]
    [Space(10), SerializeField] string iOSGameId;
    [Tooltip("The android game ID provided by the Unity Game Services platform.")]
    [SerializeField] string androidGameId;

    [Space(10), SerializeField] string iOSAdUnitSuffix;
    [SerializeField] string androidAdUnitSuffix;

    [Space(10), SerializeField] E_AdUnits[] bannerTypeAdUnits;
    #endregion


    #region Events
    //Initialize
    public Action onInitilizationCompleted;
    public Action<UnityAdsInitializationError, string> onInitializationFailed;

    //Load
    public Action<string> onAdLoaded;
    public Action<UnityAdsLoadError, string> onAdFailedToLoad;
    public Action onBannerLoaded;
    public Action<string> onBannerFailedToLoad;

    //Show
    public Action<string, UnityAdsShowError, string> onAdFailedToShow;
    public Action<string> onAdStartedShowing;
    public Action<string> onAdClicked;
    public Action<string, UnityAdsShowCompletionState> onAdCompletedShowing;
    public Action onBannerShown;
    public Action onBannerHidden;
    public Action onBannerClicked;
    #endregion

    #endregion


    #region Mono
    protected override void Awake()
    {
        base.Awake();

        InitializeAds();
    }
    #endregion


    #region Methods

    #region Initialization
    private void InitializeAds()
    {
        if (Advertisement.isSupported)
        {
            if (!Advertisement.isInitialized)
            {
#if UNITY_IOS
                Advertisement.Initialize(iOSGameId, testMode, this);
#elif UNITY_ANDROID || UNITY_EDITOR
                Advertisement.Initialize(androidGameId, testMode, this);
#endif
            }
        }
        else
            LogInitializationError();
    }


    public void OnInitializationComplete()
    {
        onInitilizationCompleted?.Invoke();
    }


    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        onInitializationFailed?.Invoke(error, message);
    }
    #endregion


    #region Loading
    public void LoadNewAd(E_AdUnits adUnit)
    {
        if (Advertisement.isSupported && Advertisement.isInitialized)
        {
            if (!IsBannerTypeAdUnit(adUnit))
                Advertisement.Load(GetAdUnitID(adUnit), this);
            else
            {
                BannerLoadOptions options = new BannerLoadOptions
                {
                    loadCallback = OnBannerLoaded,
                    errorCallback = OnBannerError
                };

                Advertisement.Banner.Load(GetAdUnitID(adUnit), options);
            }
        }
        else
            LogInitializationError();
    }


    public void OnUnityAdsAdLoaded(string placementId)
    {
        onAdLoaded?.Invoke(placementId);
    }


    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        onAdFailedToLoad?.Invoke(error, message);
    }


    private void OnBannerLoaded()
    {
        onBannerLoaded?.Invoke();
    }


    private void OnBannerError(string message)
    {
        onBannerFailedToLoad?.Invoke(message);
    }
    #endregion


    #region Show
    public void ShowAd(E_AdUnits adUnit)
    {
        if (Advertisement.isSupported && Advertisement.isInitialized)
        {
            if (!IsBannerTypeAdUnit(adUnit))
                Advertisement.Show(GetAdUnitID(adUnit), this);
            else
            {
                BannerOptions options = new BannerOptions
                {
                    clickCallback = OnBannerClicked,
                    hideCallback = OnBannerHidden,
                    showCallback = OnBannerShown
                };

                if (Advertisement.Banner.isLoaded)
                {
                    if (!showingBanner)
                        Advertisement.Banner.Show(GetAdUnitID(adUnit), options);
                }
                else
                    Debug.LogError("No banner is currently loaded!");
            }
        }
        else
            LogInitializationError();
    }


    public void ShowBannerTimed(float time)
    {
        if (bannerCR != null)
            StopCoroutine(bannerCR);
        bannerCR = StartCoroutine(ShowBannerTimedCR(time));
    }


    private IEnumerator ShowBannerTimedCR(float time)
    {
        if (Advertisement.isSupported && Advertisement.isInitialized)
        {
            if (Advertisement.Banner.isLoaded)
            {
                if (!showingBanner)
                    ShowAd(E_AdUnits.BANNER);

                yield return new WaitUntil(() => showingBanner);

                yield return new WaitForSeconds(time);

                HideBanner();
            }
            else
                Debug.LogError("No banner is currently loaded!");
        }
        else
            LogInitializationError();

        bannerCR = null;
    }


    public void HideBanner()
    {
        if (Advertisement.isSupported && Advertisement.isInitialized)
        {
            if (Advertisement.Banner.isLoaded)
            {
                if (showingBanner)
                    Advertisement.Banner.Hide();
            }
            else
                Debug.LogError("No banner is currently loaded!");
        }
        else
            LogInitializationError();
    }


    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        onAdFailedToShow?.Invoke(placementId, error, message);
    }


    public void OnUnityAdsShowStart(string placementId)
    {
        onAdStartedShowing?.Invoke(placementId);
    }


    public void OnUnityAdsShowClick(string placementId)
    {
        onAdClicked?.Invoke(placementId);
    }


    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        onAdCompletedShowing?.Invoke(placementId, showCompletionState);
    }


    private void OnBannerShown()
    {
        showingBanner = true;
        onBannerShown?.Invoke();
    }


    private void OnBannerHidden()
    {
        showingBanner = false;
        onBannerHidden?.Invoke();
    }


    private void OnBannerClicked()
    {
        onBannerClicked?.Invoke();
    }
    #endregion


    #region Utility
    private void LogInitializationError()
    {
        if (!Advertisement.isSupported)
            Debug.LogError("The Advertisement package is not supported on the current platform!");
        else if (!Advertisement.isInitialized)
            Debug.LogError("The Advertisement package is yet to be initialized!");
    }


    private bool IsBannerTypeAdUnit(E_AdUnits adUnit)
    {
        for (int i = 0; i < bannerTypeAdUnits.Length; i++)
            if (bannerTypeAdUnits[i] == adUnit)
                return true;
        return false;
    }


    private string GetAdUnitID(E_AdUnits adUnit)
    {
        string prefix = adUnit.ToString();
        prefix = prefix.Substring(0, 1) + prefix.Substring(1).ToLower();

#if UNITY_IOS
        return prefix + iOSAdUnitSuffix;
#elif UNITY_ANDROID || UNITY_EDITOR
        return prefix + androidAdUnitSuffix;
#endif
    }


    public void SetBannerPosition(BannerPosition position)
    {
        if (Advertisement.isSupported && Advertisement.isInitialized)
        {
            if (Advertisement.Banner.isLoaded)
                Debug.LogWarning("Reload banner to apply set position.");
            Advertisement.Banner.SetPosition(position);
        }
        else
            LogInitializationError();
    }
    #endregion

    #endregion
}

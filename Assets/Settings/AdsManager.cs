using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Ump.Api;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

#if UNITY_ANDROID
    private const string BannerAdUnitId = "ca-app-pub-3940256099942544/6300978111";
    private const string InterstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";
    private const string RewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";
#elif UNITY_IOS
    private const string BannerAdUnitId = "ca-app-pub-3940256099942544/2934735716";
    private const string InterstitialAdUnitId = "ca-app-pub-3940256099942544/4411468910";
    private const string RewardedAdUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
    private const string BannerAdUnitId = "ca-app-pub-3940256099942544/6300978111";
    private const string InterstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";
    private const string RewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917";
#endif

    private const float InterstitialMinIntervalSeconds = 180f;

    private BannerView bannerView;
    private AdPosition? requestedBanner;
    private bool initializationStarted;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    private bool isInitialized = false;
    private float lastFullScreenAdRealtime = -999f;

    public event Action OnRewardedAvailabilityChanged;

    public bool IsRewardedReady => rewardedAd != null && rewardedAd.CanShowAd();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        transform.SetParent(null, false);
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureGameAds()
    {
        if (Instance == null && SceneManager.GetActiveScene().name == "GameScene")
            new GameObject("AdsManager").AddComponent<AdsManager>();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenuScene") ShowBannerOnMenuOrResults();
        else if (mode == LoadSceneMode.Single) DestroyBanner();
    }

    private void Start()
    {
        if (Instance != this) return;
        if (SceneManager.GetActiveScene().name == "MainMenuScene" && !requestedBanner.HasValue)
            ShowBannerOnMenuOrResults();
#if UNITY_EDITOR
        InitializeAds();
#else
        ConsentInformation.Update(new ConsentRequestParameters(), error =>
        {
            if (error != null)
            {
                Debug.LogWarning("[AdsManager] " + error);
                TryInitializeWithConsent();
                return;
            }
            ConsentForm.LoadAndShowConsentFormIfRequired(formError =>
            {
                if (formError != null) Debug.LogWarning("[AdsManager] " + formError);
                TryInitializeWithConsent();
            });
        });
#endif
    }

    private void TryInitializeWithConsent()
    {
        if (this && ConsentInformation.CanRequestAds()) InitializeAds();
    }

    // Вызывается из UMP-скрипта ПОСЛЕ проверки согласия, когда CanRequestAds() == true
    public void InitializeAds()
    {
        if (initializationStarted) return;
        initializationStarted = true;

        MobileAds.Initialize((InitializationStatus status) =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (!this) return;
                isInitialized = true;
                if (requestedBanner.HasValue) CreateBanner(requestedBanner.Value);
                LoadInterstitial();
                LoadRewarded();
                NotifyRewardedAvailability();
            });
        });
    }

    private void NotifyRewardedAvailability()
    {
        MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            OnRewardedAvailabilityChanged?.Invoke();
        });
    }

    public void ShowBannerOnMenuOrResults(AdPosition position = AdPosition.Bottom)
    {
        DestroyBanner();
        requestedBanner = position;
        if (!isInitialized) return;
        CreateBanner(position);
    }

    private void CreateBanner(AdPosition position)
    {
        bannerView = new BannerView(BannerAdUnitId, AdSize.Banner, position);
        bannerView.LoadAd(new AdRequest());
    }

    // Вызывай при старте уровня, чтобы баннер не перекрывал HUD и управление
    public void DestroyBanner()
    {
        requestedBanner = null;
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }
    }

    // --- INTERSTITIAL ---
    public void LoadInterstitial()
    {
        if (!isInitialized) return;

        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        InterstitialAd.Load(InterstitialAdUnitId, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogWarning("[AdsManager] Interstitial load failed: " + error);
                    return;
                }

                interstitialAd = ad;
                interstitialAd.OnAdFullScreenContentClosed += () =>
                {
                    MobileAdsEventExecutor.ExecuteInUpdate(() => FinishInterstitial(ad));
                };
                interstitialAd.OnAdFullScreenContentFailed += (AdError adError) =>
                {
                    MobileAdsEventExecutor.ExecuteInUpdate(() => FinishInterstitial(ad));
                };
            });
        });
    }

    private bool interstitialShowing;

    private void FinishInterstitial(InterstitialAd ad)
    {
        if (!this || interstitialAd != ad) return;
        interstitialShowing = false;
        LoadInterstitial();
    }

    // Only ordinary breaks use the cooldown. Completing level one always qualifies.
    public void ShowInterstitialOnBreak()
    {
        if (Time.realtimeSinceStartup - lastFullScreenAdRealtime >= InterstitialMinIntervalSeconds)
            TryShowInterstitial();
    }

    private bool TryShowInterstitial()
    {
        if (!isInitialized || interstitialShowing || interstitialAd == null || !interstitialAd.CanShowAd())
            return false;

        interstitialShowing = true;
        try
        {
            interstitialAd.Show();
            lastFullScreenAdRealtime = Time.realtimeSinceStartup;
            return true;
        }
        catch (Exception error)
        {
            Debug.LogWarning("[AdsManager] Interstitial show failed: " + error.Message);
            FinishInterstitial(interstitialAd);
            return false;
        }
    }

    public System.Collections.IEnumerator ShowLevelTransitionAd()
    {
        // The SDK can pause Unity synchronously inside Show().
        float previousScale = Time.timeScale;
        if (!TryShowInterstitial()) yield break;
        Time.timeScale = 0f;
        try
        {
            while (this && interstitialShowing) yield return null;
        }
        finally
        {
            Time.timeScale = previousScale;
        }
    }

    // --- REWARDED: кнопка "+1 life (ad)" на экране поражения ---
    public void LoadRewarded()
    {
        if (!isInitialized) return;

        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        NotifyRewardedAvailability();

        RewardedAd.Load(RewardedAdUnitId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogWarning("[AdsManager] Rewarded load failed: " + error);
                    NotifyRewardedAvailability();
                    return;
                }

                rewardedAd = ad;
                rewardedAd.OnAdFullScreenContentClosed += () =>
                {
                    MobileAdsEventExecutor.ExecuteInUpdate(() =>
                    {
                        LoadRewarded();
                        NotifyRewardedAvailability();
                    });
                };
                rewardedAd.OnAdFullScreenContentFailed += (AdError adError) =>
                {
                    MobileAdsEventExecutor.ExecuteInUpdate(() =>
                    {
                        LoadRewarded();
                        NotifyRewardedAvailability();
                    });
                };

                NotifyRewardedAvailability();
            });
        });
    }

    public void ShowRewardedForExtraLife(Action onRewardGranted)
    {
        if (!IsRewardedReady)
        {
            NotifyRewardedAvailability();
            return;
        }

        RewardedAd adToShow = rewardedAd;
        rewardedAd = null;
        NotifyRewardedAvailability();

        lastFullScreenAdRealtime = Time.realtimeSinceStartup;
        adToShow.Show((Reward reward) =>
        {
            // Выдаём +1 жизнь ТОЛЬКО здесь (после полного просмотра), не при закрытии окна
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (reward != null)
                {
                    onRewardGranted?.Invoke();
                }
            });
        });
    }

    // Release SDK objects while Unity can still clean up the editor's AdBehaviour.
    private void OnApplicationQuit()
    {
        ReleaseAds();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (Instance == this) Instance = null;
        ReleaseAds();
    }

    private void ReleaseAds()
    {
        isInitialized = false;
        DestroyBanner();
        interstitialAd?.Destroy();
        interstitialAd = null;
        rewardedAd?.Destroy();
        rewardedAd = null;
    }
}
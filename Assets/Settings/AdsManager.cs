using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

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
        DontDestroyOnLoad(gameObject);
    }

    // Вызывается из UMP-скрипта ПОСЛЕ проверки согласия, когда CanRequestAds() == true
    public void InitializeAds()
    {
        if (isInitialized) return;
        isInitialized = true;

        MobileAds.Initialize((InitializationStatus status) =>
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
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

    // --- BANNER: только в меню или на экране результатов ---
    public void ShowBannerOnMenuOrResults(AdPosition position = AdPosition.Bottom)
    {
        if (!isInitialized) return;

        DestroyBanner();
        bannerView = new BannerView(BannerAdUnitId, AdSize.Banner, position);
        bannerView.LoadAd(new AdRequest());
    }

    // Вызывай при старте уровня, чтобы баннер не перекрывал HUD и управление
    public void DestroyBanner()
    {
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }
    }

    // --- INTERSTITIAL: только на естественных паузах, не чаще раза в 3 минуты ---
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
                    MobileAdsEventExecutor.ExecuteInUpdate(LoadInterstitial);
                };
                interstitialAd.OnAdFullScreenContentFailed += (AdError adError) =>
                {
                    MobileAdsEventExecutor.ExecuteInUpdate(LoadInterstitial);
                };
            });
        });
    }

    public void ShowInterstitialOnBreak()
    {
        if (!isInitialized) return;
        if (interstitialAd == null || !interstitialAd.CanShowAd()) return;

        float timeSinceLastAd = Time.realtimeSinceStartup - lastFullScreenAdRealtime;
        if (timeSinceLastAd < InterstitialMinIntervalSeconds) return;

        lastFullScreenAdRealtime = Time.realtimeSinceStartup;
        interstitialAd.Show();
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

    private void OnDestroy()
    {
        DestroyBanner();
        if (interstitialAd != null) interstitialAd.Destroy();
        if (rewardedAd != null) rewardedAd.Destroy();
    }
}
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Api;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance { get; private set; }

    // Официальные тестовые ID Google AdMob для Android
    private const string BANNER_ID       = "ca-app-pub-3940256099942544/6300978111";
    private const string INTERSTITIAL_ID = "ca-app-pub-3940256099942544/1033173712";
    private const string REWARDED_ID     = "ca-app-pub-3940256099942544/5224354917";

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    // Таймер кулдауна для Interstitial (минимум 3 минуты = 180 секунд)
    private float lastInterstitialTime = -180f;
    private const float INTERSTITIAL_COOLDOWN = 180f;

    private Action onInterstitialClosed;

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

    private void Start()
    {
        MobileAds.Initialize(initStatus =>
        {
            LoadBanner();
            LoadInterstitial();
            LoadRewarded();
            UpdateBannerVisibility(SceneManager.GetActiveScene().name);
        });
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateBannerVisibility(scene.name);
    }

    // Баннер виден ТОЛЬКО в главном меню
    private void UpdateBannerVisibility(string sceneName)
    {
        if (bannerView == null) return;

        if (sceneName == "MainMenu" || sceneName == "Menu")
            bannerView.Show();
        else
            bannerView.Hide();
    }

    #region Banner Ad
    public void LoadBanner()
    {
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }

        bannerView = new BannerView(BANNER_ID, AdSize.Banner, AdPosition.Bottom);
        bannerView.LoadAd(new AdRequest());
    }
    #endregion

    #region Interstitial Ad (между уровнями, раз в 3 минуты)
    public void LoadInterstitial()
    {
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        InterstitialAd.Load(INTERSTITIAL_ID, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null) return;

            interstitialAd = ad;
            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                Time.timeScale = 1f;
                LoadInterstitial();
                onInterstitialClosed?.Invoke();
                onInterstitialClosed = null;
            };
            interstitialAd.OnAdFullScreenContentFailed += (AdError adError) =>
            {
                Time.timeScale = 1f;
                LoadInterstitial();
                onInterstitialClosed?.Invoke();
                onInterstitialClosed = null;
            };
        });
    }

    public void TryShowInterstitial(Action onComplete = null)
    {
        bool cooldownPassed = (Time.unscaledTime - lastInterstitialTime) >= INTERSTITIAL_COOLDOWN;

        if (interstitialAd != null && interstitialAd.CanShowAd() && cooldownPassed)
        {
            lastInterstitialTime = Time.unscaledTime;
            onInterstitialClosed = onComplete;
            interstitialAd.Show();
        }
        else
        {
            Time.timeScale = 1f;
            onComplete?.Invoke();
        }
    }
    #endregion

    #region Rewarded Ad (бонус только после user-earned-reward)
    public void LoadRewarded()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        RewardedAd.Load(REWARDED_ID, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null) return;

            rewardedAd = ad;
            rewardedAd.OnAdFullScreenContentClosed += () =>
            {
                Time.timeScale = 1f;
                LoadRewarded();
            };
            rewardedAd.OnAdFullScreenContentFailed += (AdError adError) =>
            {
                Time.timeScale = 1f;
                LoadRewarded();
            };
        });
    }

    public void ShowRewarded(Action onRewardEarned)
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                // Награда выдаётся ТОЛЬКО при полном просмотре (user-earned-reward)
                onRewardEarned?.Invoke();
            });
        }
        else
        {
            Debug.Log("Rewarded ad is not ready yet.");
        }
    }
    #endregion
}
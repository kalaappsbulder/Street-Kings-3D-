using System.Collections.Generic;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

namespace StreetKings3D
{
    /// <summary>
    /// Owns Android banner, interstitial and rewarded ad lifecycles.
    /// Test ad units are enabled by default; disable only for a reviewed production build.
    /// </summary>
    public sealed class AdMobIntegrationGate : MonoBehaviour
    {
        private const string TestBannerId = "ca-app-pub-3940256099942544/6300978111";
        private const string TestInterstitialId = "ca-app-pub-3940256099942544/1033173712";
        private const string TestRewardedId = "ca-app-pub-3940256099942544/5224354917";

        [SerializeField] private AdMobSetup setup;
        [SerializeField] private bool useGoogleTestAds = true;
        [Header("UMP testing only - disable before release")]
        [SerializeField] private bool enableUmpDebugSettings;
        [SerializeField] private bool forceEeaConsentForTesting;
        [SerializeField] private string umpTestDeviceHashedId;
        [Min(1)] [SerializeField] private int racesBetweenInterstitials = 3;
        [Min(1)] [SerializeField] private int rewardedCashAmount = 100;

        private bool initializationStarted;
        private bool consentFlowStarted;
        private int completedRacesSinceInterstitial;
        private PlayerProgress playerProgress;
        private RaceProgress raceProgress;

#if UNITY_ANDROID
        private BannerView bannerView;
        private InterstitialAd interstitialAd;
        private RewardedAd rewardedAd;
#endif

        public bool IsConfigured => setup != null && setup.HasAndroidIds;
        public bool IsSdkInitialized { get; private set; }
        public int RewardedCashAmount => Mathf.Max(1, rewardedCashAmount);
        public bool IsPrivacyOptionsRequired =>
            ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
        public bool IsRewardedAdReady
        {
            get
            {
#if UNITY_ANDROID
                return rewardedAd != null && rewardedAd.CanShowAd();
#else
                return false;
#endif
            }
        }

        private void Awake()
        {
            playerProgress = FindObjectOfType<PlayerProgress>();
            raceProgress = FindObjectOfType<RaceProgress>();
            if (raceProgress != null)
                raceProgress.RaceCompleted += HandleRaceCompleted;
        }

        private void Start()
        {
            if (!IsConfigured)
            {
                Debug.LogWarning("AdMob is not activated: assign an AdMobSetup asset with all Android IDs.", this);
                return;
            }

            if (!Application.isMobilePlatform)
            {
                Debug.Log("AdMob SDK initialization is skipped outside a mobile player.", this);
                return;
            }

#if UNITY_ANDROID
            BeginConsentFlow();
#elif UNITY_IOS
            Debug.LogWarning("iOS AdMob App ID is not configured yet; Android integration is the current target.", this);
#endif
        }

#if UNITY_ANDROID
        private void BeginConsentFlow()
        {
            if (consentFlowStarted) return;
            consentFlowStarted = true;
            ConsentRequestParameters requestParameters = new ConsentRequestParameters();
            if (enableUmpDebugSettings)
            {
                ConsentDebugSettings debugSettings = new ConsentDebugSettings();
                if (!string.IsNullOrWhiteSpace(umpTestDeviceHashedId))
                    debugSettings.TestDeviceHashedIds = new List<string> { umpTestDeviceHashedId.Trim() };
                if (forceEeaConsentForTesting)
                    debugSettings.DebugGeography = DebugGeography.EEA;
                requestParameters.ConsentDebugSettings = debugSettings;
            }
            ConsentInformation.Update(requestParameters, OnConsentInfoUpdated);
        }

        private void OnConsentInfoUpdated(FormError formError)
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (formError != null)
                {
                    Debug.LogWarning("AdMob consent information update failed: " + formError.Message, this);
                    // A previously valid consent state may still permit requests while offline.
                    if (ConsentInformation.CanRequestAds()) InitializeGoogleMobileAds();
                    return;
                }

                ConsentForm.LoadAndShowConsentFormIfRequired(OnConsentFormDismissed);
            });
        }

        private void OnConsentFormDismissed(FormError formError)
        {
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (formError != null)
                    Debug.LogWarning("AdMob consent form could not be completed: " + formError.Message, this);

                if (ConsentInformation.CanRequestAds())
                    InitializeGoogleMobileAds();
                else
                    Debug.LogWarning("AdMob requests are disabled because consent is not available.", this);
            });
        }

        public void ShowPrivacyOptions()
        {
            if (!IsPrivacyOptionsRequired) return;
            ConsentForm.ShowPrivacyOptionsForm((FormError formError) =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    if (formError != null)
                        Debug.LogWarning("AdMob privacy options form failed: " + formError.Message, this);

                    if (!ConsentInformation.CanRequestAds())
                    {
                        DestroyBanner();
                        DestroyInterstitial();
                        DestroyRewarded();
                        return;
                    }

                    if (IsSdkInitialized)
                    {
                        RequestBanner();
                        RequestInterstitial();
                        RequestRewarded();
                    }
                    else
                    {
                        InitializeGoogleMobileAds();
                    }
                });
            });
        }

        private void InitializeGoogleMobileAds()
        {
            if (initializationStarted) return;
            initializationStarted = true;

            MobileAds.Initialize((InitializationStatus status) =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    IsSdkInitialized = status != null;
                    if (!IsSdkInitialized)
                    {
                        Debug.LogError("Google Mobile Ads SDK initialization returned no status.", this);
                        return;
                    }

                    Debug.Log("Google Mobile Ads SDK initialized.", this);
                    RequestBanner();
                    RequestInterstitial();
                    RequestRewarded();
                });
            });
        }

        private string BannerUnitId => useGoogleTestAds ? TestBannerId : setup.BannerAdUnitId;
        private string InterstitialUnitId => useGoogleTestAds ? TestInterstitialId : setup.InterstitialAdUnitId;
        private string RewardedUnitId => useGoogleTestAds ? TestRewardedId : setup.RewardedAdUnitId;

        public void RequestBanner()
        {
            if (!IsSdkInitialized) return;
            DestroyBanner();
            bannerView = new BannerView(BannerUnitId, AdSize.Banner, AdPosition.Top);
            bannerView.OnBannerAdLoaded += () => Debug.Log("AdMob banner loaded.", this);
            bannerView.OnBannerAdLoadFailed += error => Debug.LogWarning("AdMob banner failed: " + error, this);
            bannerView.LoadAd(new AdRequest());
        }

        public void RequestInterstitial()
        {
            if (!IsSdkInitialized) return;
            DestroyInterstitial();
            InterstitialAd.Load(InterstitialUnitId, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    if (error != null || ad == null)
                    {
                        Debug.LogWarning("AdMob interstitial failed to load: " + error, this);
                        return;
                    }

                    interstitialAd = ad;
                    interstitialAd.OnAdFullScreenContentClosed += HandleInterstitialClosed;
                    interstitialAd.OnAdFullScreenContentFailed += HandleInterstitialFailed;
                    Debug.Log("AdMob interstitial loaded.", this);
                });
            });
        }

        public void RequestRewarded()
        {
            if (!IsSdkInitialized) return;
            DestroyRewarded();
            RewardedAd.Load(RewardedUnitId, new AdRequest(), (RewardedAd ad, LoadAdError error) =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    if (error != null || ad == null)
                    {
                        Debug.LogWarning("AdMob rewarded ad failed to load: " + error, this);
                        return;
                    }

                    rewardedAd = ad;
                    rewardedAd.OnAdFullScreenContentClosed += HandleRewardedClosed;
                    rewardedAd.OnAdFullScreenContentFailed += HandleRewardedFailed;
                    Debug.Log("AdMob rewarded ad loaded.", this);
                });
            });
        }

        public void ShowRewardedAd()
        {
            if (!IsRewardedAdReady)
            {
                Debug.LogWarning("Rewarded ad is not ready yet. Please try again later.", this);
                if (IsSdkInitialized && rewardedAd == null) RequestRewarded();
                return;
            }

            rewardedAd.Show((Reward reward) =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    if (playerProgress == null) playerProgress = FindObjectOfType<PlayerProgress>();
                    if (playerProgress != null)
                    {
                        playerProgress.GrantCash(Mathf.Max(1, rewardedCashAmount));
                        Debug.Log("Rewarded ad completed. Added $" + Mathf.Max(1, rewardedCashAmount) + " cash.", this);
                    }
                    else
                    {
                        Debug.LogError("Rewarded ad completed but PlayerProgress was not found; reward could not be saved.", this);
                    }
                });
            });
        }

        private void HandleRaceCompleted()
        {
            completedRacesSinceInterstitial++;
            int interval = Mathf.Max(1, racesBetweenInterstitials);
            if (completedRacesSinceInterstitial < interval) return;

            completedRacesSinceInterstitial = 0;
            if (interstitialAd != null && interstitialAd.CanShowAd())
            {
                interstitialAd.Show();
            }
            else
            {
                Debug.Log("Interstitial is not ready at the race break; no ad was shown.", this);
                RequestInterstitial();
            }
        }

        private void HandleInterstitialClosed()
        {
            DestroyInterstitial();
            RequestInterstitial();
        }

        private void HandleInterstitialFailed(AdError error)
        {
            Debug.LogWarning("AdMob interstitial failed to open: " + error, this);
            DestroyInterstitial();
            RequestInterstitial();
        }

        private void HandleRewardedClosed()
        {
            DestroyRewarded();
            RequestRewarded();
        }

        private void HandleRewardedFailed(AdError error)
        {
            Debug.LogWarning("AdMob rewarded ad failed to open: " + error, this);
            DestroyRewarded();
            RequestRewarded();
        }

        private void DestroyBanner()
        {
            if (bannerView == null) return;
            bannerView.Destroy();
            bannerView = null;
        }

        private void DestroyInterstitial()
        {
            if (interstitialAd == null) return;
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        private void DestroyRewarded()
        {
            if (rewardedAd == null) return;
            rewardedAd.Destroy();
            rewardedAd = null;
        }
#endif

        private void OnDestroy()
        {
            if (raceProgress != null)
                raceProgress.RaceCompleted -= HandleRaceCompleted;
#if UNITY_ANDROID
            DestroyBanner();
            DestroyInterstitial();
            DestroyRewarded();
#endif
        }
    }
}

using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;
using UnityEngine.Events;

namespace StreetKings3D
{
    /// <summary>
    /// Initializes the official Google Mobile Ads SDK after owner IDs are configured.
    /// Ad format loading/showing is implemented in the dedicated ad-placement step.
    /// </summary>
    public sealed class AdMobIntegrationGate : MonoBehaviour
    {
        [SerializeField] private AdMobSetup setup;
        [SerializeField] private UnityEvent onAdsConfigured;
        [SerializeField] private UnityEvent onAdsNotReady;
        [SerializeField] private UnityEvent onSdkInitialized;

        private bool initializationStarted;

        public bool IsConfigured => setup != null && setup.HasAndroidIds;
        public bool IsSdkInitialized { get; private set; }

        private void Start()
        {
            if (!IsConfigured)
            {
                Debug.LogWarning("AdMob is not activated: assign an AdMobSetup asset with all Android IDs.", this);
                onAdsNotReady?.Invoke();
                return;
            }

            if (!Application.isMobilePlatform)
            {
                Debug.Log("AdMob SDK initialization is skipped outside a mobile player.", this);
                return;
            }

#if UNITY_ANDROID
            InitializeGoogleMobileAds();
#elif UNITY_IOS
            Debug.LogWarning("iOS AdMob App ID is not configured yet; Android integration is the current target.", this);
#else
            Debug.Log("AdMob SDK initialization is not supported on this platform.", this);
#endif
        }

#if UNITY_ANDROID
        private void InitializeGoogleMobileAds()
        {
            if (initializationStarted) return;
            initializationStarted = true;

            MobileAds.Initialize((InitializationStatus status) =>
            {
                MobileAdsEventExecutor.ExecuteInUpdate(() =>
                {
                    IsSdkInitialized = status != null;
                    if (IsSdkInitialized)
                    {
                        Debug.Log("Google Mobile Ads SDK initialized. Ad formats are not yet enabled.", this);
                        onAdsConfigured?.Invoke();
                        onSdkInitialized?.Invoke();
                    }
                    else
                    {
                        Debug.LogError("Google Mobile Ads SDK initialization returned no status.", this);
                        onAdsNotReady?.Invoke();
                    }
                });
            });
        }
#endif

        public void RequestBanner()
        {
            if (!IsSdkInitialized)
            {
                Debug.LogWarning("Banner ad unavailable until the Google Mobile Ads SDK initializes.", this);
                return;
            }
            Debug.Log("SDK initialized. Banner placement implementation is scheduled for the ad-formats step.", this);
        }

        public void RequestInterstitial()
        {
            if (!IsSdkInitialized)
            {
                Debug.LogWarning("Interstitial ad unavailable until the Google Mobile Ads SDK initializes.", this);
                return;
            }
            Debug.Log("SDK initialized. Interstitial placement implementation is scheduled for the ad-formats step.", this);
        }

        public void RequestRewarded()
        {
            if (!IsSdkInitialized)
            {
                Debug.LogWarning("Rewarded ad unavailable until the Google Mobile Ads SDK initializes.", this);
                return;
            }
            Debug.Log("SDK initialized. Rewarded placement implementation is scheduled for the ad-formats step.", this);
        }
    }
}

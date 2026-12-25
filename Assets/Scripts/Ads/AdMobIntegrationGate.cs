using UnityEngine;
using UnityEngine.Events;

namespace StreetKings3D
{
    /// <summary>Safe AdMob integration gate; real SDK calls are enabled after SDK and owner IDs are supplied.</summary>
    public sealed class AdMobIntegrationGate : MonoBehaviour
    {
        [SerializeField] private AdMobSetup setup;
        [SerializeField] private UnityEvent onAdsConfigured;
        [SerializeField] private UnityEvent onAdsNotReady;

        public bool IsConfigured => setup != null && setup.HasAndroidIds;

        private void Start()
        {
            if (IsConfigured) onAdsConfigured?.Invoke();
            else
            {
                Debug.Log("AdMob is not activated: add the Google Mobile Ads Unity plugin and owner-provided IDs.", this);
                onAdsNotReady?.Invoke();
            }
        }

        public void RequestBanner()
        {
            if (!IsConfigured) { Debug.LogWarning("Banner ad unavailable until AdMob setup is complete.", this); return; }
            Debug.Log("AdMob IDs configured. Connect the Google Mobile Ads SDK banner adapter before release.", this);
        }

        public void RequestInterstitial()
        {
            if (!IsConfigured) { Debug.LogWarning("Interstitial ad unavailable until AdMob setup is complete.", this); return; }
            Debug.Log("AdMob IDs configured. Connect the Google Mobile Ads SDK interstitial adapter before release.", this);
        }

        public void RequestRewarded()
        {
            if (!IsConfigured) { Debug.LogWarning("Rewarded ad unavailable until AdMob setup is complete.", this); return; }
            Debug.Log("AdMob IDs configured. Connect the Google Mobile Ads SDK rewarded adapter before release.", this);
        }
    }
}

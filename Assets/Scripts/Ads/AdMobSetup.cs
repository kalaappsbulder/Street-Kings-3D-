using UnityEngine;

namespace StreetKings3D
{
    /// <summary>
    /// AdMob integration checkpoint. Contains the AdMob IDs supplied by the project owner. Install and configure the official SDK before serving ads.
    /// No Google Mobile Ads SDK is bundled yet, so this file intentionally has no SDK dependency.
    /// </summary>
    [CreateAssetMenu(fileName = "AdMobSetup", menuName = "Street Kings/AdMob Setup")]
    public sealed class AdMobSetup : ScriptableObject
    {
        [Header("Android AdMob IDs - supplied by project owner")]
        [SerializeField] private string androidAppId = "ca-app-pub-5466283505389824~4034266589";
        [SerializeField] private string bannerAdUnitId = "ca-app-pub-5466283505389824/2089107017";
        [SerializeField] private string interstitialAdUnitId = "ca-app-pub-5466283505389824/7088126135";
        [SerializeField] private string rewardedAdUnitId = "ca-app-pub-5466283505389824/9734470772";

        public string AndroidAppId => androidAppId;
        public string BannerAdUnitId => bannerAdUnitId;
        public string InterstitialAdUnitId => interstitialAdUnitId;
        public string RewardedAdUnitId => rewardedAdUnitId;

        public bool HasAndroidIds =>
            !string.IsNullOrWhiteSpace(androidAppId) &&
            !string.IsNullOrWhiteSpace(bannerAdUnitId) &&
            !string.IsNullOrWhiteSpace(interstitialAdUnitId) &&
            !string.IsNullOrWhiteSpace(rewardedAdUnitId);
    }
}

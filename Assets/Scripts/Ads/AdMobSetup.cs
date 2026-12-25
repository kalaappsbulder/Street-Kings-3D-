using UnityEngine;

namespace StreetKings3D
{
    /// <summary>
    /// AdMob integration checkpoint. Keep IDs empty until the owner supplies real AdMob IDs.
    /// No Google Mobile Ads SDK is bundled yet, so this file intentionally has no SDK dependency.
    /// </summary>
    [CreateAssetMenu(fileName = "AdMobSetup", menuName = "Street Kings/AdMob Setup")]
    public sealed class AdMobSetup : ScriptableObject
    {
        [Header("Android AdMob IDs - supplied by project owner")]
        [SerializeField] private string androidAppId = "";
        [SerializeField] private string bannerAdUnitId = "";
        [SerializeField] private string interstitialAdUnitId = "";
        [SerializeField] private string rewardedAdUnitId = "";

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

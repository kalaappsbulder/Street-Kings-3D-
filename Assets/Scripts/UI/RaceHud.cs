using UnityEngine;

namespace StreetKings3D
{
    /// <summary>Lightweight runtime race HUD for the greybox demo.</summary>
    public sealed class RaceHud : MonoBehaviour
    {
        [SerializeField] private Rigidbody playerBody;
        [SerializeField] private RaceProgress raceProgress;
        [SerializeField] private PlayerProgress playerProgress;
        [SerializeField] private MissionProgressTracker missionTracker;
        [SerializeField] private AdMobIntegrationGate adMobGate;

        private GUIStyle panelStyle;
        private GUIStyle labelStyle;
        private GUIStyle rewardButtonStyle;

        private void Awake()
        {
            if (playerBody == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) playerBody = player.GetComponent<Rigidbody>();
            }
            if (raceProgress == null) raceProgress = FindObjectOfType<RaceProgress>();
            if (playerProgress == null) playerProgress = FindObjectOfType<PlayerProgress>();
            if (missionTracker == null) missionTracker = FindObjectOfType<MissionProgressTracker>();
            if (adMobGate == null) adMobGate = FindObjectOfType<AdMobIntegrationGate>();
        }

        private void Update()
        {
            if (playerBody == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) playerBody = player.GetComponent<Rigidbody>();
            }
            if (adMobGate == null) adMobGate = FindObjectOfType<AdMobIntegrationGate>();
        }

        private void OnGUI()
        {
            EnsureStyles();
            float scale = Mathf.Clamp(Screen.width / 900f, 0.75f, 1.4f);
            float width = 270f * scale;
            float height = 250f * scale;
            Color previousGuiColor = GUI.color;
            GUI.color = new Color(0.035f, 0.055f, 0.085f, 0.82f);
            // Keep the HUD below the top-anchored AdMob banner on phones.
            float densityScale = Screen.dpi > 0f ? Screen.dpi / 160f : 1f;
            float topInset = Application.isMobilePlatform ? 64f * densityScale : 14f * scale;
            GUI.Box(new Rect(14f * scale, topInset, width, height), GUIContent.none, panelStyle);
            GUI.color = previousGuiColor;

            float speed = playerBody != null ? playerBody.velocity.magnitude * 3.6f : 0f;
            int cash = playerProgress != null && playerProgress.Data != null
                ? playerProgress.Data.cash : 0;
            string raceText = raceProgress == null ? "Race: ready" :
                raceProgress.IsCompleted ? "RACE COMPLETE" :
                "Checkpoint " + Mathf.Min(raceProgress.NextCheckpoint + 1, raceProgress.TotalCheckpoints) +
                "/" + raceProgress.TotalCheckpoints;
            string missionText = "MISSIONS  NONE";
            bool foundMission = false;
            if (missionTracker != null)
            {
                for (int i = 0; i < missionTracker.MissionCount; i++)
                {
                    int target = missionTracker.GetTarget(i);
                    if (target <= 0 || string.IsNullOrEmpty(missionTracker.GetTitle(i))) continue;
                    foundMission = true;
                    if (missionTracker.IsComplete(i)) continue;
                    missionText = "MISSION  " + missionTracker.GetProgress(i) + "/" + target;
                    break;
                }
                if (foundMission && missionText == "MISSIONS  NONE")
                    missionText = "MISSIONS  DONE";
            }

            int elapsed = raceProgress != null ? raceProgress.ElapsedMilliseconds : 0;
            string timeText = string.Format("{0:00}:{1:00}.{2:00}",
                elapsed / 60000, (elapsed / 1000) % 60, (elapsed / 10) % 100);

            GUI.Label(new Rect(28f * scale, topInset + 8f * scale, width - 24f * scale, 25f * scale),
                "SPEED  " + Mathf.RoundToInt(speed) + " km/h", labelStyle);
            GUI.Label(new Rect(28f * scale, topInset + 36f * scale, width - 24f * scale, 25f * scale),
                "CASH  $" + cash, labelStyle);
            GUI.Label(new Rect(28f * scale, topInset + 64f * scale, width - 24f * scale, 25f * scale),
                raceText, labelStyle);
            GUI.Label(new Rect(28f * scale, topInset + 92f * scale, width - 24f * scale, 25f * scale),
                "TIME  " + timeText, labelStyle);
            GUI.Label(new Rect(28f * scale, topInset + 120f * scale, width - 24f * scale, 25f * scale),
                missionText, labelStyle);

            if (Application.isMobilePlatform && adMobGate != null)
            {
                string rewardLabel = adMobGate.IsRewardedAdReady ? "WATCH AD  +$" + adMobGate.RewardedCashAmount : "REWARDED AD LOADING...";
                if (GUI.Button(new Rect(24f * scale, topInset + 152f * scale, width - 48f * scale, 34f * scale),
                    rewardLabel, rewardButtonStyle))
                    adMobGate.ShowRewardedAd();

                if (adMobGate.IsPrivacyOptionsRequired && GUI.Button(
                    new Rect(24f * scale, topInset + 190f * scale, width - 48f * scale, 34f * scale),
                    "AD PRIVACY OPTIONS", rewardButtonStyle))
                    adMobGate.ShowPrivacyOptions();
            }
        }

        private void EnsureStyles()
        {
            if (panelStyle != null) return;
            panelStyle = new GUIStyle(GUI.skin.box);
            panelStyle.normal.background = Texture2D.whiteTexture;
            panelStyle.normal.textColor = Color.white;
            panelStyle.padding = new RectOffset(8, 8, 8, 8);
            labelStyle = new GUIStyle(GUI.skin.label);
            labelStyle.fontSize = Mathf.RoundToInt(18f * Mathf.Clamp(Screen.width / 900f, 0.75f, 1.4f));
            labelStyle.fontStyle = FontStyle.Bold;
            labelStyle.normal.textColor = Color.white;
            rewardButtonStyle = new GUIStyle(GUI.skin.button);
            rewardButtonStyle.fontSize = Mathf.RoundToInt(14f * Mathf.Clamp(Screen.width / 900f, 0.75f, 1.4f));
            rewardButtonStyle.fontStyle = FontStyle.Bold;
        }
    }
}

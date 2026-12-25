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

        private GUIStyle panelStyle;
        private GUIStyle labelStyle;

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
        }

        private void Update()
        {
            if (playerBody == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) playerBody = player.GetComponent<Rigidbody>();
            }
        }

        private void OnGUI()
        {
            EnsureStyles();
            float scale = Mathf.Clamp(Screen.width / 900f, 0.75f, 1.4f);
            float width = 270f * scale;
            float height = 170f * scale;
            Color previousGuiColor = GUI.color;
            GUI.color = new Color(0.035f, 0.055f, 0.085f, 0.82f);
            GUI.Box(new Rect(14f * scale, 14f * scale, width, height), GUIContent.none, panelStyle);
            GUI.color = previousGuiColor;

            float speed = playerBody != null ? playerBody.velocity.magnitude * 3.6f : 0f;
            int cash = playerProgress != null && playerProgress.Data != null
                ? playerProgress.Data.cash : 0;
            string raceText = raceProgress == null ? "Race: ready" :
                raceProgress.IsCompleted ? "RACE COMPLETE" :
                "Checkpoint " + Mathf.Min(raceProgress.NextCheckpoint + 1, raceProgress.TotalCheckpoints) +
                "/" + raceProgress.TotalCheckpoints;
            string missionText = "MISSION  NONE";
            if (missionTracker != null)
            {
                bool foundMission = false;
                for (int i = 0; i < missionTracker.MissionCount; i++)
                {
                    string title = missionTracker.GetTitle(i);
                    int target = missionTracker.GetTarget(i);
                    if (string.IsNullOrEmpty(title) || target <= 0) continue;
                    foundMission = true;
                    missionText = missionTracker.IsComplete(i)
                        ? "MISSION COMPLETE"
                        : "MISSION  " + title + " (" + missionTracker.GetProgress(i) + "/" + target + ")";
                    if (!missionTracker.IsComplete(i)) break;
                }
                if (foundMission && missionText == "MISSION  NONE")
                    missionText = "ALL MISSIONS COMPLETE";
            }

            int elapsed = raceProgress != null ? raceProgress.ElapsedMilliseconds : 0;
            string timeText = string.Format("{0:00}:{1:00}.{2:00}",
                elapsed / 60000, (elapsed / 1000) % 60, (elapsed / 10) % 100);

            GUI.Label(new Rect(28f * scale, 22f * scale, width - 24f * scale, 25f * scale),
                "SPEED  " + Mathf.RoundToInt(speed) + " km/h", labelStyle);
            GUI.Label(new Rect(28f * scale, 50f * scale, width - 24f * scale, 25f * scale),
                "CASH  $" + cash, labelStyle);
            GUI.Label(new Rect(28f * scale, 78f * scale, width - 24f * scale, 25f * scale),
                raceText, labelStyle);
            GUI.Label(new Rect(28f * scale, 106f * scale, width - 24f * scale, 25f * scale),
                "TIME  " + timeText, labelStyle);
            GUI.Label(new Rect(28f * scale, 134f * scale, width - 24f * scale, 25f * scale),
                missionText, labelStyle);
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
        }
    }
}
using UnityEngine;

namespace StreetKings3D
{
    /// <summary>Simple pause/restart overlay for the playable prototype.</summary>
    public sealed class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private Rigidbody playerBody;
        [SerializeField] private RaceProgress raceProgress;

        private Vector3 startPosition;
        private Quaternion startRotation;
        private float previousTimeScale = 1f;
        private bool paused;
        private GUIStyle titleStyle;
        private GUIStyle buttonStyle;

        private void Awake()
        {
            if (raceProgress == null) raceProgress = FindObjectOfType<RaceProgress>();
            FindPlayerBody();
            CaptureRestartPoint();
        }

        private void Update()
        {
            if (playerBody == null)
            {
                FindPlayerBody();
                CaptureRestartPoint();
            }
#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetKeyDown(KeyCode.Escape)) TogglePause();
#endif
        }

        /// <summary>Updates the restart target after the garage replaces the active player car.</summary>
        public void SetPlayerBody(Rigidbody newBody, bool resetRace = true)
        {
            if (newBody == null) return;
            playerBody = newBody;
            CaptureRestartPoint();
            if (resetRace)
            {
                if (raceProgress == null) raceProgress = FindObjectOfType<RaceProgress>();
                if (raceProgress != null) raceProgress.ResetRace();
            }
        }

        private void FindPlayerBody()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerBody = player.GetComponent<Rigidbody>();
        }

        private void CaptureRestartPoint()
        {
            if (playerBody == null) return;
            startPosition = playerBody.position;
            startRotation = playerBody.rotation;
        }

        public void TogglePause()
        {
            if (paused) Resume();
            else Pause();
        }

        public void Pause()
        {
            if (paused) return;
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            paused = true;
        }

        public void Resume()
        {
            if (!paused) return;
            Time.timeScale = previousTimeScale > 0f ? previousTimeScale : 1f;
            paused = false;
        }

        public void RestartRace()
        {
            if (playerBody != null)
            {
                playerBody.velocity = Vector3.zero;
                playerBody.angularVelocity = Vector3.zero;
                playerBody.position = startPosition;
                playerBody.rotation = startRotation;
                playerBody.Sleep();
            }
            if (raceProgress != null) raceProgress.ResetRace();
            Resume();
        }

        private void OnGUI()
        {
            EnsureStyles();
            float scale = Mathf.Clamp(Screen.width / 900f, 0.75f, 1.4f);
            if (!paused)
            {
                if (GUI.Button(new Rect(Screen.width - 92f * scale, 18f * scale,
                    74f * scale, 54f * scale), "PAUSE", buttonStyle))
                    Pause();
                return;
            }

            float width = 300f * scale;
            float height = 230f * scale;
            Rect panel = new Rect((Screen.width - width) * 0.5f,
                (Screen.height - height) * 0.5f, width, height);
            GUI.Box(panel, GUIContent.none);
            GUI.Label(new Rect(panel.x + 20f * scale, panel.y + 18f * scale,
                width - 40f * scale, 42f * scale), "PAUSED", titleStyle);

            if (GUI.Button(new Rect(panel.x + 30f * scale, panel.y + 78f * scale,
                width - 60f * scale, 48f * scale), "RESUME", buttonStyle))
                Resume();

            if (GUI.Button(new Rect(panel.x + 30f * scale, panel.y + 140f * scale,
                width - 60f * scale, 48f * scale), "RESTART RACE", buttonStyle))
                RestartRace();
        }

        private void EnsureStyles()
        {
            if (titleStyle != null) return;
            titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(28f * Mathf.Clamp(Screen.width / 900f, 0.75f, 1.4f)),
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = Mathf.RoundToInt(18f * Mathf.Clamp(Screen.width / 900f, 0.75f, 1.4f)),
                fontStyle = FontStyle.Bold
            };
        }

        private void OnDestroy()
        {
            if (paused) Resume();
        }
    }
}
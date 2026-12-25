using UnityEngine;

namespace StreetKings3D
{
    /// <summary>Simple title overlay and audio level setting for the greybox prototype.</summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        private const string VolumeKey = "street_kings_3d_master_volume";
        [SerializeField] private PauseMenuController pauseMenu;
        private bool started;
        private float volume = 1f;
        private GUIStyle titleStyle;
        private GUIStyle buttonStyle;

        private void Awake()
        {
            if (pauseMenu == null) pauseMenu = FindObjectOfType<PauseMenuController>();
            volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
            AudioListener.volume = volume;
            Time.timeScale = 0f;
            if (pauseMenu != null) pauseMenu.enabled = false;
        }

        public void StartGame()
        {
            if (started) return;
            started = true;
            Time.timeScale = 1f;
            if (pauseMenu != null) pauseMenu.enabled = true;
        }

        private void OnGUI()
        {
            if (started) return;
            EnsureStyles();

            Color oldColor = GUI.color;
            GUI.color = new Color(0.015f, 0.025f, 0.045f, 0.94f);
            GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), GUIContent.none);
            GUI.color = oldColor;

            float scale = Mathf.Clamp(Screen.width / 900f, 0.75f, 1.4f);
            float width = 340f * scale;
            float left = (Screen.width - width) * 0.5f;
            float top = Screen.height * 0.27f;

            GUI.Label(new Rect(left, top, width, 70f * scale), "STREET KINGS 3D", titleStyle);
            if (GUI.Button(new Rect(left + 30f * scale, top + 95f * scale,
                width - 60f * scale, 58f * scale), "START RACE", buttonStyle))
                StartGame();

            GUI.Label(new Rect(left + 30f * scale, top + 175f * scale,
                width - 60f * scale, 28f * scale), "MASTER VOLUME", GUI.skin.label);
            float nextVolume = GUI.HorizontalSlider(new Rect(left + 30f * scale,
                top + 210f * scale, width - 60f * scale, 28f * scale), volume, 0f, 1f);
            if (!Mathf.Approximately(nextVolume, volume))
            {
                volume = nextVolume;
                AudioListener.volume = volume;
                PlayerPrefs.SetFloat(VolumeKey, volume);
                PlayerPrefs.Save();
            }

            if (GUI.Button(new Rect(left + 30f * scale, top + 255f * scale,
                width - 60f * scale, 48f * scale), "QUIT", buttonStyle))
                Application.Quit();
        }

        private void EnsureStyles()
        {
            if (titleStyle != null) return;
            titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.RoundToInt(34f * Mathf.Clamp(Screen.width / 900f, 0.75f, 1.4f)),
                fontStyle = FontStyle.Bold
            };
            titleStyle.normal.textColor = Color.white;
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = Mathf.RoundToInt(19f * Mathf.Clamp(Screen.width / 900f, 0.75f, 1.4f)),
                fontStyle = FontStyle.Bold
            };
        }

        private void OnDestroy()
        {
            if (!started) Time.timeScale = 1f;
        }
    }
}
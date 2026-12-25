using UnityEngine;

namespace StreetKings3D
{
    /// <summary>Simple in-game garage overlay for buying and selecting configured car prefabs.</summary>
    public sealed class GarageMenuController : MonoBehaviour
    {
        [SerializeField] private CarGarageManager garage;
        private PlayerProgress playerProgress;
        private bool open;
        private GUIStyle titleStyle;
        private GUIStyle rowStyle;
        private GUIStyle buttonStyle;
        private string status = "Choose a car. Earn cash by completing races.";

        private void Awake()
        {
            if (garage == null) garage = FindObjectOfType<CarGarageManager>();
            playerProgress = FindObjectOfType<PlayerProgress>();
        }

        private void Update()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetKeyDown(KeyCode.G)) open = !open;
#endif
        }

        private void OnGUI()
        {
            EnsureStyles();
            float scale = Mathf.Clamp(Screen.width / 900f, 0.75f, 1.35f);
            if (!open)
            {
                if (Time.timeScale <= 0f) return;
                if (GUI.Button(new Rect(Screen.width - 190f * scale, 82f * scale,
                    170f * scale, 48f * scale), "GARAGE  [G]", buttonStyle))
                    open = true;
                return;
            }

            float width = Mathf.Min(520f * scale, Screen.width - 24f);
            float height = Mathf.Min(430f * scale, Screen.height - 24f);
            Rect panel = new Rect((Screen.width - width) * 0.5f,
                (Screen.height - height) * 0.5f, width, height);
            GUI.Box(panel, GUIContent.none);
            GUI.Label(new Rect(panel.x + 18f, panel.y + 12f, width - 100f, 42f),
                "STREET GARAGE", titleStyle);
            if (GUI.Button(new Rect(panel.xMax - 58f, panel.y + 12f, 42f, 34f), "X", buttonStyle))
                open = false;

            int cash = 0;
            if (playerProgress != null && playerProgress.Data != null) cash = playerProgress.Data.cash;
            GUI.Label(new Rect(panel.x + 20f, panel.y + 55f, width - 40f, 28f),
                "AVAILABLE CASH: $" + cash, rowStyle);

            if (garage == null)
            {
                GUI.Label(new Rect(panel.x + 20f, panel.y + 95f, width - 40f, 60f),
                    "Garage is not configured. Add car prefabs in the Inspector.", rowStyle);
                return;
            }

            float y = panel.y + 92f;
            for (int i = 0; i < garage.CarCount; i++)
            {
                float rowHeight = 66f * scale;
                string id = garage.GetCarId(i);
                bool owned = garage.IsOwned(i);
                bool selected = i == garage.SelectedCarIndex;
                int price = garage.GetCarPrice(i);
                GUI.Label(new Rect(panel.x + 20f, y, width * 0.48f, 30f),
                    id.ToUpperInvariant() + (selected ? "  (SELECTED)" : ""), rowStyle);
                GUI.Label(new Rect(panel.x + 20f, y + 27f, width * 0.48f, 25f),
                    owned ? "OWNED" : "PRICE  $" + price, rowStyle);

                string action = selected ? "SELECTED" : owned ? "SELECT" : "BUY";
                GUI.enabled = !selected && (owned || cash >= price);
                if (GUI.Button(new Rect(panel.xMax - 130f, y + 6f, 108f, 42f), action, buttonStyle))
                {
                    if (owned)
                    {
                        if (garage.SelectCar(i)) status = "Selected " + id + ".";
                        else status = "Car selection failed. Check its prefab setup.";
                    }
                    else if (garage.TryBuy(i))
                        status = "Purchased " + id + ". Select it to drive.";
                    else
                        status = "Not enough cash to buy " + id + ".";
                }
                GUI.enabled = true;
                y += rowHeight;
            }

            GUI.Label(new Rect(panel.x + 20f, panel.yMax - 38f, width - 40f, 28f), status, rowStyle);
        }

        private void EnsureStyles()
        {
            if (titleStyle != null) return;
            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 25,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            rowStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                normal = { textColor = Color.white }
            };
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold
            };
        }
    }
}

using UnityEngine;

namespace StreetKings3D
{
    /// <summary>Applies and persists a selected paint color on assigned car body renderers.</summary>
    public sealed class CarPaintCustomization : MonoBehaviour
    {
        private const string PaintKey = "street_kings_3d_paint";
        [SerializeField] private Renderer[] bodyRenderers;
        [SerializeField] private Color[] availablePaints =
        {
            Color.red, Color.blue, Color.black, Color.white, Color.yellow
        };

        public int PaintCount => availablePaints == null ? 0 : availablePaints.Length;
        public int SelectedPaintIndex => PlayerPrefs.GetInt(PaintKey, 0);

        public bool ApplyPaint(int index)
        {
            if (availablePaints == null || index < 0 || index >= availablePaints.Length ||
                bodyRenderers == null) return false;

            Color paint = availablePaints[index];
            bool applied = false;
            foreach (Renderer body in bodyRenderers)
            {
                if (body == null) continue;
                body.material.color = paint;
                applied = true;
            }

            if (!applied) return false;
            PlayerPrefs.SetInt(PaintKey, index);
            PlayerPrefs.Save();
            return true;
        }

        private void Start()
        {
            int savedIndex = Mathf.Clamp(SelectedPaintIndex, 0, Mathf.Max(0, PaintCount - 1));
            if (PaintCount > 0) ApplyPaint(savedIndex);
        }
    }
}
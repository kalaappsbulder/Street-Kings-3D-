using UnityEngine;

namespace StreetKings3D
{
    /// <summary>Applies a selected paint color to assigned car body renderers.</summary>
    public sealed class CarPaintCustomization : MonoBehaviour
    {
        [SerializeField] private Renderer[] bodyRenderers;
        [SerializeField] private Color[] availablePaints =
        {
            Color.red, Color.blue, Color.black, Color.white, Color.yellow
        };

        public int PaintCount => availablePaints == null ? 0 : availablePaints.Length;

        public bool ApplyPaint(int index)
        {
            if (availablePaints == null || index < 0 || index >= availablePaints.Length ||
                bodyRenderers == null) return false;

            Color paint = availablePaints[index];
            foreach (Renderer body in bodyRenderers)
            {
                if (body == null) continue;
                // material creates an instance, so shared project materials are not modified.
                body.material.color = paint;
            }
            PlayerPrefs.SetInt("street_kings_3d_paint", index);
            return true;
        }

        private void Start()
        {
            int savedIndex = PlayerPrefs.GetInt("street_kings_3d_paint", 0);
            ApplyPaint(savedIndex);
        }
    }
}

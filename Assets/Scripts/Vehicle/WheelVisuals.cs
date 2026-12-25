using UnityEngine;

namespace StreetKings3D
{
    /// <summary>Copies WheelCollider pose to the visible wheel meshes.</summary>
    [DisallowMultipleComponent]
    public sealed class WheelVisuals : MonoBehaviour
    {
        [System.Serializable]
        private struct Wheel
        {
            public WheelCollider collider;
            public Transform mesh;
        }

        [SerializeField] private Wheel[] wheels;

        private void LateUpdate()
        {
            if (wheels == null) return;
            foreach (Wheel wheel in wheels)
            {
                if (wheel.collider == null || wheel.mesh == null) continue;
                wheel.collider.GetWorldPose(out Vector3 position, out Quaternion rotation);
                wheel.mesh.SetPositionAndRotation(position, rotation);
            }
        }
    }
}

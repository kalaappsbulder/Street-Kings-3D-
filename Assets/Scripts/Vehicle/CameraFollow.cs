using UnityEngine;

namespace StreetKings3D
{
    /// <summary>Third-person follow camera. Assign the car transform as target.</summary>
    [DisallowMultipleComponent]
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -9f);
        [SerializeField, Min(0.01f)] private float positionSharpness = 5f;
        [SerializeField, Min(0.01f)] private float rotationSharpness = 7f;
        [SerializeField] private float lookHeight = 1.2f;

        public void SetTarget(Transform newTarget) { target = newTarget; }

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desiredPosition = target.TransformPoint(offset);
            float positionT = 1f - Mathf.Exp(-positionSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, positionT);
            Vector3 lookPoint = target.position + Vector3.up * lookHeight;
            Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
            float rotationT = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationT);
        }
    }
}

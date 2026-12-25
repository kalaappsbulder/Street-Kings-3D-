using UnityEngine;

namespace StreetKings3D
{
    /// <summary>Lightweight waypoint traffic driver. Add a Rigidbody and configure waypoints.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class TrafficWaypointAI : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField, Min(1f)] private float cruiseSpeed = 8f;
        [SerializeField, Min(0.1f)] private float turnSpeed = 3f;
        [SerializeField, Min(0.5f)] private float reachDistance = 3f;
        [SerializeField] private bool loop = true;

        private Rigidbody body;
        private int targetIndex;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void FixedUpdate()
        {
            if (waypoints == null || waypoints.Length == 0 || waypoints[targetIndex] == null) return;

            Vector3 toTarget = waypoints[targetIndex].position - transform.position;
            toTarget.y = 0f;
            if (toTarget.magnitude <= reachDistance)
            {
                targetIndex++;
                if (targetIndex >= waypoints.Length)
                {
                    if (!loop) { enabled = false; body.velocity = Vector3.zero; return; }
                    targetIndex = 0;
                }
                if (waypoints[targetIndex] == null) return;
                toTarget = waypoints[targetIndex].position - transform.position;
                toTarget.y = 0f;
            }

            if (toTarget.sqrMagnitude < 0.01f) return;
            Quaternion desired = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
            body.MoveRotation(Quaternion.Slerp(body.rotation, desired, turnSpeed * Time.fixedDeltaTime));
            Vector3 forwardVelocity = transform.forward * cruiseSpeed;
            body.velocity = new Vector3(forwardVelocity.x, body.velocity.y, forwardVelocity.z);
        }
    }
}

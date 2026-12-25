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
        private bool routeFinished;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void FixedUpdate()
        {
            if (routeFinished || !TryFindWaypoint(0)) return;

            Vector3 toTarget = waypoints[targetIndex].position - transform.position;
            toTarget.y = 0f;
            if (toTarget.magnitude <= Mathf.Max(0.5f, reachDistance))
            {
                if (!TryFindWaypoint(targetIndex + 1))
                {
                    routeFinished = true;
                    body.velocity = Vector3.zero;
                    enabled = false;
                    return;
                }
                toTarget = waypoints[targetIndex].position - transform.position;
                toTarget.y = 0f;
            }

            if (toTarget.sqrMagnitude < 0.01f) return;
            Quaternion desired = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
            body.MoveRotation(Quaternion.Slerp(body.rotation, desired, Mathf.Max(0.01f, turnSpeed) * Time.fixedDeltaTime));
            Vector3 forwardVelocity = transform.forward * Mathf.Max(0f, cruiseSpeed);
            body.velocity = new Vector3(forwardVelocity.x, body.velocity.y, forwardVelocity.z);
        }

        // Skips missing waypoint references safely and never loops indefinitely.
        private bool TryFindWaypoint(int startIndex)
        {
            if (waypoints == null || waypoints.Length == 0) return false;
            int count = waypoints.Length;
            int first = Mathf.Clamp(startIndex, 0, count);
            for (int offset = 0; offset < count; offset++)
            {
                int candidate = first + offset;
                if (candidate >= count)
                {
                    if (!loop) return false;
                    candidate %= count;
                }
                if (waypoints[candidate] == null) continue;
                if (!loop && candidate < startIndex) return false;
                targetIndex = candidate;
                return true;
            }
            return false;
        }
    }
}

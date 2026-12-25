using UnityEngine;

namespace StreetKings3D
{
    /// <summary>Place trigger checkpoints in order and set their zero-based index.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class RaceCheckpoint : MonoBehaviour
    {
        [Min(0)] [SerializeField] private int checkpointIndex;
        [SerializeField] private RaceProgress raceProgress;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (raceProgress == null || other == null) return;

            // Vehicle colliders are often children; accept a Player tag on either
            // the collider itself or the Rigidbody root.
            Transform vehicleRoot = other.attachedRigidbody != null
                ? other.attachedRigidbody.transform
                : other.transform.root;

            if (!other.CompareTag("Player") && !vehicleRoot.CompareTag("Player")) return;
            raceProgress.RegisterCheckpoint(checkpointIndex);
        }
    }
}

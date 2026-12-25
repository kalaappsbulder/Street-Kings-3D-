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
            if (raceProgress == null || !other.CompareTag("Player")) return;
            raceProgress.RegisterCheckpoint(checkpointIndex);
        }
    }

}

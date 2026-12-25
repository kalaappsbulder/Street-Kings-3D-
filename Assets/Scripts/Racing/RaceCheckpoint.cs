using UnityEngine;
using UnityEngine.Events;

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

    public sealed class RaceProgress : MonoBehaviour
    {
        [Min(1)] [SerializeField] private int totalCheckpoints = 5;
        [SerializeField] private UnityEvent onRaceCompleted;
        private int nextCheckpoint;
        private bool completed;

        public int NextCheckpoint => nextCheckpoint;
        public bool IsCompleted => completed;

        public void RegisterCheckpoint(int index)
        {
            if (completed || index != nextCheckpoint) return;
            nextCheckpoint++;
            if (nextCheckpoint >= totalCheckpoints)
            {
                completed = true;
                onRaceCompleted?.Invoke();
            }
        }

        public void ResetRace()
        {
            nextCheckpoint = 0;
            completed = false;
        }
    }
}

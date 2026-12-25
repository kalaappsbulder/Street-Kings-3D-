using UnityEngine;
using UnityEngine.Events;

namespace StreetKings3D
{
    /// <summary>Tracks ordered checkpoints and fires once when the route is complete.</summary>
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
            if (nextCheckpoint >= Mathf.Max(1, totalCheckpoints))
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

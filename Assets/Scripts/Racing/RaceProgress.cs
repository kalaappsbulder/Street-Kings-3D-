using System;
using UnityEngine;
using UnityEngine.Events;

namespace StreetKings3D
{
    /// <summary>Tracks ordered checkpoints, race time, rewards and the first-race mission.</summary>
    public sealed class RaceProgress : MonoBehaviour
    {
        [Min(1)] [SerializeField] private int totalCheckpoints = 5;
        [Min(0)] [SerializeField] private int completionReward = 250;
        [SerializeField] private PlayerProgress playerProgress;
        [SerializeField] private MissionProgressTracker missionTracker;
        [SerializeField] private int firstRaceMissionIndex;
        [SerializeField] private UnityEvent onRaceCompleted;

        private int nextCheckpoint;
        private bool completed;
        private float raceStartedAt;
        private int finalElapsedMilliseconds;

        public event Action RaceCompleted;

        public int NextCheckpoint => nextCheckpoint;
        public int TotalCheckpoints => Mathf.Max(1, totalCheckpoints);
        public bool IsCompleted => completed;
        public int ElapsedMilliseconds => completed
            ? finalElapsedMilliseconds
            : raceStartedAt <= 0f ? 0 : Mathf.Max(0, Mathf.RoundToInt((Time.time - raceStartedAt) * 1000f));

        private void Awake()
        {
            if (playerProgress == null)
                playerProgress = FindObjectOfType<PlayerProgress>();
            if (missionTracker == null)
                missionTracker = FindObjectOfType<MissionProgressTracker>();
        }

        public void RegisterCheckpoint(int index)
        {
            if (completed || index != nextCheckpoint) return;

            if (nextCheckpoint == 0)
                raceStartedAt = Time.time > 0f ? Time.time : 0.0001f;

            nextCheckpoint++;
            if (nextCheckpoint >= Mathf.Max(1, totalCheckpoints))
            {
                finalElapsedMilliseconds = raceStartedAt <= 0f
                    ? 0 : Mathf.Max(0, Mathf.RoundToInt((Time.time - raceStartedAt) * 1000f));
                completed = true;
                if (playerProgress != null)
                    playerProgress.CompleteRace(completionReward, ElapsedMilliseconds);
                if (missionTracker != null)
                    missionTracker.AddProgress(firstRaceMissionIndex);
                onRaceCompleted?.Invoke();
                RaceCompleted?.Invoke();
                Debug.Log("Race complete! Reward: " + completionReward +
                          " | Time: " + (ElapsedMilliseconds / 1000f).ToString("F2") + "s", this);
            }
        }

        public void ResetRace()
        {
            nextCheckpoint = 0;
            completed = false;
            raceStartedAt = 0f;
            finalElapsedMilliseconds = 0;
        }
    }
}

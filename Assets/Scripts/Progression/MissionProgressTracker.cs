using System;
using UnityEngine;
using UnityEngine.Events;

namespace StreetKings3D
{
    [Serializable]
    public sealed class StreetMission
    {
        public string missionId = "first-race";
        public string title = "Complete your first race";
        [Min(1)] public int target = 1;
        [Min(0)] public int cashReward = 100;
    }

    /// <summary>Simple offline mission objectives, progress and one-time cash rewards.</summary>
    public sealed class MissionProgressTracker : MonoBehaviour
    {
        [SerializeField] private PlayerProgress playerProgress;
        [SerializeField] private StreetMission[] missions;
        [SerializeField] private UnityEvent onMissionCompleted;

        private const string Prefix = "street_kings_3d_mission_";

        private void Awake()
        {
            if (playerProgress == null) playerProgress = FindObjectOfType<PlayerProgress>();
        }

        public int GetProgress(int index)
        {
            if (!Valid(index)) return 0;
            return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + missions[index].missionId.Trim(), 0), 0,
                Mathf.Max(1, missions[index].target));
        }

        public bool IsComplete(int index)
        {
            return Valid(index) && GetProgress(index) >= Mathf.Max(1, missions[index].target);
        }

        public bool AddProgress(int index, int amount = 1)
        {
            if (!Valid(index) || IsComplete(index) || amount <= 0) return false;

            StreetMission mission = missions[index];
            int target = Mathf.Max(1, mission.target);
            int next = (int)Math.Min((long)target, (long)GetProgress(index) + amount);
            PlayerPrefs.SetInt(Prefix + mission.missionId.Trim(), next);

            if (next >= target)
            {
                if (playerProgress != null)
                    playerProgress.GrantCash(Mathf.Max(0, mission.cashReward));
                onMissionCompleted?.Invoke();
            }

            PlayerPrefs.Save();
            return true;
        }

        public int MissionCount => missions == null ? 0 : missions.Length;

        public int GetTarget(int index) => Valid(index) ? Mathf.Max(1, missions[index].target) : 0;

        public int GetReward(int index) => Valid(index) ? Mathf.Max(0, missions[index].cashReward) : 0;

        public string GetTitle(int index) => Valid(index) ? missions[index].title : string.Empty;

        private bool Valid(int index)
        {
            if (missions == null || index < 0 || index >= missions.Length ||
                missions[index] == null || string.IsNullOrWhiteSpace(missions[index].missionId))
                return false;

            // IDs are normalized and compared case-insensitively because they identify shared save keys.
            string id = missions[index].missionId.Trim();
            for (int i = 0; i < missions.Length; i++)
            {
                if (i == index || missions[i] == null || string.IsNullOrWhiteSpace(missions[i].missionId))
                    continue;
                if (string.Equals(id, missions[i].missionId.Trim(), StringComparison.OrdinalIgnoreCase))
                    return false;
            }
            return true;
        }
    }
}

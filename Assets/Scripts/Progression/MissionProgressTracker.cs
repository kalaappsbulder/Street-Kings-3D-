using System;
using System;\nusing UnityEngine;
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

    /// <summary>Simple offline mission objectives, progress and one-time rewards.</summary>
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
            return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + missions[index].missionId, 0), 0,
                Mathf.Max(1, missions[index].target));
        }

        public bool IsComplete(int index) => Valid(index) && GetProgress(index) >= Mathf.Max(1, missions[index].target);

        public bool AddProgress(int index, int amount = 1)
        {
            if (!Valid(index) || IsComplete(index) || amount <= 0) return false;
            int next = (int)Math.Min(Mathf.Max(1L, missions[index].target), (long)GetProgress(index) + amount);
            PlayerPrefs.SetInt(Prefix + missions[index].missionId, next);
            if (next >= Mathf.Max(1, missions[index].target))
            {
                if (playerProgress != null) playerProgress.GrantCash(missions[index].cashReward);
                onMissionCompleted?.Invoke();
            }
            PlayerPrefs.Save();
            return true;
        }

        public string GetTitle(int index) => Valid(index) ? missions[index].title : string.Empty;
        private bool Valid(int index) => missions != null && index >= 0 && index < missions.Length;
    }
}

using System;
using UnityEngine;

namespace StreetKings3D
{
    [Serializable]
    public sealed class PlayerProgressData
    {
        public int cash = 0;
        public int racesCompleted = 0;
        public int bestRaceTimeMilliseconds = 0;
    }

    /// <summary>Small offline save using PlayerPrefs. Not suitable for secure online currency.</summary>
    public sealed class PlayerProgress : MonoBehaviour
    {
        private const string SaveKey = "street_kings_3d_progress_v1";
        public PlayerProgressData Data { get; private set; }

        private void Awake() { Load(); }

        public void CompleteRace(int rewardCash, int elapsedMilliseconds)
        {
            if (Data == null) Load();

            long updatedCash = (long)Data.cash + Mathf.Max(0, rewardCash);
            Data.cash = (int)Math.Min(int.MaxValue, Math.Max(0L, updatedCash));
            if (Data.racesCompleted < int.MaxValue) Data.racesCompleted++;

            if (elapsedMilliseconds > 0 &&
                (Data.bestRaceTimeMilliseconds == 0 || elapsedMilliseconds < Data.bestRaceTimeMilliseconds))
                Data.bestRaceTimeMilliseconds = elapsedMilliseconds;

            Save();
        }

        public void GrantCash(int amount)
        {
            if (Data == null) Load();
            long updatedCash = (long)Data.cash + Mathf.Max(0, amount);
            Data.cash = (int)Math.Min(int.MaxValue, Math.Max(0L, updatedCash));
            Save();
        }

        public bool TrySpendCash(int amount)
        {
            if (Data == null) Load();
            if (amount < 0 || Data.cash < amount) return false;

            Data.cash -= amount;
            Save();
            return true;
        }

        public void Save()
        {
            if (Data == null) return;
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        public void Load()
        {
            string json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrEmpty(json))
            {
                Data = new PlayerProgressData();
                return;
            }

            try
            {
                Data = JsonUtility.FromJson<PlayerProgressData>(json) ?? new PlayerProgressData();
            }
            catch (Exception)
            {
                Data = new PlayerProgressData();
            }

            // Repair invalid or older save values before gameplay uses them.
            Data.cash = Mathf.Max(0, Data.cash);
            Data.racesCompleted = Mathf.Max(0, Data.racesCompleted);
            Data.bestRaceTimeMilliseconds = Mathf.Max(0, Data.bestRaceTimeMilliseconds);
        }

        public void ResetProgress()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            Data = new PlayerProgressData();
            PlayerPrefs.Save();
        }
    }
}

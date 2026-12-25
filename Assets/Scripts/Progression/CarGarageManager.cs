using System;
using UnityEngine;

namespace StreetKings3D
{
    [Serializable]
    public sealed class GarageCar
    {
        public string carId = "starter";
        public GameObject carPrefab;
        [Min(0)] public int unlockPrice;
    }

    /// <summary>Offline car ownership, purchase and selection. Configure unique IDs and prefabs in the Inspector.</summary>
    public sealed class CarGarageManager : MonoBehaviour
    {
        [SerializeField] private PlayerProgress playerProgress;
        [SerializeField] private GarageCar[] cars;
        [SerializeField] private Transform spawnPoint;

        private const string SelectedCarKey = "street_kings_3d_selected_car_v1";
        private GameObject activeCar;

        public string SelectedCarId => PlayerPrefs.GetString(SelectedCarKey, cars != null && cars.Length > 0 && cars[0] != null ? cars[0].carId : "starter");
        public int CarCount => cars == null ? 0 : cars.Length;
        public int SelectedCarIndex
        {
            get
            {
                for (int i = 0; i < CarCount; i++)
                    if (ValidIndex(i) && string.Equals(cars[i].carId, SelectedCarId, StringComparison.Ordinal))
                        return i;
                return CarCount > 0 && ValidIndex(0) ? 0 : -1;
            }
        }

        private void Awake()
        {
            if (playerProgress == null) playerProgress = FindObjectOfType<PlayerProgress>();
            activeCar = GameObject.FindGameObjectWithTag("Player");
        }

        private void Start()
        {
            // Restore the previously selected owned car when a new session starts.
            int savedIndex = SelectedCarIndex;
            if (savedIndex > 0 && IsOwned(savedIndex) && cars[savedIndex].carPrefab != null)
                SelectCar(savedIndex);
        }

        public bool IsOwned(int index)
        {
            if (!ValidIndex(index)) return false;
            return index == 0 || PlayerPrefs.GetInt(OwnedKey(cars[index].carId), 0) == 1;
        }

        public bool TryBuy(int index)
        {
            if (!ValidIndex(index) || IsOwned(index) || playerProgress == null) return false;
            if (!playerProgress.TrySpendCash(Mathf.Max(0, cars[index].unlockPrice))) return false;
            PlayerPrefs.SetInt(OwnedKey(cars[index].carId), 1);
            PlayerPrefs.Save();
            return true;
        }

        public bool SelectCar(int index)
        {
            if (!ValidIndex(index) || !IsOwned(index) || cars[index].carPrefab == null) return false;

            Vector3 position = spawnPoint != null ? spawnPoint.position : transform.position;
            Quaternion rotation = spawnPoint != null ? spawnPoint.rotation : transform.rotation;
            GameObject replacement = Instantiate(cars[index].carPrefab, position, rotation);
            if (replacement == null) return false;

            replacement.tag = "Player";
            GameObject previousCar = activeCar;
            if (previousCar == null) previousCar = GameObject.FindGameObjectWithTag("Player");
            activeCar = replacement;

            CameraFollow[] cameras = FindObjectsOfType<CameraFollow>();
            foreach (CameraFollow cameraFollow in cameras)
                if (cameraFollow != null) cameraFollow.SetTarget(replacement.transform);

            if (previousCar != null && previousCar != replacement) Destroy(previousCar);
            PlayerPrefs.SetString(SelectedCarKey, cars[index].carId);
            PlayerPrefs.Save();
            return true;
        }

        public string GetCarId(int index) => ValidIndex(index) ? cars[index].carId : string.Empty;
        public int GetCarPrice(int index) => ValidIndex(index) ? Mathf.Max(0, cars[index].unlockPrice) : -1;

        private bool ValidIndex(int index)
        {
            if (cars == null || index < 0 || index >= cars.Length || cars[index] == null ||
                string.IsNullOrWhiteSpace(cars[index].carId)) return false;

            for (int i = 0; i < cars.Length; i++)
            {
                if (i == index || cars[i] == null) continue;
                if (string.Equals(cars[i].carId, cars[index].carId, StringComparison.Ordinal))
                    return false;
            }
            return true;
        }

        private static string OwnedKey(string id) => "street_kings_3d_car_owned_" + id;
    }
}
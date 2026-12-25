using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using StreetKings3D;

/// <summary>
/// Opens the generated demo scene additively and checks its required gameplay wiring.
/// Does not modify the scene, run Play Mode or build a player.
/// </summary>
public static class StreetKingsDemoSceneValidator
{
    private const string ScenePath = "Assets/Scenes/StreetKingsDemo.unity";

    [MenuItem("Street Kings/Validate Demo Scene")]
    public static void ValidateDemoScene()
    {
        List<string> issues = new List<string>();
        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        bool openedHere = !scene.IsValid() || !scene.isLoaded;

        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath))
        {
            issues.Add("Demo scene is missing. Run Street Kings > Build Demo Scene first.");
            ShowResults(issues);
            return;
        }

        if (openedHere)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);

        if (!scene.IsValid() || !scene.isLoaded)
        {
            issues.Add("Unity could not load the generated demo scene.");
            ShowResults(issues);
            return;
        }

        List<GameObject> objects = new List<GameObject>();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                objects.Add(child.gameObject);
        }

        GameObject player = objects.Find(item => item.CompareTag("Player"));
        if (player == null)
        {
            issues.Add("No GameObject tagged Player was found.");
        }
        else
        {
            if (player.GetComponent<Rigidbody>() == null)
                issues.Add("Player car is missing Rigidbody.");
            if (player.GetComponent<ArcadeCarController>() == null)
                issues.Add("Player car is missing ArcadeCarController.");
            if (player.GetComponent<WheelVisuals>() == null)
                issues.Add("Player car is missing WheelVisuals.");
            if (player.GetComponent<CarPaintCustomization>() == null)
                issues.Add("Player car is missing CarPaintCustomization.");
            ValidatePlayerCar(player, issues);
        }
        CheckComponent<Rigidbody>(objects, "Player/traffic rigidbody", issues);
        CheckComponent<CameraFollow>(objects, "Follow camera", issues);
        CheckComponent<MobileDriveInput>(objects, "Mobile driving input", issues);
        CheckComponent<RaceProgress>(objects, "Race progress manager", issues);
        CheckComponent<RaceCheckpoint>(objects, "Race checkpoints", issues);
        CheckComponent<PlayerProgress>(objects, "Offline player progress", issues);
        CheckComponent<MissionProgressTracker>(objects, "Mission tracker", issues);
        CheckComponent<CarGarageManager>(objects, "Car garage manager", issues);
        CheckComponent<GarageMenuController>(objects, "Garage menu", issues);
        CheckComponent<RaceHud>(objects, "Race HUD", issues);
        CheckComponent<MainMenuController>(objects, "Main menu", issues);
        CheckComponent<PauseMenuController>(objects, "Pause menu", issues);
        CheckComponent<TrafficWaypointAI>(objects, "Waypoint traffic AI", issues);
        CheckComponent<AdMobIntegrationGate>(objects, "AdMob SDK integration gate", issues);
        CheckComponent<UnityEngine.EventSystems.EventSystem>(objects, "UI EventSystem", issues);

        int checkpointCount = CountComponents<RaceCheckpoint>(objects);
        if (checkpointCount < 3)
            issues.Add("Expected at least 3 race checkpoints, found " + checkpointCount + ".");
        ValidateRaceWiring(objects, checkpointCount, issues);
        ValidateMissionWiring(objects, issues);
        ValidateGarageWiring(objects, issues);
        ValidateCameraTarget(objects, player, issues);
        ValidateTrafficRoutes(objects, issues);
        ValidateTouchControls(objects, issues);
        ValidateAdMobWiring(objects, issues);

        int trafficCount = CountComponents<TrafficWaypointAI>(objects);
        if (trafficCount < 2)
            issues.Add("Expected at least 2 waypoint traffic cars, found " + trafficCount + ".");

        bool inBuildSettings = false;
        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            if (buildScene.path == ScenePath && buildScene.enabled)
            {
                inBuildSettings = true;
                break;
            }
        }
        if (!inBuildSettings)
            issues.Add("Demo scene is not enabled in Build Settings.");

        if (openedHere)
            EditorSceneManager.CloseScene(scene, true);

        ShowResults(issues);
    }


    private static void ValidatePlayerCar(GameObject player, List<string> issues)
    {
        ArcadeCarController controller = player.GetComponent<ArcadeCarController>();
        if (controller != null)
        {
            SerializedObject data = new SerializedObject(controller);
            foreach (string wheelName in new[] { "frontLeft", "frontRight", "rearLeft", "rearRight" })
            {
                SerializedProperty wheel = data.FindProperty(wheelName);
                if (wheel == null || wheel.objectReferenceValue == null)
                    issues.Add("Player car ArcadeCarController is missing WheelCollider: " + wheelName + ".");
                else
                {
                    WheelCollider collider = wheel.objectReferenceValue as WheelCollider;
                    if (collider != null && collider.attachedRigidbody != player.GetComponent<Rigidbody>())
                        issues.Add("Player car WheelCollider " + wheelName + " is not attached to the Player Rigidbody.");
                }
            }
        }

        WheelVisuals visuals = player.GetComponent<WheelVisuals>();
        if (visuals != null)
        {
            SerializedProperty wheels = new SerializedObject(visuals).FindProperty("wheels");
            if (wheels == null || wheels.arraySize < 4)
                issues.Add("Player car WheelVisuals must have four wheel entries.");
            else
            {
                for (int i = 0; i < wheels.arraySize; i++)
                {
                    SerializedProperty item = wheels.GetArrayElementAtIndex(i);
                    if (item.FindPropertyRelative("collider").objectReferenceValue == null ||
                        item.FindPropertyRelative("mesh").objectReferenceValue == null)
                        issues.Add("Player car WheelVisuals entry " + (i + 1) + " is missing a collider or mesh.");
                }
            }
        }
    }

    private static void ValidateRaceWiring(List<GameObject> objects, int checkpointCount, List<string> issues)
    {
        RaceProgress race = null;
        foreach (GameObject item in objects)
        {
            race = item.GetComponent<RaceProgress>();
            if (race != null) break;
        }
        if (race == null) return;

        SerializedObject raceData = new SerializedObject(race);
        SerializedProperty total = raceData.FindProperty("totalCheckpoints");
        SerializedProperty progress = raceData.FindProperty("playerProgress");
        SerializedProperty missions = raceData.FindProperty("missionTracker");
        if (total == null || total.intValue != checkpointCount)
            issues.Add("RaceProgress totalCheckpoints must match the number of checkpoint objects.");
        if (progress == null || progress.objectReferenceValue == null)
            issues.Add("RaceProgress is missing its PlayerProgress reference.");
        if (missions == null || missions.objectReferenceValue == null)
            issues.Add("RaceProgress is missing its MissionProgressTracker reference.");

        HashSet<int> indices = new HashSet<int>();
        foreach (GameObject item in objects)
        {
            RaceCheckpoint checkpoint = item.GetComponent<RaceCheckpoint>();
            if (checkpoint == null) continue;
            SerializedObject checkpointData = new SerializedObject(checkpoint);
            int index = checkpointData.FindProperty("checkpointIndex").intValue;
            UnityEngine.Object linkedRace = checkpointData.FindProperty("raceProgress").objectReferenceValue;
            if (!indices.Add(index))
                issues.Add("Duplicate race checkpoint index " + index + ".");
            if (linkedRace != race)
                issues.Add("Checkpoint " + index + " does not reference the scene RaceProgress.");
        }
        for (int i = 0; i < checkpointCount; i++)
            if (!indices.Contains(i))
                issues.Add("Race checkpoint index " + i + " is missing.");
    }

    private static void ValidateGarageWiring(List<GameObject> objects, List<string> issues)
    {
        CarGarageManager garage = null;
        foreach (GameObject item in objects)
        {
            garage = item.GetComponent<CarGarageManager>();
            if (garage != null) break;
        }
        if (garage == null) return;

        SerializedObject data = new SerializedObject(garage);
        SerializedProperty progress = data.FindProperty("playerProgress");
        SerializedProperty spawn = data.FindProperty("spawnPoint");
        SerializedProperty cars = data.FindProperty("cars");
        if (progress == null || progress.objectReferenceValue == null)
            issues.Add("CarGarageManager is missing PlayerProgress.");
        if (spawn == null || spawn.objectReferenceValue == null)
            issues.Add("CarGarageManager is missing its spawn point.");
        if (cars == null || cars.arraySize == 0)
        {
            issues.Add("CarGarageManager has no configured cars.");
            return;
        }

        HashSet<string> ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < cars.arraySize; i++)
        {
            SerializedProperty entry = cars.GetArrayElementAtIndex(i);
            string id = entry.FindPropertyRelative("carId").stringValue;
            GameObject prefab = entry.FindPropertyRelative("carPrefab").objectReferenceValue as GameObject;
            if (string.IsNullOrWhiteSpace(id) || !ids.Add(id.Trim()))
                issues.Add("Garage car " + (i + 1) + " has an empty or duplicate ID.");
            if (prefab == null)
            {
                issues.Add("Garage car " + (i + 1) + " has no prefab.");
                continue;
            }
            if (prefab.GetComponent<Rigidbody>() == null ||
                prefab.GetComponent<ArcadeCarController>() == null ||
                prefab.GetComponent<CarPaintCustomization>() == null)
                issues.Add("Garage prefab '" + id + "' is missing Rigidbody, ArcadeCarController or CarPaintCustomization.");
        }
    }


    private static void ValidateMissionWiring(List<GameObject> objects, List<string> issues)
    {
        MissionProgressTracker tracker = null;
        RaceProgress race = null;
        foreach (GameObject item in objects)
        {
            if (tracker == null) tracker = item.GetComponent<MissionProgressTracker>();
            if (race == null) race = item.GetComponent<RaceProgress>();
        }
        if (tracker == null) return;

        SerializedProperty missions = new SerializedObject(tracker).FindProperty("missions");
        if (missions == null || missions.arraySize == 0)
        {
            issues.Add("MissionProgressTracker has no configured missions.");
            return;
        }

        HashSet<string> ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < missions.arraySize; i++)
        {
            SerializedProperty mission = missions.GetArrayElementAtIndex(i);
            string id = mission.FindPropertyRelative("missionId").stringValue;
            int target = mission.FindPropertyRelative("target").intValue;
            int reward = mission.FindPropertyRelative("cashReward").intValue;
            if (string.IsNullOrWhiteSpace(id) || !ids.Add(id.Trim()))
                issues.Add("Mission " + (i + 1) + " has an empty or duplicate ID.");
            if (target < 1) issues.Add("Mission '" + id + "' must have a target of at least one.");
            if (reward < 0) issues.Add("Mission '" + id + "' has a negative cash reward.");
        }

        if (race != null)
        {
            int missionIndex = new SerializedObject(race).FindProperty("firstRaceMissionIndex").intValue;
            if (missionIndex < 0 || missionIndex >= missions.arraySize)
                issues.Add("RaceProgress firstRaceMissionIndex does not point to a configured mission.");
        }
    }

    private static void ValidateTrafficRoutes(List<GameObject> objects, List<string> issues)
    {
        foreach (GameObject item in objects)
        {
            TrafficWaypointAI traffic = item.GetComponent<TrafficWaypointAI>();
            if (traffic == null) continue;
            if (item.GetComponent<Rigidbody>() == null)
                issues.Add("Traffic car '" + item.name + "' is missing Rigidbody.");
            SerializedProperty waypoints = new SerializedObject(traffic).FindProperty("waypoints");
            if (waypoints == null || waypoints.arraySize < 2)
            {
                issues.Add("Traffic car '" + item.name + "' needs at least two waypoints.");
                continue;
            }
            int assigned = 0;
            for (int i = 0; i < waypoints.arraySize; i++)
                if (waypoints.GetArrayElementAtIndex(i).objectReferenceValue != null) assigned++;
            if (assigned < 2)
                issues.Add("Traffic car '" + item.name + "' has fewer than two assigned waypoints.");
        }
    }

    private static void ValidateAdMobWiring(List<GameObject> objects, List<string> issues)
    {
        AdMobIntegrationGate gate = null;
        foreach (GameObject item in objects)
        {
            gate = item.GetComponent<AdMobIntegrationGate>();
            if (gate != null) break;
        }
        if (gate == null) return;

        SerializedProperty setup = new SerializedObject(gate).FindProperty("setup");
        if (setup == null || setup.objectReferenceValue == null)
        {
            issues.Add("AdMobIntegrationGate is missing its AdMobSetup asset.");
            return;
        }
        AdMobSetup config = setup.objectReferenceValue as AdMobSetup;
        if (config == null || !config.HasAndroidIds)
            issues.Add("AdMobSetup must contain the Android App ID and all three ad unit IDs.");
    }

    private static void ValidateTouchControls(List<GameObject> objects, List<string> issues)
    {
        int eventTriggers = CountComponents<UnityEngine.EventSystems.EventTrigger>(objects);
        int raycasters = CountComponents<UnityEngine.UI.GraphicRaycaster>(objects);
        if (eventTriggers < 4)
            issues.Add("Mobile HUD must contain four hold-control EventTriggers; found " + eventTriggers + ".");
        if (raycasters == 0)
            issues.Add("Mobile HUD is missing a GraphicRaycaster.");
    }

    private static void ValidateCameraTarget(List<GameObject> objects, GameObject player, List<string> issues)
    {
        if (player == null) return;
        foreach (GameObject item in objects)
        {
            CameraFollow camera = item.GetComponent<CameraFollow>();
            if (camera == null) continue;
            SerializedProperty target = new SerializedObject(camera).FindProperty("target");
            if (target == null || target.objectReferenceValue != player.transform)
                issues.Add("CameraFollow target is not assigned to the Player car.");
        }
    }

    private static void CheckComponent<T>(List<GameObject> objects, string label, List<string> issues)
        where T : Component
    {
        if (CountComponents<T>(objects) == 0)
            issues.Add("Missing " + label + " (" + typeof(T).Name + ").");
    }

    private static int CountComponents<T>(List<GameObject> objects) where T : Component
    {
        int count = 0;
        foreach (GameObject item in objects)
            count += item.GetComponents<T>().Length;
        return count;
    }

    private static void ShowResults(List<string> issues)
    {
        if (issues.Count == 0)
        {
            Debug.Log("Street Kings demo scene validation passed. This checks scene wiring only; it does not compile scripts or test runtime physics.");
            EditorUtility.DisplayDialog("Demo Scene Validation Passed",
                "Required gameplay components, checkpoints, traffic and Build Settings entry were found. Run Play Mode and inspect the Console next.",
                "OK");
            return;
        }

        string message = string.Join("\n", issues);
        Debug.LogError("Street Kings demo scene validation found issues:\n" + message);
        EditorUtility.DisplayDialog("Demo Scene Validation Needs Attention", message, "OK");
    }
}


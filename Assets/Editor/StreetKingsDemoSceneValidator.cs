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
        CheckComponent<UnityEngine.EventSystems.EventSystem>(objects, "UI EventSystem", issues);

        int checkpointCount = CountComponents<RaceCheckpoint>(objects);
        if (checkpointCount < 3)
            issues.Add("Expected at least 3 race checkpoints, found " + checkpointCount + ".");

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


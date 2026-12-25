using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using StreetKings3D;

/// <summary>
/// Creates a playable primitive-based driving demo. Run from
/// Street Kings > Build Demo Scene inside the Unity Editor.
/// Replace the generated placeholder art before release.
/// </summary>
public static class StreetKingsDemoSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/StreetKingsDemo.unity";

    [MenuItem("Street Kings/Build Demo Scene")]
    public static void BuildDemoScene()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateLighting();
        CreateGroundAndRoads();

        GameObject car = CreateCar();
        CreateCamera(car.transform);
        MobileDriveInput input = new GameObject("Mobile Drive Input").AddComponent<MobileDriveInput>();
        CreateRaceRoute(car);
        CreateCityPlaceholder();
        CreateTraffic();
        CreateGarage(car);

        CreateHud(input);
        new GameObject("Race HUD").AddComponent<RaceHud>();
        PauseMenuController pauseMenu = new GameObject("Pause Menu").AddComponent<PauseMenuController>();
        MainMenuController mainMenu = new GameObject("Main Menu").AddComponent<MainMenuController>();
        SerializedObject menuData = new SerializedObject(mainMenu);
        SetObject(menuData, "pauseMenu", pauseMenu);
        menuData.ApplyModifiedPropertiesWithoutUndo();

        AdMobSetup adMobSetup = EnsureAdMobSetupAsset();
        AdMobIntegrationGate adMobGate = new GameObject("AdMob Integration").AddComponent<AdMobIntegrationGate>();
        SerializedObject adMobData = new SerializedObject(adMobGate);
        SetObject(adMobData, "setup", adMobSetup);
        adMobData.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        AssetDatabase.SaveAssets();
        Debug.Log("Street Kings demo scene created at " + ScenePath +
                  ". Press Play to test keyboard controls; use on-screen buttons on touch devices.");
    }

    private static AdMobSetup EnsureAdMobSetupAsset()
    {
        const string folder = "Assets/Settings";
        const string assetPath = folder + "/AdMobSetup.asset";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets", "Settings");

        AdMobSetup setup = AssetDatabase.LoadAssetAtPath<AdMobSetup>(assetPath);
        if (setup == null)
        {
            setup = ScriptableObject.CreateInstance<AdMobSetup>();
            AssetDatabase.CreateAsset(setup, assetPath);
            AssetDatabase.SaveAssets();
        }
        return setup;
    }

    private static void CreateLighting()
    {
        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);
        GameObject sun = new GameObject("Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    private static void CreateGroundAndRoads()
    {
        CreateCube("Ground", new Vector3(0f, -0.6f, 20f), new Vector3(260f, 1f, 240f),
            new Color(0.18f, 0.42f, 0.2f));
        CreateCube("Race Road", new Vector3(0f, -0.05f, 20f), new Vector3(12f, 0.1f, 85f),
            new Color(0.12f, 0.12f, 0.13f));
        for (int z = -18; z <= 58; z += 8)
            CreateCube("Road Line", new Vector3(0f, 0.012f, z), new Vector3(0.18f, 0.025f, 3f),
                new Color(0.95f, 0.85f, 0.2f));
    }

    private static GameObject CreateCar()
    {
        GameObject car = new GameObject("Player Car");
        car.tag = "Player";
        car.transform.position = new Vector3(0f, 0.36f, -12f);
        Rigidbody body = car.AddComponent<Rigidbody>();
        body.mass = 1250f;
        body.centerOfMass = new Vector3(0f, -0.35f, 0f);

        CreateChildCube(car.transform, "Car Body", new Vector3(0f, 0.25f, 0f),
            new Vector3(1.8f, 0.55f, 3.6f), new Color(0.8f, 0.08f, 0.06f));
        CreateChildCube(car.transform, "Cabin", new Vector3(0f, 0.78f, -0.25f),
            new Vector3(1.45f, 0.65f, 1.65f), new Color(0.12f, 0.2f, 0.28f));

        WheelCollider fl = CreateWheelCollider(car.transform, "Front Left WheelCollider", -0.95f, 0.0f, 1.15f);
        WheelCollider fr = CreateWheelCollider(car.transform, "Front Right WheelCollider", 0.95f, 0.0f, 1.15f);
        WheelCollider rl = CreateWheelCollider(car.transform, "Rear Left WheelCollider", -0.95f, 0.0f, -1.15f);
        WheelCollider rr = CreateWheelCollider(car.transform, "Rear Right WheelCollider", 0.95f, 0.0f, -1.15f);

        Transform[] meshes =
        {
            CreateWheelMesh(car.transform, "Front Left Wheel", -0.95f, 0f, 1.15f),
            CreateWheelMesh(car.transform, "Front Right Wheel", 0.95f, 0f, 1.15f),
            CreateWheelMesh(car.transform, "Rear Left Wheel", -0.95f, 0f, -1.15f),
            CreateWheelMesh(car.transform, "Rear Right Wheel", 0.95f, 0f, -1.15f)
        };

        ArcadeCarController controller = car.AddComponent<ArcadeCarController>();
        SerializedObject serialized = new SerializedObject(controller);
        SetObject(serialized, "frontLeft", fl);
        SetObject(serialized, "frontRight", fr);
        SetObject(serialized, "rearLeft", rl);
        SetObject(serialized, "rearRight", rr);
        serialized.ApplyModifiedPropertiesWithoutUndo();

        WheelVisuals visuals = car.AddComponent<WheelVisuals>();
        SerializedObject visualData = new SerializedObject(visuals);
        SerializedProperty wheelArray = visualData.FindProperty("wheels");
        wheelArray.arraySize = 4;
        WheelCollider[] colliders = { fl, fr, rl, rr };
        for (int i = 0; i < 4; i++)
        {
            SerializedProperty element = wheelArray.GetArrayElementAtIndex(i);
            element.FindPropertyRelative("collider").objectReferenceValue = colliders[i];
            element.FindPropertyRelative("mesh").objectReferenceValue = meshes[i];
        }
        visualData.ApplyModifiedPropertiesWithoutUndo();

        Renderer bodyRenderer = car.transform.Find("Car Body").GetComponent<Renderer>();
        CarPaintCustomization paint = car.AddComponent<CarPaintCustomization>();
        SerializedObject paintData = new SerializedObject(paint);
        SerializedProperty bodyRenderers = paintData.FindProperty("bodyRenderers");
        bodyRenderers.arraySize = 1;
        bodyRenderers.GetArrayElementAtIndex(0).objectReferenceValue = bodyRenderer;
        paintData.ApplyModifiedPropertiesWithoutUndo();
        return car;
    }

    private static WheelCollider CreateWheelCollider(Transform parent, string name, float x, float y, float z)
    {
        GameObject wheel = new GameObject(name);
        wheel.transform.SetParent(parent, false);
        wheel.transform.localPosition = new Vector3(x, y, z);
        WheelCollider collider = wheel.AddComponent<WheelCollider>();
        collider.radius = 0.36f;
        collider.suspensionDistance = 0.18f;
        return collider;
    }

    private static Transform CreateWheelMesh(Transform parent, string name, float x, float y, float z)
    {
        GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        wheel.name = name;
        wheel.transform.SetParent(parent, false);
        wheel.transform.localPosition = new Vector3(x, y, z);
        wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        wheel.transform.localScale = new Vector3(0.22f, 0.36f, 0.36f);
        Object.DestroyImmediate(wheel.GetComponent<Collider>());
        wheel.GetComponent<Renderer>().sharedMaterial = MakeMaterial(Color.black);
        return wheel.transform;
    }

    private static void CreateCamera(Transform target)
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 65f;
        cameraObject.AddComponent<AudioListener>();
        CameraFollow follow = cameraObject.AddComponent<CameraFollow>();
        SerializedObject data = new SerializedObject(follow);
        SetObject(data, "target", target);
        data.ApplyModifiedPropertiesWithoutUndo();
        cameraObject.transform.position = target.position + new Vector3(0f, 5f, -9f);
    }

    private static void CreateRaceRoute(GameObject car)
    {
        PlayerProgress savedProgress = new GameObject("Player Progress").AddComponent<PlayerProgress>();
        RaceProgress progress = new GameObject("Race Progress").AddComponent<RaceProgress>();
        SerializedObject progressData = new SerializedObject(progress);
        SetObject(progressData, "playerProgress", savedProgress);
        MissionProgressTracker missions = new GameObject("Mission Progress").AddComponent<MissionProgressTracker>();
        SerializedObject missionData = new SerializedObject(missions);
        SerializedProperty missionArray = missionData.FindProperty("missions");
        missionArray.arraySize = 1;
        SerializedProperty firstMission = missionArray.GetArrayElementAtIndex(0);
        firstMission.FindPropertyRelative("missionId").stringValue = "first-race";
        firstMission.FindPropertyRelative("title").stringValue = "Complete your first race";
        firstMission.FindPropertyRelative("target").intValue = 1;
        firstMission.FindPropertyRelative("cashReward").intValue = 100;
        missionData.ApplyModifiedPropertiesWithoutUndo();
        SetObject(progressData, "missionTracker", missions);
        progressData.FindProperty("totalCheckpoints").intValue = 3;
        progressData.FindProperty("completionReward").intValue = 250;
        progressData.ApplyModifiedPropertiesWithoutUndo();

        for (int i = 0; i < 3; i++)
        {
            GameObject gate = new GameObject("Checkpoint " + (i + 1));
            gate.transform.position = new Vector3(0f, 1f, 5f + i * 18f);
            BoxCollider trigger = gate.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(11f, 3f, 1.5f);
            RaceCheckpoint checkpoint = gate.AddComponent<RaceCheckpoint>();
            SerializedObject data = new SerializedObject(checkpoint);
            data.FindProperty("checkpointIndex").intValue = i;
            SetObject(data, "raceProgress", progress);
            data.ApplyModifiedPropertiesWithoutUndo();
            CreateCube("Checkpoint Marker", gate.transform.position + Vector3.up * 2f,
                new Vector3(11f, 0.12f, 0.2f), new Color(0.1f, 0.8f, 1f));
        }
    }

    private static void CreateCityPlaceholder()
    {
        GameObject city = new GameObject("Placeholder City");
        city.transform.position = new Vector3(95f, 0f, 0f);
        ProceduralCityBlock generator = city.AddComponent<ProceduralCityBlock>();
        generator.Generate();
    }


    private static void CreateTraffic()
    {
        // Two simple traffic cars follow opposite lanes of the demo road.
        CreateTrafficCar("Traffic Car Northbound", new Vector3(3.1f, 0.55f, -6f),
            new[] { new Vector3(3.1f, 0.5f, -10f), new Vector3(3.1f, 0.5f, 18f), new Vector3(3.1f, 0.5f, 48f) },
            new Color(0.08f, 0.35f, 0.85f), 7f);
        CreateTrafficCar("Traffic Car Southbound", new Vector3(-3.1f, 0.55f, 42f),
            new[] { new Vector3(-3.1f, 0.5f, 48f), new Vector3(-3.1f, 0.5f, 18f), new Vector3(-3.1f, 0.5f, -10f) },
            new Color(0.9f, 0.55f, 0.05f), 6f);
    }

    private static void CreateTrafficCar(string carName, Vector3 start,
        Vector3[] route, Color color, float speed)
    {
        GameObject car = CreateCube(carName, start, new Vector3(1.5f, 0.85f, 2.8f), color);
        Rigidbody body = car.AddComponent<Rigidbody>();
        body.mass = 900f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        Transform[] waypoints = new Transform[route.Length];
        for (int i = 0; i < route.Length; i++)
        {
            GameObject waypoint = new GameObject(carName + " Waypoint " + (i + 1));
            waypoint.transform.position = route[i];
            waypoints[i] = waypoint.transform;
        }

        TrafficWaypointAI ai = car.AddComponent<TrafficWaypointAI>();
        SerializedObject data = new SerializedObject(ai);
        SerializedProperty waypointArray = data.FindProperty("waypoints");
        waypointArray.arraySize = waypoints.Length;
        for (int i = 0; i < waypoints.Length; i++)
            waypointArray.GetArrayElementAtIndex(i).objectReferenceValue = waypoints[i];
        data.FindProperty("cruiseSpeed").floatValue = speed;
        data.FindProperty("reachDistance").floatValue = 4f;
        data.ApplyModifiedPropertiesWithoutUndo();
    }


    private static void CreateGarage(GameObject starterCar)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder("Assets/Materials"))
            AssetDatabase.CreateFolder("Assets", "Materials");

        string[] ids = { "starter", "street", "sport" };
        int[] prices = { 0, 500, 1200 };
        Color[] paints =
        {
            new Color(0.8f, 0.08f, 0.06f),
            new Color(0.08f, 0.35f, 0.85f),
            new Color(0.12f, 0.12f, 0.14f)
        };
        GameObject[] prefabs = new GameObject[ids.Length];

        for (int i = 0; i < ids.Length; i++)
        {
            GameObject source = starterCar;
            GameObject temporary = null;
            string materialPath = "Assets/Materials/" + ids[i] + "_body.mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(materialPath) != null)
                AssetDatabase.DeleteAsset(materialPath);
            Material bodyMaterial = MakeMaterial(paints[i]);
            AssetDatabase.CreateAsset(bodyMaterial, materialPath);

            if (i > 0)
            {
                temporary = Object.Instantiate(starterCar);
                temporary.name = ids[i] + " Car";
                temporary.tag = "Untagged";
                source = temporary;
            }

            Renderer body = source.transform.Find("Car Body").GetComponent<Renderer>();
            body.sharedMaterial = bodyMaterial;
            prefabs[i] = PrefabUtility.SaveAsPrefabAsset(source,
                "Assets/Prefabs/" + ids[i] + "_car.prefab");
            if (temporary != null) Object.DestroyImmediate(temporary);
        }

        Transform spawn = new GameObject("Garage Spawn Point").transform;
        spawn.position = starterCar.transform.position;
        spawn.rotation = starterCar.transform.rotation;

        PlayerProgress progress = Object.FindObjectOfType<PlayerProgress>();
        CarGarageManager garage = new GameObject("Car Garage").AddComponent<CarGarageManager>();
        SerializedObject garageData = new SerializedObject(garage);
        SetObject(garageData, "playerProgress", progress);
        SetObject(garageData, "spawnPoint", spawn);
        SerializedProperty cars = garageData.FindProperty("cars");
        cars.arraySize = ids.Length;
        for (int i = 0; i < ids.Length; i++)
        {
            SerializedProperty entry = cars.GetArrayElementAtIndex(i);
            entry.FindPropertyRelative("carId").stringValue = ids[i];
            entry.FindPropertyRelative("carPrefab").objectReferenceValue = prefabs[i];
            entry.FindPropertyRelative("unlockPrice").intValue = prices[i];
        }
        garageData.ApplyModifiedPropertiesWithoutUndo();

        GarageMenuController menu = new GameObject("Garage Menu").AddComponent<GarageMenuController>();
        SerializedObject menuData = new SerializedObject(menu);
        SetObject(menuData, "garage", garage);
        menuData.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
    }

    private static void CreateHud(MobileDriveInput input)
    {
        GameObject canvasObject = new GameObject("Mobile HUD", typeof(Canvas), typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        if (Object.FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        CreateHoldButton(canvas.transform, input, "LEFT", "PressLeft", "ReleaseLeft",
            new Vector2(150f, 130f), new Vector2(180f, 120f));
        CreateHoldButton(canvas.transform, input, "RIGHT", "PressRight", "ReleaseRight",
            new Vector2(370f, 130f), new Vector2(180f, 120f));
        CreateHoldButton(canvas.transform, input, "GAS", "PressThrottle", "ReleaseThrottle",
            new Vector2(-300f, 130f), new Vector2(220f, 120f));
        CreateHoldButton(canvas.transform, input, "BRAKE", "PressBrake", "ReleaseBrake",
            new Vector2(-550f, 130f), new Vector2(180f, 120f));
    }

    private static void CreateHoldButton(Transform parent, MobileDriveInput input, string label,
        string pressMethod, string releaseMethod, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image),
            typeof(Button), typeof(EventTrigger));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        buttonObject.GetComponent<Image>().color = new Color(0.05f, 0.08f, 0.12f, 0.78f);

        GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(buttonObject.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = textRect.offsetMax = Vector2.zero;
        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 34;
        text.color = Color.white;

        EventTrigger trigger = buttonObject.GetComponent<EventTrigger>();
        trigger.triggers = new System.Collections.Generic.List<EventTrigger.Entry>();
        AddEvent(trigger, EventTriggerType.PointerDown, input, pressMethod);
        AddEvent(trigger, EventTriggerType.PointerUp, input, releaseMethod);
        AddEvent(trigger, EventTriggerType.PointerExit, input, releaseMethod);
    }

    private static void AddEvent(EventTrigger trigger, EventTriggerType type, MobileDriveInput target, string method)
    {
        System.Action action = method switch
        {
            "PressLeft" => target.PressLeft,
            "ReleaseLeft" => target.ReleaseLeft,
            "PressRight" => target.PressRight,
            "ReleaseRight" => target.ReleaseRight,
            "PressThrottle" => target.PressThrottle,
            "ReleaseThrottle" => target.ReleaseThrottle,
            "PressBrake" => target.PressBrake,
            "ReleaseBrake" => target.ReleaseBrake,
            _ => null
        };
        if (action == null) return;
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(_ => action());
        trigger.triggers.Add(entry);
    }

    private static GameObject CreateCube(string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.position = position;
        cube.transform.localScale = scale;
        cube.GetComponent<Renderer>().sharedMaterial = MakeMaterial(color);
        return cube;
    }

    private static void CreateChildCube(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject cube = CreateCube(name, parent.TransformPoint(position), scale, color);
        cube.transform.SetParent(parent, true);
    }

    private static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = color;
        return material;
    }

    private static void SetObject(SerializedObject data, string propertyName, Object value)
    {
        data.FindProperty(propertyName).objectReferenceValue = value;
    }
}

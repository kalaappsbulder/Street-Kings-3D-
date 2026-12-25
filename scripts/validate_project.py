#!/usr/bin/env python3
"""Fast repository sanity checks; Unity compilation still requires the Unity Editor."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
REQUIRED = [
    "ProjectSettings/ProjectVersion.txt",
    "Packages/manifest.json",
    "Assets/Scripts/Vehicle/ArcadeCarController.cs",
    "Assets/Scripts/UI/RaceHud.cs",
    "Assets/Scripts/UI/PauseMenuController.cs",
    "Assets/Scripts/UI/MainMenuController.cs",
    "Assets/Scripts/UI/GarageMenuController.cs",
    "Assets/Scripts/Vehicle/MobileDriveInput.cs",
    "Assets/Scripts/Vehicle/CameraFollow.cs",
    "Assets/Scripts/Vehicle/WheelVisuals.cs",
    "Assets/Scripts/Vehicle/CarPaintCustomization.cs",
    "Assets/Scripts/Racing/RaceCheckpoint.cs",
    "Assets/Scripts/Racing/RaceProgress.cs",
    "Assets/Scripts/World/ProceduralCityBlock.cs",
    "Assets/Scripts/Progression/PlayerProgress.cs",
    "Assets/Scripts/Progression/CarGarageManager.cs",
    "Assets/Scripts/Progression/MissionProgressTracker.cs",
    "Assets/Scripts/World/TrafficWaypointAI.cs",
    "Assets/Scripts/Ads/AdMobSetup.cs",
    "Assets/Scripts/Ads/AdMobIntegrationGate.cs",
    "Assets/Editor/StreetKingsDemoSceneBuilder.cs",
    "Assets/Editor/StreetKingsAndroidReleaseSetup.cs",
    "Assets/Editor/StreetKingsDemoSceneValidator.cs",
    ".github/workflows/unity-editor-validation.yml",
    ".github/workflows/android-cloud-qa-apk.yml",
    "Assets/Editor/StreetKingsCloudBuild.cs",
]
missing = [path for path in REQUIRED if not (ROOT / path).is_file()]
if missing:
    raise SystemExit("Missing required project files: " + ", ".join(missing))

version = (ROOT / "ProjectSettings/ProjectVersion.txt").read_text(encoding="utf-8")
if "m_EditorVersion: 2022.3.62f1" not in version:
    raise SystemExit("Unexpected Unity editor version")

manifest = json.loads((ROOT / "Packages/manifest.json").read_text(encoding="utf-8"))
if "dependencies" not in manifest or not isinstance(manifest["dependencies"], dict):
    raise SystemExit("Unity package manifest has no dependencies object")
if manifest["dependencies"].get("com.google.ads.mobile") != "11.8.0":
    raise SystemExit("Official Google Mobile Ads Unity plugin 11.8.0 is not configured")
registries = manifest.get("scopedRegistries", [])
if not any(registry.get("url") == "https://package.openupm.com" and "com.google" in registry.get("scopes", []) for registry in registries):
    raise SystemExit("OpenUPM Google package registry is not configured")

for path in REQUIRED:
    if path.endswith(".cs"):
        source = (ROOT / path).read_text(encoding="utf-8")
        if not source.strip() or "using UnityEngine;" not in source:
            raise SystemExit("Invalid or empty Unity C# source: " + path)

builder = (ROOT / "Assets/Editor/StreetKingsDemoSceneBuilder.cs").read_text(encoding="utf-8")
if "Street Kings/Build Demo Scene" not in builder or "StreetKingsDemo.unity" not in builder:
    raise SystemExit("Demo scene builder is missing its menu command or scene path")

race = (ROOT / "Assets/Scripts/Racing/RaceProgress.cs").read_text(encoding="utf-8")
for token in ("completionReward", "CompleteRace(", "ElapsedMilliseconds", "onRaceCompleted", "finalElapsedMilliseconds"):
    if token not in race:
        raise SystemExit("Race progression is missing required feature: " + token)

if 'SetObject(progressData, "playerProgress", savedProgress)' not in builder:
    raise SystemExit("Demo scene does not connect race completion to offline player progress")

ads = (ROOT / "Assets/Scripts/Ads/AdMobIntegrationGate.cs").read_text(encoding="utf-8")
if "RequestBanner" not in ads or "RequestInterstitial" not in ads or "RequestRewarded" not in ads:
    raise SystemExit("AdMob integration gate is missing an ad format entry point")
for token in ("BannerView(", "InterstitialAd.Load(", "RewardedAd.Load(", "ShowRewardedAd(", "GrantCash(", "TestBannerId", "TestInterstitialId", "TestRewardedId", "OnAdFullScreenContentClosed", "DestroyBanner(", "DestroyInterstitial(", "DestroyRewarded("):
    if token not in ads:
        raise SystemExit("AdMob format implementation is missing required lifecycle/reward behavior: " + token)
if "useGoogleTestAds = true" not in ads or "RaceCompleted += HandleRaceCompleted" not in ads:
    raise SystemExit("AdMob must default to Google test units and subscribe to race completion")
if "using GoogleMobileAds.Ump.Api;" not in ads or "ConsentInformation.Update(" not in ads or "ConsentForm.LoadAndShowConsentFormIfRequired(" not in ads:
    raise SystemExit("AdMob startup is missing the Google UMP consent update and required form flow")
if "ConsentInformation.CanRequestAds()" not in ads or "ShowPrivacyOptionsForm(" not in ads:
    raise SystemExit("AdMob requests are not gated by consent or missing the privacy options form")
if "enableUmpDebugSettings" not in ads or "forceEeaConsentForTesting" not in ads or "TestDeviceHashedIds" not in ads:
    raise SystemExit("UMP test-device and forced-geography test settings are missing")
if "BeginConsentFlow();" not in ads or "InitializeGoogleMobileAds();" not in ads:
    raise SystemExit("Google Mobile Ads SDK must initialize only after the consent decision")
if "RaceCompleted?.Invoke()" not in race or "public event Action RaceCompleted" not in race:
    raise SystemExit("Race completion event is not exposed for natural-break interstitial placement")
if "using GoogleMobileAds.Api;" not in ads or "MobileAds.Initialize(" not in ads or "IsSdkInitialized" not in ads:
    raise SystemExit("AdMob integration gate is missing official SDK initialization")
if "EnsureAdMobSetupAsset()" not in builder or 'AddComponent<AdMobIntegrationGate>()' not in builder:
    raise SystemExit("Generated demo scene does not create and wire the AdMob setup asset and SDK gate")

garage = (ROOT / "Assets/Scripts/Progression/CarGarageManager.cs").read_text(encoding="utf-8")
for token in ("TryBuy(", "SelectCar(", "IsOwned("):
    if token not in garage:
        raise SystemExit("Garage system is missing required method: " + token)

missions = (ROOT / "Assets/Scripts/Progression/MissionProgressTracker.cs").read_text(encoding="utf-8")
if "AddProgress(" not in missions or "GrantCash(" not in missions:
    raise SystemExit("Mission progression or reward integration is missing")
if "missions[i].missionId.Trim()" not in missions or "StringComparison.OrdinalIgnoreCase" not in missions:
    raise SystemExit("Mission IDs are not checked case-insensitively for duplicate save keys")
if 'Prefix + mission.missionId.Trim()' not in missions:
    raise SystemExit("Mission progress does not use normalized IDs consistently")

hud = (ROOT / "Assets/Scripts/UI/RaceHud.cs").read_text(encoding="utf-8")
if "velocity.magnitude" not in hud or "TotalCheckpoints" not in hud or "ElapsedMilliseconds" not in hud:
    raise SystemExit("Race HUD is missing speed or checkpoint display")
if "missionTracker.GetProgress(i)" not in hud or "MISSIONS  DONE" not in hud:
    raise SystemExit("Race HUD is missing mission progress/completion feedback")
if "ShowRewardedAd()" not in hud or "WATCH AD" not in hud or "RewardedCashAmount" not in hud:
    raise SystemExit("Race HUD is missing its configured rewarded-ad interaction")
if "topInset = Application.isMobilePlatform ? 64f * densityScale : 14f * scale" not in hud:
    raise SystemExit("Race HUD does not leave safe space below the top-anchored mobile banner")
if "IsPrivacyOptionsRequired" not in hud or "ShowPrivacyOptions()" not in hud or "AD PRIVACY OPTIONS" not in hud:
    raise SystemExit("Race HUD is missing the required AdMob privacy options entry point")

menu = (ROOT / "Assets/Scripts/UI/MainMenuController.cs").read_text(encoding="utf-8")
if "StartGame()" not in menu or "AudioListener.volume" not in menu:
    raise SystemExit("Main menu is missing start or audio settings")

pause = (ROOT / "Assets/Scripts/UI/PauseMenuController.cs").read_text(encoding="utf-8")
if "RestartRace()" not in pause or "Time.timeScale = 0f" not in pause or 'new GameObject("Main Menu")' not in builder:
    raise SystemExit("Pause menu is missing pause or race restart support")

scene_validator = (ROOT / "Assets/Editor/StreetKingsDemoSceneValidator.cs").read_text(encoding="utf-8")
for token in ("Street Kings/Validate Demo Scene", "OpenSceneMode.Additive", "ArcadeCarController",
              "RaceCheckpoint", "CarGarageManager", "TrafficWaypointAI", "EditorBuildSettings.scenes", "CompareTag(\"Player\")", "CarPaintCustomization", "ValidatePlayerCar(", "ValidateRaceWiring(", "ValidateGarageWiring(", "ValidateCameraTarget(", "frontLeft", "totalCheckpoints", "checkpointIndex", "StringComparer.OrdinalIgnoreCase", "ValidateMissionWiring(", "ValidateTrafficRoutes(", "ValidateTouchControls(", "ValidateAdMobWiring(", "AdMobIntegrationGate", "AdMobSetup", "EventTrigger", "GraphicRaycaster"):
    if token not in scene_validator:
        raise SystemExit("Demo scene validator is missing required check: " + token)

android_setup = (ROOT / "Assets/Editor/StreetKingsAndroidReleaseSetup.cs").read_text(encoding="utf-8")
for token in ("Configure Android Release Settings", "Configure AdMob SDK App ID", "Validate Android Release Settings",
              "AndroidApiLevel24", "(AndroidSdkVersions)35", "AndroidArchitecture.ARM64",
              "ScriptingImplementation.IL2CPP", "LandscapeLeft", "BuildPipeline.IsBuildTargetSupported", "StreetKingsDemo.unity", "bundleVersionCode", "Regex.IsMatch"):
    if token not in android_setup:
        raise SystemExit("Android release setup is missing required configuration: " + token)
if "BuildPipeline.BuildPlayer" in android_setup or "BuildPlayerOptions" in android_setup:
    raise SystemExit("Android settings helper must not start an APK/AAB build")

if "CreateTraffic();" not in builder or "TrafficWaypointAI" not in builder or "CreateTrafficCar(" not in builder:
    raise SystemExit("Demo scene does not create and configure traffic waypoint cars")
traffic = (ROOT / "Assets/Scripts/World/TrafficWaypointAI.cs").read_text(encoding="utf-8")
if "TryFindWaypoint(" not in traffic or "waypoints[candidate] == null" not in traffic:
    raise SystemExit("Traffic AI does not safely skip missing waypoint references")

if "CreateGarage(car);" not in builder or "PrefabUtility.SaveAsPrefabAsset" not in builder or "GarageMenuController" not in builder:
    raise SystemExit("Demo scene does not create car prefabs and wire the garage UI")

if "replacement.tag = \"Player\"" not in garage or "cameraFollow.SetTarget(replacement.transform)" not in garage:
    raise SystemExit("Garage car selection does not update the active player and camera")
if "Restore the previously selected owned car" not in garage or "SelectCar(savedIndex)" not in garage:
    raise SystemExit("Garage does not restore the previously selected car on startup")
if "HasDrivablePrefab(" not in garage or "ArcadeCarController" not in garage or "Rigidbody" not in garage:
    raise SystemExit("Garage does not reject prefabs without required driving components")
if "public bool ApplyPaint(int index)" not in garage or "GetActivePaintCustomization()" not in garage:
    raise SystemExit("Garage does not expose active car paint customization")
if "pauseMenu.SetPlayerBody(replacementBody)" not in garage or "public void SetPlayerBody(" not in pause:
    raise SystemExit("Garage car swaps do not refresh the pause/restart player reference")

mobile_input = (ROOT / "Assets/Scripts/Vehicle/MobileDriveInput.cs").read_text(encoding="utf-8")
for token in ("OnApplicationFocus(", "OnApplicationPause(", "OnDisable(", "ResetInput()"):
    if token not in mobile_input:
        raise SystemExit("Mobile input does not clear held controls after focus/pause changes: " + token)

controller = (ROOT / "Assets/Scripts/Vehicle/ArcadeCarController.cs").read_text(encoding="utf-8")
if "reverseRequested" not in controller or "driveInput = reverseRequested ? -brake : throttle" not in controller:
    raise SystemExit("Vehicle controller is missing low-speed reverse support")
if "Input.GetAxis(\"Vertical\")" not in controller or "Mathf.Clamp01(-verticalInput)" not in controller:
    raise SystemExit("Keyboard reverse input is not mapped to the S/down control")
if "Mathf.Max(mobileInput.Brake, Mathf.Clamp01(-verticalInput))" not in controller:
    raise SystemExit("Keyboard reverse is lost when the mobile input component is present")

garage_ui = (ROOT / "Assets/Scripts/UI/GarageMenuController.cs").read_text(encoding="utf-8")
for token in ("TryBuy(", "SelectCar(", "GARAGE", "AVAILABLE CASH"):
    if token not in garage_ui:
        raise SystemExit("Garage UI is missing required interaction: " + token)
if "FindObjectOfType<PlayerProgress>()" not in garage_ui or "private PlayerProgress playerProgress;" not in garage_ui:
    raise SystemExit("Garage UI does not cache the player progress reference")
if '"PAINT -"' not in garage_ui or '"PAINT +"' not in garage_ui or "garage.ApplyPaint(" not in garage_ui:
    raise SystemExit("Garage UI is missing its car paint selection controls")

if "missionTracker.AddProgress(firstRaceMissionIndex)" not in race:
    raise SystemExit("Race completion is not connected to mission progression")
if 'missionArray.arraySize = 1' not in builder or 'missionTracker", missions' not in builder:
    raise SystemExit("Demo scene does not configure the first-race mission")

cloud_workflow = (ROOT / ".github/workflows/unity-editor-validation.yml").read_text(encoding="utf-8")
for token in ("workflow_dispatch:", "game-ci/unity-test-runner@v4", "unityVersion: 2022.3.62f1",
              "UNITY_LICENSE", "UNITY_EMAIL", "UNITY_PASSWORD", "testMode: EditMode",
              "Unity compile not run (license secrets missing)"):
    if token not in cloud_workflow:
        raise SystemExit("Cloud Unity validation workflow is missing required configuration: " + token)
if "game-ci/unity-builder@" in cloud_workflow or "targetPlatform: Android" in cloud_workflow:
    raise SystemExit("Cloud validation workflow must not build an APK/AAB")

android_build_workflow = (ROOT / ".github/workflows/android-cloud-qa-apk.yml").read_text(encoding="utf-8")
for token in ("workflow_dispatch:", "confirm_apk_build:", "default: false",
              "game-ci/unity-builder@v4", "targetPlatform: Android",
              "buildMethod: StreetKingsCloudBuild.BuildAndroidTestApk",
              "UNITY_LICENSE", "UNITY_EMAIL", "UNITY_PASSWORD",
              "actions/upload-artifact@v4", "StreetKings3D-QA.apk"):
    if token not in android_build_workflow:
        raise SystemExit("Android cloud QA build workflow is missing required configuration: " + token)
if "if: needs.check-prerequisites.outputs.approved == 'true'" not in android_build_workflow:
    raise SystemExit("Android cloud QA build is not gated by explicit manual approval")
cloud_builder = (ROOT / "Assets/Editor/StreetKingsCloudBuild.cs").read_text(encoding="utf-8")
for token in ("BuildAndroidTestApk()", "StreetKingsDemoSceneBuilder.BuildDemoScene()",
              "ConfigureGoogleMobileAdsAppId()", "BuildPipeline.BuildPlayer(options)",
              "BuildOptions.Development", "AndroidApiLevel24", "(AndroidSdkVersions)35",
              "AndroidArchitecture.ARM64", "ScriptingImplementation.IL2CPP",
              "BuildResult.Succeeded", "EditorApplication.Exit(1)"):
    if token not in cloud_builder:
        raise SystemExit("Cloud Android build method is missing required behavior: " + token)
if "useGoogleTestAds = true" not in ads:
    raise SystemExit("Cloud QA APK must keep Google test ads enabled by default")

# Catch common accidental truncation in checked-in C# source. This is not a C# compiler.
for path in REQUIRED:
    if path.endswith(".cs"):
        source = (ROOT / path).read_text(encoding="utf-8")
        if source.count("{") != source.count("}"):
            raise SystemExit("Unbalanced braces in C# source: " + path)
        if "\\\\nusing " in source:
            raise SystemExit("Escaped newline found in C# using directives: " + path)

print(f"Repository checks passed: {len(REQUIRED)} required files, Unity version, package JSON, AdMob SDK dependency/initialization, race rewards, demo scene builder, scene validator, Android release preflight and no-APK cloud validation and approval-gated Android QA build workflows.")

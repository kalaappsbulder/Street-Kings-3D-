using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Applies safe Android release defaults and validates the project settings.
/// This tool never starts a build or creates a signed package.
/// </summary>
public static class StreetKingsAndroidReleaseSetup
{
    private const string DefaultApplicationId = "com.kalaapps.streetkings3d";

    [MenuItem("Street Kings/Configure Android Release Settings")]
    public static void ConfigureAndroidReleaseSettings()
    {
        PlayerSettings.companyName = "Kala Apps";
        PlayerSettings.productName = "Street Kings 3D";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, DefaultApplicationId);
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel35;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);

        AssetDatabase.SaveAssets();
        Debug.Log("Street Kings Android release defaults configured. Confirm the application ID is available before publishing.");
        EditorUtility.DisplayDialog(
            "Android Settings Configured",
            "Android defaults are configured for Street Kings 3D (minimum API 24, target API 35). Review the application ID and install Android Build Support, SDK/NDK and OpenJDK. No APK or AAB was built.",
            "OK");
    }

    [MenuItem("Street Kings/Configure AdMob SDK App ID")]
    public static void ConfigureAdMobSdkAppId()
    {
        StreetKings3D.AdMobSetup setup =
            AssetDatabase.LoadAssetAtPath<StreetKings3D.AdMobSetup>("Assets/Settings/AdMobSetup.asset");
        if (setup == null || string.IsNullOrWhiteSpace(setup.AndroidAppId))
        {
            EditorUtility.DisplayDialog("AdMob Setup Missing",
                "Run Street Kings > Build Demo Scene first so the AdMobSetup asset is created.",
                "OK");
            return;
        }

        ScriptableObject sdkSettings =
            AssetDatabase.LoadAssetAtPath<ScriptableObject>(
                "Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset");
        if (sdkSettings == null)
        {
            EditorUtility.DisplayDialog("Google Mobile Ads Settings Missing",
                "Open Assets > Google Mobile Ads > Settings once so the plugin creates its settings asset, then run this command again.",
                "OK");
            return;
        }

        SerializedObject settings = new SerializedObject(sdkSettings);
        SerializedProperty appId = settings.FindProperty("adMobAndroidAppId");
        if (appId == null)
        {
            EditorUtility.DisplayDialog("Unsupported SDK Settings",
                "The installed Google Mobile Ads settings asset does not expose the expected Android App ID field. Configure it in the Google Mobile Ads Settings window.",
                "OK");
            return;
        }

        appId.stringValue = setup.AndroidAppId.Trim();
        settings.ApplyModifiedProperties();
        EditorUtility.SetDirty(sdkSettings);
        AssetDatabase.SaveAssets();
        Debug.Log("Street Kings Android AdMob App ID copied into Google Mobile Ads SDK settings.");
        EditorUtility.DisplayDialog("AdMob App ID Configured",
            "The Android App ID was copied into Google Mobile Ads settings. SDK package resolution and Android build validation are still required.",
            "OK");
    }

    [MenuItem("Street Kings/Validate Android Release Settings")]
    public static void ValidateAndroidReleaseSettings()
    {
        List<string> issues = new List<string>();
        string applicationId = PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android);

        if (string.IsNullOrWhiteSpace(applicationId) ||
            !Regex.IsMatch(applicationId, @"^[A-Za-z][A-Za-z0-9_]*(\.[A-Za-z][A-Za-z0-9_]*)+$"))
            issues.Add("Set a valid Android application identifier.");
        if (string.IsNullOrWhiteSpace(PlayerSettings.bundleVersion) || PlayerSettings.Android.bundleVersionCode < 1)
            issues.Add("Set a valid app version name and positive Android version code.");
        if (PlayerSettings.GetScriptingBackend(BuildTargetGroup.Android) != ScriptingImplementation.IL2CPP)
            issues.Add("Set the Android scripting backend to IL2CPP.");
        if (PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
            issues.Add("Set Android target architecture to ARM64.");
        if ((int)PlayerSettings.Android.minSdkVersion < (int)AndroidSdkVersions.AndroidApiLevel23)
            issues.Add("Set Android minimum API level to 24 or higher.");
        if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.LandscapeLeft &&
            PlayerSettings.defaultInterfaceOrientation != UIOrientation.LandscapeRight)
            issues.Add("Set the default orientation to landscape.");
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            issues.Add("Install Android Build Support, Android SDK/NDK and OpenJDK through Unity Hub.");
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/StreetKingsDemo.unity") == null)
            issues.Add("Generate the demo scene using Street Kings > Build Demo Scene.");
        bool demoSceneEnabled = false;
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.path == "Assets/Scenes/StreetKingsDemo.unity" && scene.enabled)
            {
                demoSceneEnabled = true;
                break;
            }
        }
        if (!demoSceneEnabled)
            issues.Add("Add and enable the StreetKingsDemo scene in Build Settings.");

        if (issues.Count == 0)
        {
            Debug.Log("Street Kings Android release preflight passed. This does not verify signing, compilation or device behavior.");
            EditorUtility.DisplayDialog("Android Settings", "Android release preflight passed. Signing, Unity compilation and physical-device testing still need to be checked.", "OK");
            return;
        }

        string message = string.Join("\n", issues);
        Debug.LogError("Street Kings Android settings need attention:\n" + message);
        EditorUtility.DisplayDialog("Android Settings Need Attention", message, "OK");
    }
}

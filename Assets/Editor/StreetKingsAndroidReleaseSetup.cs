using System.Collections.Generic;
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
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);

        AssetDatabase.SaveAssets();
        Debug.Log("Street Kings Android release defaults configured. Confirm the application ID is available before publishing.");
        EditorUtility.DisplayDialog(
            "Android Settings Configured",
            "Android defaults are configured for Street Kings 3D. Review the application ID and install Android Build Support, SDK/NDK and OpenJDK. No APK or AAB was built.",
            "OK");
    }

    [MenuItem("Street Kings/Validate Android Release Settings")]
    public static void ValidateAndroidReleaseSettings()
    {
        List<string> issues = new List<string>();
        string applicationId = PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android);

        if (string.IsNullOrWhiteSpace(applicationId) || !applicationId.Contains("."))
            issues.Add("Set a valid Android application identifier.");
        if (PlayerSettings.GetScriptingBackend(BuildTargetGroup.Android) != ScriptingImplementation.IL2CPP)
            issues.Add("Set the Android scripting backend to IL2CPP.");
        if (PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
            issues.Add("Set Android target architecture to ARM64.");
        if ((int)PlayerSettings.Android.minSdkVersion < (int)AndroidSdkVersions.AndroidApiLevel23)
            issues.Add("Set Android minimum API level to 23 or higher.");
        if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.LandscapeLeft &&
            PlayerSettings.defaultInterfaceOrientation != UIOrientation.LandscapeRight)
            issues.Add("Set the default orientation to landscape.");

        if (issues.Count == 0)
        {
            Debug.Log("Street Kings Android Player Settings validation passed. This does not verify SDK installation, signing, compilation or device behavior.");
            EditorUtility.DisplayDialog("Android Settings", "Player Settings validation passed. SDK installation, signing, compilation and device testing still need to be checked.", "OK");
            return;
        }

        string message = string.Join("\n", issues);
        Debug.LogError("Street Kings Android settings need attention:\n" + message);
        EditorUtility.DisplayDialog("Android Settings Need Attention", message, "OK");
    }
}

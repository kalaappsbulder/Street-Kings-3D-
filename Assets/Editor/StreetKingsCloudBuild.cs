using System;
using System.IO;
using System.Linq;
using System.Reflection;
using StreetKings3D;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>Cloud-only Android QA build. Creates a development APK, not a store release.</summary>
public static class StreetKingsCloudBuild
{
    private const string ScenePath = "Assets/Scenes/StreetKingsDemo.unity";
    private const string OutputPath = "build/Android/StreetKings3D-QA.apk";

    public static void BuildAndroidTestApk()
    {
        try
        {
            StreetKingsDemoSceneBuilder.BuildDemoScene();
            ConfigureAndroidPlayerSettings();
            ConfigureGoogleMobileAdsAppId();

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
                throw new InvalidOperationException("Demo scene was not generated: " + ScenePath);

            EditorBuildSettingsScene[] enabledScenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).ToArray();
            if (enabledScenes.Length == 0 || !enabledScenes.Any(scene => scene.path == ScenePath))
                throw new InvalidOperationException("StreetKingsDemo.unity is not enabled in Editor Build Settings.");

            AdMobSetup setup = AssetDatabase.LoadAssetAtPath<AdMobSetup>("Assets/Settings/AdMobSetup.asset");
            if (setup == null || !setup.HasAndroidIds)
                throw new InvalidOperationException("AdMobSetup is missing the owner-provided Android IDs.");

            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
            if (File.Exists(OutputPath)) File.Delete(OutputPath);

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = enabledScenes.Select(scene => scene.path).ToArray(),
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.Development
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report == null || report.summary.result != BuildResult.Succeeded)
            {
                string result = report == null ? "no BuildReport returned" :
                    report.summary.result + " (errors: " + report.summary.totalErrors + ")";
                throw new InvalidOperationException("Android QA APK build failed: " + result);
            }
            if (!File.Exists(OutputPath) || new FileInfo(OutputPath).Length == 0)
                throw new InvalidOperationException("Unity reported success but the QA APK is missing or empty.");

            Debug.Log("STREET KINGS QA APK BUILD SUCCEEDED: " + Path.GetFullPath(OutputPath) +
                      ". Development/test APK only; not a Play Store release.");
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
    }

    private static void ConfigureAndroidPlayerSettings()
    {
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            throw new InvalidOperationException("Could not switch Unity to Android. Check Android Build Support.");

        PlayerSettings.companyName = "Kala Apps";
        PlayerSettings.productName = "Street Kings 3D";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.kalaapps.streetkings3d");
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)35;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        EditorUserBuildSettings.buildAppBundle = false;
        AssetDatabase.SaveAssets();
    }

    private static void ConfigureGoogleMobileAdsAppId()
    {
        AdMobSetup setup = AssetDatabase.LoadAssetAtPath<AdMobSetup>("Assets/Settings/AdMobSetup.asset");
        if (setup == null || string.IsNullOrWhiteSpace(setup.AndroidAppId))
            throw new InvalidOperationException("AdMobSetup Android App ID is empty.");

        Type settingsType = AppDomain.CurrentDomain.GetAssemblies()
            .Select(assembly => assembly.GetType("GoogleMobileAds.Editor.GoogleMobileAdsSettings"))
            .FirstOrDefault(type => type != null);
        if (settingsType == null)
            throw new InvalidOperationException("Google Mobile Ads Editor settings type was not found. Check SDK import.");

        MethodInfo loadInstance = settingsType.GetMethod("LoadInstance", BindingFlags.Static | BindingFlags.NonPublic);
        if (loadInstance == null)
            throw new InvalidOperationException("Google Mobile Ads settings loader was not found.");

        ScriptableObject settings = loadInstance.Invoke(null, null) as ScriptableObject;
        if (settings == null)
            throw new InvalidOperationException("Google Mobile Ads settings asset could not be created.");

        PropertyInfo appId = settingsType.GetProperty("GoogleMobileAdsAndroidAppId",
            BindingFlags.Instance | BindingFlags.Public);
        if (appId == null || !appId.CanWrite)
            throw new InvalidOperationException("Google Mobile Ads Android App ID setting is not writable.");

        appId.SetValue(settings, setup.AndroidAppId.Trim(), null);
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();
        Debug.Log("Configured owner-provided AdMob App ID; game ads remain on Google test ad units.");
    }
}

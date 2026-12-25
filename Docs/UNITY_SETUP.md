# Unity setup and release checklist

Use Unity **2022.3.62f1**. This is an Android-first greybox prototype; iOS is a later target.

## Generate and test the demo scene

1. Install Unity 2022.3.62f1 through Unity Hub.
2. For Android work, include Android Build Support, Android SDK & NDK Tools and OpenJDK.
3. Clone the repository and open its root folder in Unity Hub.
4. Wait for Package Manager import and script compilation. Resolve every Console error before proceeding.
5. In the Editor menu, select **Street Kings > Build Demo Scene**.
6. Open `Assets/Scenes/StreetKingsDemo.unity`; the builder also adds it to Build Settings.
7. Run **Street Kings > Validate Demo Scene**. Resolve any missing Player car components, gameplay managers, checkpoints, traffic, UI EventSystem or Build Settings entries it reports.
8. Press Play. Use WASD/arrow keys in Editor. On touch devices, use the steering, throttle and brake hold buttons.
9. Press **START RACE**, pass checkpoints in order, confirm cash and best-time save, then test Pause/Resume/Restart.
10. Test the title master-volume setting. The current prototype has no production sound assets, so there may be no audible change.
11. Check the Console and fix all errors/warnings that affect gameplay.

The generated scene uses primitive placeholder art. It is a functional greybox target for integration testing, not a finished city or production car.

## Configure optional gameplay components

- **Garage:** the generated demo creates starter/street/sport placeholder car prefabs and a purchase/select overlay (open with GARAGE on touch or G in Editor). Replace placeholder cars with production prefabs, then adjust IDs, prices and spawn point on `CarGarageManager`.
- **Paint:** assign the body renderers on each vehicle's `CarPaintCustomization`.
- **Missions:** configure unique mission IDs, titles, targets and rewards on `MissionProgressTracker`. The demo scene includes a first-race objective.
- **Traffic:** the generated demo includes two primitive traffic cars with Rigidbody and opposite waypoint routes. Replace them with production prefabs and tune routes, speeds and collision behavior before release.

## Android release preparation

1. In Unity, run **Street Kings > Configure Android Release Settings** to apply the project's landscape, IL2CPP, ARM64 and baseline API defaults.
2. Run **Street Kings > Validate Android Release Settings** and resolve any reported Player Settings issues.
3. Confirm that `com.kalaapps.streetkings3d` is available and change it if it conflicts with an existing app or your publishing account.
4. Install Android Build Support, Android SDK & NDK Tools and OpenJDK through Unity Hub.
5. Switch Build Settings to Android and confirm the application identifier.
6. Review version name/code, supported minimum/target API levels and landscape orientation.
7. Use IL2CPP and ARM64 for a Play Store release after checking plugin compatibility.
8. Keep signing keystore and passwords outside Git.
9. Run on physical Android devices and check touch input, frame rate, thermal behavior, memory and save persistence.
10. APK/AAB build is intentionally held until the project owner explicitly approves it.

## AdMob handoff

The repository now contains the owner-provided Android App ID and Banner, Interstitial and Rewarded ad unit IDs as defaults in `AdMobSetup.cs`. These IDs are configured in source, but ads are NOT live yet: the Google Mobile Ads Unity SDK is not included, no scene asset is wired to the gate, and the request gate is still a placeholder. Before activation:
1. Import the official Google Mobile Ads Unity plugin at a Unity 2022.3-compatible version, following Google's current Unity setup guide.
2. Create an `AdMobSetup` asset via **Assets > Create > Street Kings > AdMob Setup**; confirm all four prefilled IDs, then assign it to the `AdMobIntegrationGate` component in the demo scene.
3. Add the Android App ID to the SDK's required Android manifest/application configuration as specified by the installed plugin version.
4. Replace the placeholder request gate with SDK initialization, banner/interstitial/rewarded load/show callbacks, failure handling and rewarded-earned callback logic.
5. Implement and review the consent/privacy flow, then test with Google's test ad units before production IDs.
6. Verify placement, frequency, rewarded-callback handling and store/privacy disclosures.

Never commit private publisher credentials.

## iOS future phase

iOS is not configured. It will require Apple build tooling, iOS Player Settings, signing/provisioning, compatible plugin setup and physical-device testing.

## Release gate

Do not mark the project complete until:
- Unity opens with no compile errors.
- The generated scene is played through repeatedly and race/progression/pause/save behavior passes.
- Garage, traffic, missions, UI, audio and other advertised features are configured and tested.
- AdMob consent, privacy and ad callbacks are validated if ads are enabled.
- Android builds succeed and are tested on supported physical devices.
- Store assets, policies, signing and release metadata are ready.

Online multiplayer, matchmaking, authoritative server validation and anti-cheat require a separately designed backend and are not implemented by this prototype.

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

The repository now declares the official Google Mobile Ads Unity plugin **11.8.0** through the OpenUPM scoped registry. This plugin release declares Unity 2022.3 compatibility. The AdMob gate updates Google UMP consent on every Android app launch, displays any required consent form, and calls `MobileAds.Initialize()` only when `ConsentInformation.CanRequestAds()` permits requests. The demo-scene builder creates `Assets/Settings/AdMobSetup.asset` and wires the gate automatically. The owner-provided Android App ID and three ad unit IDs are prefilled in `AdMobSetup.cs`.

Complete these Unity Editor steps after opening the project:
1. Allow Unity Package Manager to resolve `com.google.ads.mobile` 11.8.0 and its External Dependency Manager dependency. Resolve any package/import errors before continuing.
2. Run **Street Kings > Build Demo Scene**. This creates the AdMob setup asset and assigns it to the scene's AdMob integration gate.
3. Open **Assets > Google Mobile Ads > Settings** once so the plugin creates its settings asset, then run **Street Kings > Configure AdMob SDK App ID** to copy the owner-provided Android App ID into the SDK settings.
4. Run **Street Kings > Validate Demo Scene** and confirm the AdMob setup check passes.
5. Run **Street Kings > Configure Android Release Settings** and **Validate Android Release Settings**. Google Mobile Ads 11.8.0 requires Android minimum API 24 and target API 35 or higher; the release helper now selects both values.
6. The generated scene's AdMob gate defaults to Google's official Android test ad unit IDs. It automatically loads a top banner and preloads interstitial/rewarded formats after SDK initialization. The mobile race HUD is offset below the banner; steering/throttle/brake buttons remain at the bottom of the screen.
7. The interstitial is offered only after every third completed race (a natural break). The HUD shows a rewarded-ad button on mobile; the default reward is $100 cash and is granted only from Google's earned-reward callback.
8. Keep **Use Google Test Ads** enabled during development. Do not click or test with live production ads. The owner IDs remain configured in AdMobSetup; the production switch is an Inspector setting on AdMobIntegrationGate and must only be changed after consent/privacy and device testing.
9. UMP consent is now requested on every Android app launch. If AdMob marks privacy options as required, the HUD exposes an **AD PRIVACY OPTIONS** entry point. The owner must still create and publish the appropriate privacy messages in AdMob > Privacy & messaging, configure the privacy policy and app disclosures, then test consent on-device.
10. For consent testing, first run once with UMP debug disabled and read the UMP test-device hash from the Unity/Android log. In the generated AdMobIntegrationGate Inspector, enable **Enable UMP Debug Settings**, paste that hash into **UMP Test Device Hashed Id**, and enable **Force EEA Consent For Testing** to simulate the regulated-region form on that test device. Disable both debug toggles and clear the hash before any production release. To repeat first-install consent testing, clear the app's data or reinstall it; never ship a call to UMP Reset().
11. Unity compilation, test-ad callback verification and physical Android testing remain release blockers. Ads are not confirmed live.
12. A manual GitHub Actions workflow named **Unity Editor validation (no APK build)** is available at Actions. It runs GameCI's Unity EditMode test runner (including project import and script compilation) only when the `UNITY_LICENSE`, `UNITY_EMAIL` and `UNITY_PASSWORD` repository Actions secrets are configured. It does not build an APK/AAB. Never share Unity credentials in chat or commit them.

### Enable the cloud Unity Editor check

This check is separate from the repository-only Python validator and does not build or upload an APK/AAB.

1. On a computer with Unity Hub, sign in to the Unity account and activate a Unity Personal license from **Unity Hub > Preferences > Licenses > Add > Get a free personal license**.
2. Copy the generated Unity license file contents (the `.ulf` file) into a GitHub Actions repository secret named `UNITY_LICENSE`.
3. In the repository's **Settings > Secrets and variables > Actions**, add `UNITY_EMAIL` and `UNITY_PASSWORD` as separate secrets. Do not put credentials in files, commits, issues or chat.
4. Open **Actions > Unity Editor validation (no APK build) > Run workflow**. The job uses Unity 2022.3.62f1 and GameCI to import the project, compile scripts and run EditMode tests. It does not run an Android player build.
5. After adding the secrets, push a new commit to `fix/gameplay-audit-step2` to trigger the push-based cloud check. The manual Run workflow option is available once the workflow exists on the repository's default branch.
6. Review the Unity test artifacts and logs. A successful Editor check still does not replace physical Android/ad testing.

If no computer with Unity Hub is available, the Unity Personal `.ulf` activation file cannot currently be generated from this Termux-only environment. The cloud workflow is prepared, but its license prerequisite remains a real blocker. Never send the Unity account password or license file to the assistant.

Never commit private publisher credentials.

### Build an Android QA APK in the cloud (phone-only workflow)

The repository includes **Android cloud QA APK (manual, approval-gated)**. It uses GameCI and Unity 2022.3.62f1 to generate the demo scene, configure the owner-provided AdMob App ID, compile IL2CPP for ARM64, and create a development/test APK. Google's test ad units remain enabled. This is for private installation testing only, not a signed Play Store release.

1. The repository owner must add Unity Personal activation secrets under **GitHub > Settings > Secrets and variables > Actions**: `UNITY_LICENSE` (contents of a Unity Personal `.ulf` file), `UNITY_EMAIL`, and `UNITY_PASSWORD`. GameCI's Personal-license flow requires a one-time activation to create the `.ulf`; a Unity account login alone is not enough.
2. Never paste the Unity password, license file, or GitHub token into this chat or a repository file. Enter them only in GitHub's encrypted Actions secrets.
3. Once this workflow is available on the repository's default branch, open **Actions > Android cloud QA APK (manual, approval-gated) > Run workflow**.
4. Leave **confirm_apk_build** false unless you explicitly want that QA APK build. To approve one build, select true and run it. Missing license secrets or false approval safely prevents the build.
5. After a successful run, open its **Artifacts** section and download `Street-Kings-3D-Android-QA-APK` to the Android phone. Install it, allow installation from that source if Android asks, and test launch, controls, races, pause/restart, garage, saves, consent form and Google test ads.
6. This is a development APK, not a release build. It is not signed with a Play Store upload key. Do not upload it to Google Play. Store signing, release configuration and final approval remain separate.

The workflow is manual and approval-gated: repository pushes never start an APK build. GitHub requires a workflow to exist on the default branch before it can be launched from the Actions UI. Do not merge the open project pull request unless the owner explicitly approves that merge.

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

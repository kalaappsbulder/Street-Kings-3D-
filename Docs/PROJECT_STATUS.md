# Street Kings 3D — implementation status

Last updated: 2026-12-25

## Implemented in repository

- Unity 2022.3.62f1 project/package scaffold.
- Basic WheelCollider rear-wheel-drive controller with clamped mobile/keyboard inputs, low-speed reverse on the brake control and S/down key (including when the mobile input component is present), and missing-wheel diagnostics.
- Touch hold input state for steering, throttle and brake; held controls are cleared when the app loses focus, pauses or disables the input component.
- Runtime demo HUD showing speed, saved cash, checkpoint/race-complete status, elapsed race time and compact mission progress/completion feedback; on mobile it leaves a safe top inset below the top-anchored AdMob banner.
- Title overlay with Start Race, saved master volume and Quit; pause overlay with Resume and Restart Race.
- Smooth third-person follow camera and wheel mesh pose synchronization.
- Ordered trigger checkpoints, elapsed race timing that freezes at the finish, one-time race completion event, and offline cash/best-time reward integration.
- Runtime placeholder city block generator.
- Local offline cash/race-count/best-time save with invalid-value repair and overflow guards.
- Basic selectable car body paint colors.
- Offline garage UI with cash balance, car purchase, selection and active-car paint color controls; the demo scene generator creates three primitive car prefabs and paint materials, validates that selected prefabs have a Rigidbody and driving controller, swaps the active player car/camera target, refreshes the pause/restart target and resets the race after a car swap, and restores the saved selected car on the next session.
- Offline mission progress tracker with configurable objectives and one-time cash rewards; duplicate mission IDs (including case-only variants) are rejected to prevent shared save keys from granting repeated rewards. The demo race grants the configured first-race mission on completion, and the HUD surfaces mission progress.
- Garage UI caches the player progress reference instead of searching the scene every GUI frame.
- Waypoint-following traffic AI configured by the generated demo scene with two primitive traffic cars on opposite waypoint routes; null/missing waypoint references are skipped safely.
- AdMob integration now uses the official Google Mobile Ads Unity SDK: anchored top banner, interstitial after every third completed race, and an optional rewarded-video HUD button that grants configurable offline cash only after the SDK reward callback. Google test ad unit IDs are enabled by default; production IDs remain stored in AdMobSetup and must only be enabled after consent/privacy and device verification.
- Unity Editor menu tool at **Street Kings > Build Demo Scene** that generates a primitive-based demo scene, player car with WheelColliders, follow camera, checkpoint route, placeholder city, on-screen touch buttons and two waypoint-driven traffic cars; it also adds the generated scene to Build Settings.
- Android release settings helper at **Street Kings > Configure Android Release Settings** and **Street Kings > Validate Android Release Settings**. It configures landscape, IL2CPP, ARM64 and baseline API settings, and preflights the application ID, versioning, Android Build Support and enabled demo scene without building an APK/AAB.
- Unity Editor scene validator at **Street Kings > Validate Demo Scene**. It opens the generated scene additively and checks the Player-tagged car's four WheelCollider and wheel-visual references, camera target, race manager references, sequential unique checkpoint indices, mission IDs/targets/rewards, garage spawn/player references and unique drivable prefabs, traffic waypoint assignments, four mobile hold-control events, UI raycaster, HUD, menus, EventSystem, traffic count and Build Settings entry without entering Play Mode or building.
- GitHub Actions repository structure and JSON validation workflow, including checks for reverse-input integration, safe traffic waypoint handling, unique mission IDs, and garage prefab/restart synchronization safeguards.

## Not yet implemented or verified

- The generated scene validator has been added and expanded to inspect serialized scene references, but has not yet been run in Unity. The generated scene has not yet been opened, compiled or play-tested in the Unity Editor. The scene builder also attaches the title and pause overlays. The demo scene builder now configures a first-race mission reward and keeps placeholder city blocks away from the test road.
- Race rewards and timing are wired in code but still need an in-Editor play test.
- Production car models, textures, sound, polished city art, pedestrians, AI opponents and authored mission content.
- Production car models, upgrades, deeper economy balancing and garage polish; current garage uses three generated greybox car prefabs.
- Online multiplayer service, matchmaking, authoritative server and anti-cheat.
- AdMob consent/privacy flow, test-device registration and in-Editor/physical Android ad callback verification remain outstanding. The scene must be regenerated in Unity to apply the new rewarded HUD wiring; the gate and race-completion subscription are found at runtime.
- Manual GameCI Unity Editor validation workflow is committed; it can import and compile the Unity project and run EditMode tests without building an APK/AAB, but it requires Unity Personal license file and Unity account secrets created by the owner. Android device testing and signed Android APK/AAB release artifacts remain outstanding.

## How to create the demo scene

1. Open the repository folder in Unity Hub using Unity 2022.3.62f1.
2. Wait for package import and script compilation to finish.
3. In Unity, select **Street Kings > Build Demo Scene**.
4. Run **Street Kings > Validate Demo Scene** and resolve any reported wiring issues.
5. Open Assets/Scenes/StreetKingsDemo.unity if it is not already open.
6. Press Play. Use keyboard WASD/arrow controls in the Editor. On a touch device, use the four on-screen buttons.
7. Check Console for errors and test the checkpoint route.
8. Configure production car prefabs and a garage screen in CarGarageManager, assign paint renderers, and author additional mission/traffic routes before expanding gameplay.
9. Do not enable ad requests until the Google Mobile Ads Unity plugin, consent flow, and owner-provided IDs are installed and reviewed.

The generated content is a greybox prototype, not finished production art. If Unity reports a compile or runtime issue, fix it before building Android.

## Platform scope

- Android is the current target. iOS is a future phase and has not been configured or tested.

## Release gate

Do not mark the project complete until the Unity project opens without errors, the generated scene is play-tested, all advertised systems are implemented, Android builds succeed, and gameplay is tested on supported physical devices. Multiplayer and ads require external service setup. Signing credentials must remain outside the repository.


## AdMob SDK integration update

- Added the official Google Mobile Ads Unity package 11.8.0 through the OpenUPM scoped registry; the package metadata targets Unity 2022.3.
- Updated Android minimum API to 24 and target API to 35, matching Google's current Unity quick-start requirements.
- AdMobIntegrationGate now initializes the official SDK on Android after a configured AdMobSetup asset is assigned.
- Demo scene generation now creates Assets/Settings/AdMobSetup.asset and wires the SDK gate; the scene validator checks the setup asset and IDs.
- The owner-provided Android App ID still must be entered in Assets > Google Mobile Ads > Settings inside Unity. Package resolution, Unity compilation and scene validation have not yet been run in this environment.
- The gate now implements a top-anchored banner, an interstitial opportunity after every third completed race, and a rewarded HUD action that grants the configured cash only from the SDK reward callback. Google test ad units are enabled by default; production IDs are stored in AdMobSetup and are not selected by default.
- Consent/privacy, Unity package resolution and C# compilation, generated-scene validation, test-ad callback verification and physical Android testing remain outstanding. Ads are not confirmed live.


## Phone-only cloud QA build update

- Added `Assets/Editor/StreetKingsCloudBuild.cs`: a Unity batch-mode entry point that generates the demo scene, applies Android API 24/35, landscape, IL2CPP and ARM64 settings, configures the Google Mobile Ads Android App ID through the plugin's settings loader, then creates a development/test APK at `build/Android/StreetKings3D-QA.apk`.
- Added **Android cloud QA APK (manual, approval-gated)** GitHub Actions workflow. It uses GameCI Unity 2022.3.62f1, uploads the QA APK as a seven-day artifact, and requires both explicit manual `confirm_apk_build=true` approval and the owner's `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD` Actions secrets. Pushes never build an APK. The QA APK is development-signed/test-only, not a Play Store release.
- The repository sanity workflow passed on the new cloud-build wiring (run #319). The Unity Editor workflow still skipped its actual compile job because Unity license secrets are not configured. No APK has been built yet.
- GitHub only allows manually dispatching a workflow after it exists on the repository's default branch. The workflow is currently on `fix/gameplay-audit-step2`; the open project PR must be merged by the owner before the Actions UI can launch it from the default branch. Do not merge without explicit owner approval.
- The remaining hard prerequisite is a Unity Personal activation `.ulf` plus Unity account email/password saved directly as GitHub Actions secrets. Never share these credentials in chat.

## Latest verified audit (2026-12-25)

- GitHub Repository checks run #323 completed successfully.
- Unity Editor validation run #20 completed its prerequisite check, but the actual Unity import/compile/EditMode test job was skipped because UNITY_LICENSE, UNITY_EMAIL and UNITY_PASSWORD are not configured. A green workflow result here is not evidence that Unity compiled the C# scripts.
- Android cloud QA APK run #1 completed its guard checks and correctly skipped the APK job because explicit manual approval and Unity license secrets were absent. No APK artifact was produced.
- The UMP consent flow is now implemented in AdMobIntegrationGate.cs: consent information update, required consent form, CanRequestAds gate, and privacy-options form entry point. What remains is configuring a published privacy message in the AdMob/UMP dashboard, supplying a privacy-policy URL and app disclosures where required, then testing the consent states and ad callbacks on an Android device. Therefore privacy/consent implementation is present, but compliance and runtime verification are not complete.
- The cloud build method's reflection-based App ID setup was checked against Google's v11.8.0 plugin source: LoadInstance() is internal static and GoogleMobileAdsAndroidAppId is a public writable property. This source-level compatibility check does not replace Unity compilation.
- The repository contains only ProjectSettings/ProjectVersion.txt; it does not currently contain a committed ProjectSettings.asset. The QA build helper therefore sets the provisional Android application ID to com.kalaapps.streetkings3d. Confirm this exact package ID in the Play Console before any store release; changing it after publication creates a different Android app identity.
- Current workflow runs are repository/static checks only. Unity compilation, generated-scene validation, Android packaging, installation, gameplay, and real ad/consent testing remain unverified.

## Follow-up CI run after this audit

- Repository checks run #325: passed.
- Unity Editor validation run #21: license-prerequisite check passed, actual Unity Editor compile/EditMode job skipped because the required secrets are still missing.
- Android cloud QA APK run #2: guard checks passed; APK job skipped because the manual approval input was false/absent and Unity secrets were missing. No build was launched.

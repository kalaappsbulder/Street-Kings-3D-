# Unity scene assembly checklist

The repository is a code scaffold, not yet a finished playable game. Use Unity **2022.3.62f1**.

## First playable driving scene

1. Open the repository folder in Unity Hub and allow package import to finish.
2. Create a scene named `Assets/Scenes/CityDrive.unity`.
3. Add a Plane (or authored road mesh) as the ground. Add a directional light.
4. Create a car root with a Rigidbody (mass around 1200), a body collider, and four WheelCollider children. Tune suspension and friction in the Inspector for the chosen vehicle model.
5. Add `ArcadeCarController` to the car root and assign all four WheelCollider references. Add `WheelVisuals` and assign each collider/visible wheel pair. Tag the car root `Player`.
6. Add a camera and `CameraFollow`; assign the car root as Target.
7. Add `MobileDriveInput` to a persistent input object. Build a Canvas with left, right, throttle and brake buttons. For each button, add EventTrigger Pointer Down -> the matching Press method, and Pointer Up -> the matching Release method. Do not use click-only events for hold controls.
8. Add `ProceduralCityBlock` to an empty object and use its component context menu **Generate Placeholder City**. This creates greybox roads/buildings, not finished art.
9. For a race, create trigger colliders with `RaceCheckpoint`, assign one shared `RaceProgress`, and number checkpoints from 0 in route order. Ensure the player's car root has the Player tag.
10. Save the scene and add it to Build Settings.

## Android project settings

- Switch Build Settings to Android.
- Set a unique application identifier, version, minimum/target API levels supported by your installed Unity/Android SDK.
- Use IL2CPP and ARM64 for a Play Store release; validate plugin compatibility before enabling stripping.
- Configure landscape orientation and test touch input on real devices.
- Keep signing keystore and passwords outside Git. Never commit them.
- Add AdMob only after creating the app/ad units in the publisher account; store no private credentials in source control.

## Still required before release

- Original vehicle, city, UI, audio and environment assets; collision and physics tuning.
- Main menu, pause/settings, garage/customization, mission/event flow, rewards/save data.
- Online multiplayer backend, matchmaking, authoritative validation and reconnect handling.
- AdMob SDK/configuration and consent/privacy flow.
- Device profiling, thermal/memory testing, Unity compilation, Android build and real-device QA.

The procedural city is a placeholder generator only. It is not a GTA-scale open world and does not include traffic, pedestrians, missions or streaming.

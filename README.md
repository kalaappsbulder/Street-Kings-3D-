# Street Kings 3D

Android-only 3D open-world racing game project.

## Current repository state
This repository was initially empty. The current commit establishes a Unity project scaffold and a minimal, code-only driving prototype. It is **not** a finished game and does not yet contain production art, a city, multiplayer, AdMob, or release builds.

## Engine
- Unity 2022.3 LTS (project version pinned in ProjectSettings/ProjectVersion.txt)
- C#
- Android target

## Open in Unity
1. Install Unity 2022.3 LTS with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Clone this repository.
3. Open the repository root in Unity Hub.
4. Create a 3D scene and add a vehicle GameObject with a Rigidbody and WheelColliders; attach `Assets/Scripts/Vehicle/ArcadeCarController.cs`.
5. Connect on-screen UI buttons to `MobileDriveInput` methods (press/release) for touch controls.

## Current limitations
The repository has not been built in Unity in this environment. No APK/AAB has been generated. A complete open world, vehicle assets, missions, garage, progression, online services, AdMob configuration, and device profiling remain future work. Never commit signing keys, passwords, or AdMob private credentials.

## Validation
GitHub Actions checks repository structure and JSON syntax. Unity compilation and Android builds require a configured Unity environment and licensed CI runner.

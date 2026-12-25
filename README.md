# Street Kings 3D

A Unity 3D driving/racing prototype targeting Android first. iOS is a future platform target. This repository is an actively developed greybox prototype, not a finished commercial game.

## Engine and project
- Unity 2022.3.62f1
- C# and Unity UI
- Android target; iOS support is planned for a later phase

## Open and generate the playable demo
1. Install Unity 2022.3.62f1 through Unity Hub with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Clone this repository and open its root folder in Unity Hub.
3. Wait for package import and C# compilation.
4. In the Unity Editor, select **Street Kings > Build Demo Scene**.
5. Open `Assets/Scenes/StreetKingsDemo.unity` and press Play.
6. Use WASD/arrow keys in the Editor. On a touch device, use the on-screen steering, throttle and brake controls.
7. Use Start Race on the title overlay; use Pause/Restart during gameplay.

The scene generator creates a primitive car, WheelColliders, follow camera, checkpoint race, placeholder city, two waypoint-driven traffic cars, touch controls, HUD and simple title/pause overlays. It is a greybox test scene; replace primitives with production assets before release.

## Current gameplay systems
- WheelCollider rear-wheel-drive prototype, mobile/keyboard input, and low-speed reverse using the brake control or S/down key.
- Race checkpoints, finish-frozen timer, offline cash/best-time save and first-race mission reward.
- Speed/cash/checkpoint/time HUD, title screen, pause/restart and master volume setting.
- Offline garage with three generated car prefabs, purchase/select UI, saved selected-car restoration between sessions, persistent paint customization and first-race mission tracker.
- Two primitive waypoint-following traffic cars are included in the generated demo scene; production traffic models and expanded routes remain outstanding.

## External setup and release blockers
- Garage currently uses generated placeholder cars; production models, upgrades and economy balancing remain outstanding.
- Traffic in the generated scene uses primitive placeholder cars and a short test route; production traffic models and collision tuning remain outstanding.
- Production art, sound, pedestrians, AI opponents and authored mission content are not included.
- Online multiplayer/matchmaking/server validation are not implemented.
- AdMob scripts are placeholders only. The Google Mobile Ads Unity SDK, consent/privacy flow and owner-provided app/ad-unit IDs are required before ads can serve.
- Unity Editor compilation/play testing and Android physical-device QA have not been performed.
- No APK/AAB has been generated. APK build is held until the owner explicitly approves it.
- iOS support is future work.

## Validation
GitHub Actions performs repository-level structural and JSON/source sanity checks. It is not a Unity compiler, gameplay test or Android build. See [Docs/PROJECT_STATUS.md](Docs/PROJECT_STATUS.md) and [Docs/UNITY_SETUP.md](Docs/UNITY_SETUP.md) for the detailed release gate.

Never commit signing keys, passwords, private credentials or production AdMob secrets.

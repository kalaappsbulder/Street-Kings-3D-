# Street Kings 3D — implementation status

Last updated: 2026-12-25

## Implemented in repository

- Unity 2022.3.62f1 project/package scaffold.
- Basic WheelCollider rear-wheel-drive controller with clamped mobile/keyboard inputs and missing-wheel diagnostics.
- Touch hold input state for steering, throttle and brake.
- Smooth third-person follow camera and wheel mesh pose synchronization.
- Ordered trigger checkpoints, elapsed race timing, one-time race completion event, and offline cash/best-time reward integration.
- Runtime placeholder city block generator.
- Local offline cash/race-count/best-time save with invalid-value repair and overflow guards.
- Basic selectable car body paint colors.
- Unity Editor menu tool at **Street Kings > Build Demo Scene** that generates a primitive-based demo scene, player car with WheelColliders, follow camera, checkpoint route, placeholder city and on-screen touch buttons; it also adds the generated scene to Build Settings.
- GitHub Actions repository structure and JSON validation workflow.

## Not yet implemented or verified

- The generated scene has not yet been opened, compiled or play-tested in the Unity Editor.
- Race rewards and timing are wired in code but still need an in-Editor play test.
- Production car models, textures, sound, polished city art, traffic, pedestrians, AI opponents and mission content.
- Complete garage UI, vehicle unlocks, upgrades and balanced economy.
- Online multiplayer service, matchmaking, authoritative server and anti-cheat.
- AdMob SDK, ad units, consent and privacy implementation.
- Unity automated tests, Android device testing and signed Android APK/AAB release artifacts.

## How to create the demo scene

1. Open the repository folder in Unity Hub using Unity 2022.3.62f1.
2. Wait for package import and script compilation to finish.
3. In Unity, select **Street Kings > Build Demo Scene**.
4. Open Assets/Scenes/StreetKingsDemo.unity if it is not already open.
5. Press Play. Use keyboard WASD/arrow controls in the Editor. On a touch device, use the four on-screen buttons.
6. Check Console for errors and test the checkpoint route.

The generated content is a greybox prototype, not finished production art. If Unity reports a compile or runtime issue, fix it before building Android.

## Release gate

Do not mark the project complete until the Unity project opens without errors, the generated scene is play-tested, all advertised systems are implemented, Android builds succeed, and gameplay is tested on supported physical devices. Multiplayer and ads require external service setup. Signing credentials must remain outside the repository.

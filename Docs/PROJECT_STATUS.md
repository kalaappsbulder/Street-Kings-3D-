# Street Kings 3D — implementation status

Last updated: 2026-12-25

## Implemented in repository

- Unity 2022.3.62f1 project/package scaffold.
- Basic WheelCollider rear-wheel-drive controller.
- Touch hold input state for steering, throttle and brake.
- Smooth third-person follow camera.
- Wheel mesh pose synchronization.
- Ordered trigger checkpoints and race completion event.
- Runtime placeholder city block generator.
- Local offline cash/race-count/best-time save.
- Basic selectable car body paint colors.
- GitHub Actions repository structure and JSON validation workflow.
- Unity scene assembly and Android setup instructions.

## Not yet implemented or verified

- A checked-in playable Unity scene and production art/audio assets.
- Fully designed open-world map, traffic, pedestrians, AI opponents and mission content.
- Complete garage UI, vehicle unlocks, upgrades and balanced economy.
- Online multiplayer service, matchmaking, authoritative server and anti-cheat.
- AdMob SDK, ad units, consent and privacy implementation.
- Unity Editor compilation, automated Unity tests and Android device testing.
- Signed Android APK/AAB release artifacts.

## Release gate

Do not mark the project complete until the Unity project opens without errors, a playable scene is assembled, all advertised systems are implemented, Android builds succeed, and gameplay is tested on supported physical devices. Multiplayer and ads also require external service setup. Signing credentials must remain outside the repository.

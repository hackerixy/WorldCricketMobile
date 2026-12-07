# World Cricket Mobile

Unity 3D cricket prototype targeting iOS and Android. This is a starter foundation, not yet a complete Real Cricket-scale game.

## Included
- Runtime-generated 3D practice ground
- Touch/editor batting input and ball physics
- Basic innings score, wickets and overs
- Unity project manifest and iOS build workflow

## Open
Open the repository root in Unity Hub using Unity 2022.3 LTS. Open or create a scene, add `CricketGameBootstrap` to an empty GameObject, and press Play.

## iOS build
The `Build iOS (unsigned)` GitHub Actions workflow requires a macOS runner and Unity license secrets: `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD`. It exports an unsigned Xcode project. IPA packaging/installability depends on the Xcode toolchain; Apple signing is not included.

## Roadmap / not implemented yet
Online multiplayer, international team assets/likenesses, player animation and AI, tournaments, career mode, production stadiums and polished broadcast presentation are future work.

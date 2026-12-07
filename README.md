# World Cricket Mobile

Unity 3D mobile cricket prototype for iOS and Android.

## Current repository contents
- Runtime-generated 3D practice pitch and ground
- Touch/editor batting input, ball physics and basic score HUD
- Innings scoring model with runs, wickets and overs
- International team directory (20 national teams)
- Match format settings (T20, ODI, Test), player profile model and local career-save model
- Basic Unity test source and iOS Xcode export workflow

## Open in Unity
Use Unity 2022.3.62f1. Open the repository root in Unity Hub and press Play in an empty scene; `CricketGameBootstrap` automatically creates the prototype match scene at runtime.

## iOS build
The GitHub Actions workflow exports an unsigned Xcode project using a macOS runner. Configure `UNITY_LICENSE`, `UNITY_EMAIL`, and `UNITY_PASSWORD` repository secrets. The workflow artifact is an Xcode project, not a guaranteed installable IPA. Apple signing is not configured.

## Honest development status
This is an early playable prototype foundation, not a finished commercial cricket game. Real player/stadium art, animation, bowling controls, AI fielding, complete batting/bowling mechanics, commentary, sound, online matchmaking/multiplayer, tournaments, career UI, leaderboards, backend services, device testing and release optimization remain to be implemented. Team names are data only; no official licenses or likeness rights are included.

# World Cricket Mobile

Mobile cricket game in active Unity gameplay development, targeting iOS and Android.

## Current development target
- Unity **2022.3.62f1** project using URP **14.0.12** under `Assets/`, `Packages/` and `ProjectSettings/`.
- Gameplay foundation includes match rules/state, pitch wear and ball physics, batting timing and swipe input, bowling line/length, fielder pursuit, wicketkeeping, running between wickets, boundary scoring, umpire decisions, match scoring, a runtime score HUD, camera director, audio hooks and animator bridges.
- A generated practice scene now offers T20, ODI and Test rules, with bowling AI, swipe batting, pitch bounce, stump dismissals, three AI fielder pursuits, wicketkeeper catches, powerplay fielding restrictions, boundary scoring, umpire decisions, a score HUD, BOWL NEXT BALL and RUN controls, DRIVE/LOFT/ADVANCE/DEFEND shot buttons and CC0 stadium/ball audio.
- The scene loads a free CC0 cricket ground, pavilion and static CC0 batsman, bowler, wicketkeeper, umpire and fielder figures, with CC0 crowd ambience and impact audio. The iOS CI workflow bundles these assets for offline first launch; editor runs can download/cache them.
- Setup and integration notes: [Unity Foundation](Documentation/UNITY_FOUNDATION.md) and [Third-party Asset Licences](Documentation/THIRD_PARTY_ASSETS.md).
- In Unity, run **World Cricket → Build Training Ground Scene** to generate the scene and add it to Build Settings.

## Legacy playable prototype and iOS export
The Godot 4.4.1 project at the repository root (`project.godot`, `scenes/`, `scripts/`) is retained as a legacy prototype. The existing **Build unsigned iOS IPA** workflow exports this Godot project only. Its IPA is not a build of the Unity game.

A separate **Build Unity iOS unsigned IPA** workflow has been added for the Unity project. It requires a valid Unity license file stored as the GitHub Actions secret `UNITY_LICENSE`; run it manually from Actions after configuring that secret.

An unsigned IPA cannot be installed directly on a normal iPhone. It requires signing or a compatible sideloading workflow.

## Honest development status
The Unity gameplay code and generated practice scene are still an engineering foundation, not a finished Real Cricket-scale game. They have not yet been compiled in the Unity Editor or tested on a device. The cricket character models are static poses, not rigged or animated match actors; full-size stadium presentation, fielding/running animations, complete cricket laws, career/tournament screens and online play remain outstanding. The repository still needs an authored Unity match scene, high-quality player/stadium/kit assets, rigged animation clips, production UI, tuned audio content, complete cricket-law adjudication, full fielding/keeper/throwing interactions, tournaments/career/online play, performance profiling and an authenticated Unity iOS build pipeline.

Performance figures in the Unity documentation are targets, not measured results. Do not treat the legacy Godot IPA as a verified Unity build.

## Unity setup
Open the repository in Unity **2022.3.62f1**. Assign the ScriptableObject profiles and scene references described in `Documentation/UNITY_FOUNDATION.md` before entering Play mode.

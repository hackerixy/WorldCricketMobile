# World Cricket Mobile — Unity Foundation

## Engine baseline
The repository currently targets **Unity 2022.3.62f1**. Keep this baseline until the project, render pipeline assets, package manifest and iOS build workflow are migrated and verified together. Do not change the editor version in isolation. A Unity 6 LTS migration should happen on a dedicated branch after compatibility testing.

## iOS build profile
- Platform: iOS
- Scripting backend: IL2CPP
- Architecture: ARM64
- Graphics API: Metal only for release builds
- Orientation: Landscape
- Target frame rate: 60 FPS
- Managed stripping: Medium initially; validate reflection and serialization before High
- Development builds: profiler connection and script debugging only for internal builds

## URP baseline
The project now includes URP **14.0.12** for Unity 2022.3.62f1. The editor scene builder creates a forward renderer and pipeline asset automatically:
- SRP Batcher and dynamic batching enabled
- MSAA 2x, HDR enabled, render scale 0.9
- Main shadow distance 35 m with two cascades
- Two additional per-object lights maximum
- One directional stadium sun; bake static stadium lighting in production
- Runtime quality tier uses reported GPU memory: low (0.78 scale/2x MSAA/18 m shadows), mid (0.9/2x/35 m), high (1.0/4x/50 m)
- Avoid expensive full-screen post-processing on low-end devices
These are initial settings, not device-profiled results.

## Performance budgets
60 FPS means 16.67 ms per frame. Initial profiling targets:
- CPU main thread: 5–8 ms
- GPU: 7–10 ms
- Physics: 1–2 ms
- Gameplay scripts: 1–2 ms
- Texture memory: 200–300 MB initial target
- Total app memory: target under 900 MB on supported devices

These are initial heuristics, not measured device results. Measure on real devices with Xcode Instruments, Unity Profiler and Memory Profiler.

## Free cricket environment integration
- The Unity project installs glTFast 6.7.1 from OpenUPM for Unity 2022.3-compatible runtime glTF loading.
- CricketGroundSceneBootstrapper loads the CC0 Cricket Ground and Pavilion starter scene from bundled Resources first, then persistent cache, then HTTPS fallback.
- Run World Cricket > Build Training Ground Scene in the Unity Editor to generate the training-ground scene and add it to Build Settings.
- The remote starter scene is a compact illustrative club training ground (20 m × 20 m), not an international-scale oval or a production stadium. It is a first real cricket-specific art integration; the full match venue and rigged players remain separate work.
- CricketGltfAssetCache prefers bundled Resources, then uses Application.persistentDataPath cache, and only then downloads from HTTPS (80 MB per-asset limit, 45-second timeout). The Unity iOS workflow downloads the GLBs and CC0 audio before the build, so the generated app loads them offline. The generated scene includes a retry button for the ground download.

## Stadium and crowd rendering
- Near-camera players: skinned meshes, high-quality materials, LOD0/LOD1.
- Distant players and officials: reduced rigs and animation update rates.
- Crowd: GPU-instanced crowd variants nearby; impostors/cards in distant tiers.
- Stadium: static batching and baked lighting.
- Grass: tiled material with detail normal/roughness; avoid thousands of independent grass objects.
- Pitch: layered material plus spatial wear map.
- Use texture atlases and ASTC compression for mobile delivery.
- Profile shader variants and strip unused variants for release.

## Gameplay modules
- MatchRulesProfile and PitchProfile are ScriptableObject data assets.
- MatchManager owns match state, innings score and legal-ball progression.
- CricketBallController owns the active ball Rigidbody simulation, aerodynamic forces and pitch response.
- PitchWearMap tracks localized landing wear.
- ShotBookProfile and BattingController resolve directional shot selection and timing.
- BowlingDeliveryProfile and BowlingController resolve delivery style, line, length, release point and ball movement configuration.
- FieldingUnitProfile and FielderController provide landing-point pursuit, catch attempts and ground-ball collection.
- FieldingFormationProfile and FieldingFormationController provide named positions and powerplay outside-circle limits.
- BattingAIController and BowlingAIController provide configurable single-player opponents using the shared delivery and contact systems.
- CareerProgressionController persists wins, losses, ties, draws, total runs and highest team total using PlayerPrefs, with migration from the previous save key.
- CricketPlayerAnimator exposes common animator parameters for shot timing, bowling, catching and runner movement.
- WicketKeeperProfile and WicketKeeperController provide basic keeper tracking, takes and stumping-opportunity events.
- RunningBetweenWickets coordinates crease-to-crease runs, accelerated runner movement and run-out windows.
- UmpireRulesEngine and DeliveryScoringController provide a first-pass delivery decision and single-result scoring bridge.
- CricketMatchGameplayCoordinator wires delivery start/release, batting contact, fielder reactions, running, keeper events and scoring.
- BoundaryScoringController awards four after a bounce and six on the full.
- MatchHudController provides a runtime score overlay; CricketCameraDirector supplies anchor-based broadcast/action views; CricketAudioController plays CC0 crowd ambience and event-driven bat, bounce, boundary and wicket cues.
- CricketPracticeMatchFlow wires the T20/ODI/Test mode selector, bowl button, batting modifiers, umpire decision, innings transitions and Test declarations into the generated practice scene.
- MatchManager tracks toss choice, innings totals, final-innings chase targets, Test follow-on choice, declarations and a scheduled-overs draw limit.
- MatchSetupController provides menu-facing match start, toss, innings transition and declaration calls.
- DRS, complete MCC-law adjudication, run-out throws and complete stump/crease adjudication, batter replacement/rosters after dismissals, authored animation clips/rigs, final broadcast presentation, networking, and a calibrated Test session/over-rate system remain outstanding.

## Phase 1 setup
1. Create MatchRules_T20, MatchRules_ODI and MatchRules_Test assets from Create > World Cricket > Match Rules.
2. Create Green, HardFlat and DustyDry pitch assets from Create > World Cricket > Physics > Pitch Profile.
3. Add MatchManager to a scene object and assign rules and pitch assets.
4. Add PitchWearMap to the pitch root; configure its local bounds to cover the playable strip.
5. Add CricketBallController and a Rigidbody/SphereCollider to the ball. Assign the pitch collider, profile, wear map and MatchManager.
6. Call InitializeMatch(), then SetTossDecision(tossWinnerTeamIndex, electToBat), then StartFirstInnings().
7. Add DeliveryScoringController to a match object and assign MatchManager. Call Begin() before a delivery; add bat runs/extras and dismissal outcomes as gameplay resolves; call Complete(UmpireDecision) once the ball is dead. A DeadBall decision cancels the delivery without scoring.
8. Add BowlingDeliveryProfile assets from Create > World Cricket > Bowling > Delivery Profile. Put BowlingController on the bowler, assign a release Transform and batter reference, then call Deliver(ball, line, length).
9. Add FieldingUnitProfile assets from Create > World Cricket > Fielding > Unit Profile. Add FielderController to fielders, optionally add a NavMeshAgent and bake a NavMesh. Call ReactToBall(ball) when a ball is struck.
10. Add ShotBookProfile assets, BattingController and BattingInputController to the batter; assign the ball and bat contact point. Swipe/tap input is evaluated against predicted contact time.
11. Add CricketMatchGameplayCoordinator and assign scoring, bowling, batting input, runners, keeper, fielders and ball. Use BeginDelivery(), ReleaseDelivery(), CallRun(), and CompleteDelivery() to drive the delivery lifecycle.
12. Add a trigger collider around the boundary with BoundaryScoringController, and assign DeliveryScoringController. Add MatchHudController to a scene object and assign MatchManager. Add CricketCameraDirector to the gameplay camera and assign view anchors. Add CricketAudioController to an audio object and assign audio sources/clips.
13. Install dependencies through Packages/manifest.json, then run World Cricket > Build Training Ground Scene. The builder creates the URP 14 asset/renderer, match profiles, lighting and integrated practice scene. The generated scene loads bundled CC0 GLBs/audio when available, with HTTPS fallback for the environment.

## Known scope
The repository still contains an older prototype bootstrap and legacy CricketMatch script. They are not yet wired to this new manager. Replace the prototype scene and migrate UI/gameplay flow in a controlled follow-up so there are no two competing match authorities. Edit-mode regression tests have been added for limited-overs chases, no-ball legality, Test follow-on batting order, runner role rotation and run-out decisions. They have not yet been run in the Unity Test Runner. The new gameplay scripts and generated practice scene have not yet been compiled in a Unity Editor or device-tested. Static player meshes are visual-only; batters and fielders move as whole models but do not yet have rigged running/catching animations, and wicketkeeper glove tracking is gameplay-only. Bowling targets, umpire checks, keeper reactions and fielder pursuit are initial gameplay approximations and require scene-scale calibration, animation integration and playtesting. Test match timing currently uses a scheduled legal-ball budget, not a complete over-rate, weather, interval or session stoppage simulation. The existing iOS unsigned workflow is for the legacy Godot project, not this Unity project.

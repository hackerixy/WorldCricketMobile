# Third-party game assets

The Unity project uses the following free asset sources. Keep this file with the project and re-check each source's licence before shipping updates.

## Cricket Ground and Pavilion — 3DAssets.dev

- Asset page: https://3dassets.dev/packs/cricket-ground-and-pavilion
- Runtime starter-scene GLB: https://cdn.3dassets.dev/assets/31359/v1/model.glb
- Pack manifest: https://3dassets.dev/api/v1/packs/cricket-ground-and-pavilion
- Licence: CC0 1.0 Universal; no attribution required.
- Pack contents: 51 static cricket-ground, pavilion, pitch, wicket, bat, ball, kit and practice assets.
- Starter scene facts: approximately 20 m × 20 m footprint; it is an illustrative club training ground, not a regulation full-size international oval.
- The asset is loaded at runtime by CricketGroundSceneBootstrapper through glTFast. It is not bundled in this repository.

## HD Cricket Ground and Pavilion pack — 3DAssets.dev

- Pack page: https://3dassets.dev/packs/cricket-ground-and-pavilion
- Starter-scene GLB: https://cdn.3dassets.dev/assets/31359/v1/model.glb
- Licence: CC0 1.0 Universal; commercial use and redistribution permitted, no attribution required.
- Pack: 51 individually reusable GLBs, 10.8 MB total, 631,484 triangles across the pack. The assembled club-training starter scene is reported at approximately 316k triangles.
- Build integration: the iOS workflow downloads the starter-scene GLB into `Assets/Resources/CricketAssets/hd_club_ground.bytes`, validates its GLB header and declared file length, and Unity loads this bundled resource before attempting a network download. The original supplied `ground.bytes` remains untouched.
- Scope: this is a detailed club training environment with pavilion, scorer balcony, nets, equipment and groundskeeping props; it is not a regulation international stadium or a rigged player pack.

## Cricket Stadium — Mint

- Asset page: https://mint.gg/free-3d-models/cricket-stadium
- Licence stated by publisher: CC0 1.0 Universal.
- Static stadium mesh, approximately 19,700 triangles, 2.8 MB.
- It is a small-scale static model, not a complete regulation-size playable venue. Evaluate scale and mesh/materials before using in a match scene.

## Cricket player figures — Mint

- Batsman: https://mint.gg/free-3d-models/cricket-batsman-character
- General cricket player (used for three fielders): https://mint.gg/free-3d-models/cricket-player-character
- Bowler: https://mint.gg/free-3d-models/cricket-bowler-character
- Wicketkeeper: https://mint.gg/free-3d-models/cricket-wicketkeeper-character
- Umpire: https://mint.gg/free-3d-models/cricket-umpire-character
- Publisher states CC0 1.0 Universal. These downloaded GLBs are static single-pose meshes with no skeleton, skin weights or animation clips. CricketStaticCharacterShowcase loads them as visual scene dressing only; they are not yet connected to gameplay animation.

## Cricket equipment — Mint

- Equipment collection: https://mint.gg/free-3d-models/collection/cricket-equipment
- Publisher states CC0 1.0 Universal. Individual static GLBs are available for the cricket ball, bat, pads, helmet and stumps.

## Stadium and ball audio — SFXMint

All five sounds below are CC0 1.0, commercial-use friendly, no attribution required, and have public direct MP3 URLs:
- Stadium crowd loop (18.9 s): https://sfxmint.com/dl/stadium-crowd-03.mp3
- Stadium cheer (5.7 s): https://sfxmint.com/dl/stadium-crowd-02.mp3
- Stadium applause (9.4 s): https://sfxmint.com/dl/stadium-crowd-05.mp3
- Wooden bat impact (0.55 s): https://sfxmint.com/dl/wooden-baseball-bat-hit-01.mp3 — generic baseball bat contact used as a temporary cricket bat-hit sound.
- Ball bounce (0.95 s): https://sfxmint.com/dl/impact-bounce-09.mp3 — tennis-ball bounce used as a temporary leather-ball bounce sound.

The Unity iOS workflow downloads these into `Assets/Resources/CricketAudio`. `CricketAudioController` plays the ambience loop, bat contact, pitch bounce, boundary cheer and wicket/catch applause. SFXMint notes that the MP3 crowd loop can have a short restart gap; replace it with the WAV loop for a seamless final release. Replace the two generic impact clips with recorded cricket-specific foley before production release.

## Optional rigged bowling animations — Unity Asset Store

- Package: Cricket Bowling Animations Pack — 8 Cricket Bowling Animations.
- Official listing: https://assetstore.unity.com/packages/3d/animations/cricket-bowling-animations-pack-8-cricket-bowling-animations-281523
- Publisher: HK (Hamza Khan); listed free, 11 MB, Unity 2022.3.19 compatible.
- Contents: eight bowling actions (four left-arm and four right-arm, including spin and pace variants), humanoid rig, FBX files and demo scene.
- Licence: Standard Unity Asset Store EULA, not CC0.
- Not bundled automatically: Asset Store downloads require the project owner's Unity account. After importing, use the included rigged bowler instead of the current static Mint bowler and wire its clips to CricketPlayerAnimator. Do not redistribute the raw package files outside the Unity project.

## Asset handling rules

- Do not commit third-party binaries unless the licence and redistribution terms are verified.
- Do not use commercial-game rips, team crests, league marks or branded kits without permission.
- Keep a source URL, licence, import date and any modifications for each third-party asset.
- Profile polygon counts, texture memory, shader compatibility and mobile draw calls before including assets in an iOS release.

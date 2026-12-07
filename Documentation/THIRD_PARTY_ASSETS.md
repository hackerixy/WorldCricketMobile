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

## Cricket Stadium — Mint

- Asset page: https://mint.gg/free-3d-models/cricket-stadium
- Licence stated by publisher: CC0 1.0 Universal.
- Static stadium mesh, approximately 19,700 triangles, 2.8 MB.
- It is a small-scale static model, not a complete regulation-size playable venue. Evaluate scale and mesh/materials before using in a match scene.

## Cricket players and equipment — Mint

- Player collection: https://mint.gg/free-3d-models/collection/cricket-players
- Equipment collection: https://mint.gg/free-3d-models/collection/cricket-equipment
- Publisher states CC0 1.0 Universal. The listed player models are static and have no rig/animation; do not use them as animated match players without rigging and retargeting.

## Asset handling rules

- Do not commit third-party binaries unless the licence and redistribution terms are verified.
- Do not use commercial-game rips, team crests, league marks or branded kits without permission.
- Keep a source URL, licence, import date and any modifications for each third-party asset.
- Profile polygon counts, texture memory, shader compatibility and mobile draw calls before including assets in an iOS release.

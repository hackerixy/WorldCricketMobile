# World Cricket Mobile

Mobile-first 3D cricket prototype built with Godot 4.4.1. The active game project is at the repository root. The earlier Unity prototype under `Assets/` is retained for reference and is no longer used by the iOS build workflow.

## Playable prototype
- Procedurally generated 3D cricket ground, pitch, wickets, batter, bowler and fielders.
- Two-over batting challenge with animated deliveries, timing-based shots, runs, wickets and innings completion.
- Touch-friendly BOWL, HIT and NEW MATCH controls.
- International team directory data is retained in the legacy prototype; team selection, licensed kits and real player assets are not yet integrated.

## iOS build
GitHub Actions installs Godot 4.4.1 and matching export templates on macOS, exports an Xcode project, builds with signing disabled and packages an unsigned IPA artifact. Open **Actions → Build unsigned iOS IPA** and download `WorldCricketMobile-unsigned-IPA` after a successful run.

An unsigned IPA cannot be installed directly on a normal iPhone. It needs signing with an Apple certificate or a compatible sideloading workflow.

## Scope
This is a playable early vertical slice, not a finished Real Cricket-scale game. Online multiplayer/backend, full bowling and fielding AI, player animations/models, team selection, tournaments, career mode, commentary/audio, licensed assets and device QA remain future work.

## Local development
Install Godot 4.4.1 and open this folder as a project. Main scene: `scenes/Main.tscn`.

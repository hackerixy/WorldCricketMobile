# Cricket model bundle integration

The Unity iOS workflow now expects `CricketAssetsBundle.zip` in the repository root.

## Add the supplied bundle

Upload `CricketAssetsBundle.zip` to the root of `hackerixy/WorldCricketMobile` on the `main` branch. Do not extract it in GitHub. The workflow extracts it into `Assets/Resources/CricketAssets` and validates every GLB header and declared file length before running Unity tests and the iOS export.

## Included model resources

| Resource key | Supplied model |
| --- | --- |
| ground | Cricket ground |
| batsman | Batsman character |
| bowler | Bowler character |
| wicketkeeper | Wicketkeeper character |
| umpire | Umpire character |
| player | General player character |
| jersey | Jersey |
| bat | Cricket bat |
| helmet | Helmet |
| gloves | Batting gloves |
| stumps | Stumps |
| pads | Batting pads |
| ball | Cricket ball |

The current runtime scene loader already requests the ground and five character resource keys. The remaining equipment models are bundled as Unity Resources for subsequent scene wiring.

## Licensing note

The three supplied ZIPs did not contain separate license or attribution files. Confirm that the models may be used and redistributed in the game before publishing.

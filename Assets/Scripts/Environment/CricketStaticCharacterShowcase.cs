using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GLTFast;
using UnityEngine;

namespace WorldCricket
{
    [Serializable]
    public sealed class CricketStaticCharacterAsset
    {
        public string displayName;
        [TextArea] public string glbUrl;
        public string resourceKey;
        public string anchorName;
        public Vector3 localPosition;
        public Vector3 localEulerAngles;
        [Min(0.1f)] public float uniformScale = 1f;
    }

    /// <summary>Loads free CC0 posed cricket figures for scene dressing; these source meshes are not rigged.</summary>
    public sealed class CricketStaticCharacterShowcase : MonoBehaviour
    {
        [SerializeField] private Transform characterRoot;
        [SerializeField] private CricketStaticCharacterAsset[] characters =
        {
            new CricketStaticCharacterAsset {
                displayName = "Batsman - static batting pose",
                glbUrl = "https://cdn.mint.gg/owned-artifacts/141880e40c38c195afbdc8359dc620b2e2509c8801a9f5c6efce3d1fd606051a",
                resourceKey = "CricketAssets/batsman",
                anchorName = "Batter Gameplay Root",
                localPosition = Vector3.zero,
                localEulerAngles = new Vector3(0f, 180f, 0f)
            },
            new CricketStaticCharacterAsset {
                displayName = "Bowler - static delivery pose",
                glbUrl = "https://cdn.mint.gg/owned-artifacts/d3f8dbbff7bb5a2b4946d453fedf0881f926d89472c3ec51f0df016fa11de6e5",
                resourceKey = "CricketAssets/bowler",
                anchorName = "Bowler Gameplay Root",
                localPosition = Vector3.zero,
                localEulerAngles = Vector3.zero
            },
            new CricketStaticCharacterAsset {
                displayName = "Wicketkeeper - static ready pose",
                glbUrl = "https://cdn.mint.gg/owned-artifacts/af4f607832bbf9668572be3136e3c1d324d3d9220bd9828a2c9a9af2f379dcdc",
                resourceKey = "CricketAssets/wicketkeeper",
                anchorName = "Wicketkeeper Gameplay Root",
                localPosition = Vector3.zero,
                localEulerAngles = new Vector3(0f, 180f, 0f)
            },
            new CricketStaticCharacterAsset {
                displayName = "Umpire - static standing pose",
                glbUrl = "https://cdn.mint.gg/owned-artifacts/33afbec3b3903ae161ae74dcec450c8b2371a055ce164aee385ffa5256a8f433",
                resourceKey = "CricketAssets/umpire",
                anchorName = "Umpire Rules Reference",
                localPosition = Vector3.zero,
                localEulerAngles = new Vector3(0f, 90f, 0f)
            },
            new CricketStaticCharacterAsset {
                displayName = "Non-Striker - static cricket pose",
                glbUrl = "https://cdn.mint.gg/owned-artifacts/f8f6283957d5f734fdc84ab9ebd9c46961d15e2f64e1cfba06ff6e372af5b0e3",
                resourceKey = "CricketAssets/player",
                anchorName = "NonStriker Gameplay Root",
                localPosition = Vector3.zero,
                localEulerAngles = new Vector3(0f, 180f, 0f)
            },
            new CricketStaticCharacterAsset {
                displayName = "Point Fielder - static cricket pose",
                glbUrl = "https://cdn.mint.gg/owned-artifacts/f8f6283957d5f734fdc84ab9ebd9c46961d15e2f64e1cfba06ff6e372af5b0e3",
                resourceKey = "CricketAssets/player",
                anchorName = "Fielder Point Root",
                localPosition = Vector3.zero,
                localEulerAngles = new Vector3(0f, 180f, 0f)
            },
            new CricketStaticCharacterAsset {
                displayName = "Mid-Off Fielder - static cricket pose",
                glbUrl = "https://cdn.mint.gg/owned-artifacts/f8f6283957d5f734fdc84ab9ebd9c46961d15e2f64e1cfba06ff6e372af5b0e3",
                resourceKey = "CricketAssets/player",
                anchorName = "Fielder MidOff Root",
                localPosition = Vector3.zero,
                localEulerAngles = new Vector3(0f, 180f, 0f)
            },
            new CricketStaticCharacterAsset {
                displayName = "Square-Leg Fielder - static cricket pose",
                glbUrl = "https://cdn.mint.gg/owned-artifacts/f8f6283957d5f734fdc84ab9ebd9c46961d15e2f64e1cfba06ff6e372af5b0e3",
                resourceKey = "CricketAssets/player",
                anchorName = "Fielder SquareLeg Root",
                localPosition = Vector3.zero,
                localEulerAngles = new Vector3(0f, 180f, 0f)
            }
        };

        private readonly List<GltfImport> imports = new List<GltfImport>();
        private bool loading;

        private async void Start()
        {
            await LoadCharactersAsync();
        }

        public async Task LoadCharactersAsync()
        {
            if (loading) return;
            loading = true;
            Transform parent = characterRoot != null ? characterRoot : transform;
            try
            {
                foreach (CricketStaticCharacterAsset character in characters)
                {
                    if (character == null || string.IsNullOrWhiteSpace(character.glbUrl)) continue;
                    GltfImport importer;
                    try
                    {
                        importer = await CricketGltfAssetCache.LoadAsync(character.glbUrl, null, character.resourceKey);
                    }
                    catch (Exception exception)
                    {
                        Debug.LogWarning("Could not load free character asset " + character.displayName +
                            ": " + exception.Message, this);
                        continue;
                    }

                    GameObject holder = new GameObject(character.displayName);
                    Transform targetParent = parent;
                    if (!string.IsNullOrWhiteSpace(character.anchorName))
                    {
                        GameObject anchor = GameObject.Find(character.anchorName);
                        if (anchor != null) targetParent = anchor.transform;
                    }
                    holder.transform.SetParent(targetParent, false);
                    holder.transform.localPosition = character.localPosition;
                    holder.transform.localRotation = Quaternion.Euler(character.localEulerAngles);
                    holder.transform.localScale = Vector3.one * Mathf.Max(0.1f, character.uniformScale);
                    bool instantiated = await importer.InstantiateMainSceneAsync(holder.transform);
                    if (instantiated) imports.Add(importer);
                    else
                    {
                        Destroy(holder);
                        importer.Dispose();
                    }
                }
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
            finally
            {
                loading = false;
            }
        }

        private void OnDestroy()
        {
            foreach (GltfImport importer in imports)
                if (importer != null) importer.Dispose();
            imports.Clear();
        }
    }
}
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
                localPosition = new Vector3(0f, 0f, -2.5f),
                localEulerAngles = new Vector3(0f, 180f, 0f)
            },
            new CricketStaticCharacterAsset {
                displayName = "Bowler - static delivery pose",
                glbUrl = "https://cdn.mint.gg/owned-artifacts/d3f8dbbff7bb5a2b4946d453fedf0881f926d89472c3ec51f0df016fa11de6e5",
                resourceKey = "CricketAssets/bowler",
                localPosition = new Vector3(0f, 0f, 8f),
                localEulerAngles = Vector3.zero
            },
            new CricketStaticCharacterAsset {
                displayName = "Wicketkeeper - static ready pose",
                glbUrl = "https://cdn.mint.gg/owned-artifacts/af4f607832bbf9668572be3136e3c1d324d3d9220bd9828a2c9a9af2f379dcdc",
                resourceKey = "CricketAssets/wicketkeeper",
                localPosition = new Vector3(0f, 0f, -4.2f),
                localEulerAngles = new Vector3(0f, 180f, 0f)
            },
            new CricketStaticCharacterAsset {
                displayName = "Umpire - static standing pose",
                glbUrl = "https://cdn.mint.gg/owned-artifacts/33afbec3b3903ae161ae74dcec450c8b2371a055ce164aee385ffa5256a8f433",
                resourceKey = "CricketAssets/umpire",
                localPosition = new Vector3(2f, 0f, 0f),
                localEulerAngles = new Vector3(0f, 90f, 0f)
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
                    holder.transform.SetParent(parent, false);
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
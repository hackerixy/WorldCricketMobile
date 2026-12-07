using System;
using System.Threading.Tasks;
using GLTFast;
using UnityEngine;

namespace WorldCricket
{
    /// <summary>Loads the CC0 Cricket Ground and Pavilion starter scene at runtime.</summary>
    public sealed class CricketGroundSceneBootstrapper : MonoBehaviour
    {
        public const string DefaultSceneUrl =
            "https://cdn.3dassets.dev/assets/31359/v1/model.glb";

        [SerializeField] private string sceneUrl = DefaultSceneUrl;
        [SerializeField] private Transform sceneRoot;
        [SerializeField] private bool loadOnStart = true;
        [SerializeField] private bool loadOnlyOnce = true;

        private GltfImport activeImport;
        private bool isLoading;
        private bool hasLoaded;

        public event Action<float> ProgressChanged;
        public event Action<bool, string> LoadCompleted;
        public bool IsLoading { get { return isLoading; } }
        public bool HasLoaded { get { return hasLoaded; } }

        private async void Start()
        {
            if (loadOnStart) await LoadGroundAsync();
        }

        public async Task<bool> LoadGroundAsync()
        {
            if (isLoading || (loadOnlyOnce && hasLoaded)) return hasLoaded;
            if (string.IsNullOrWhiteSpace(sceneUrl))
            {
                LoadCompleted?.Invoke(false, "No cricket ground asset URL is configured.");
                return false;
            }

            isLoading = true;
            GltfImport importer = new GltfImport();
            activeImport = importer;
            try
            {
                ProgressChanged?.Invoke(0f);
                bool loaded = await importer.Load(sceneUrl);
                if (!loaded)
                {
                    LoadCompleted?.Invoke(false, "glTFast could not load the cricket ground asset.");
                    return false;
                }

                Transform parent = sceneRoot != null ? sceneRoot : transform;
                bool instantiated = await importer.InstantiateMainSceneAsync(parent);
                if (!instantiated)
                {
                    importer.Dispose();
                    activeImport = null;
                    LoadCompleted?.Invoke(false, "The cricket ground model loaded but could not be instantiated.");
                    return false;
                }

                hasLoaded = true;
                ProgressChanged?.Invoke(1f);
                LoadCompleted?.Invoke(true, "CC0 cricket training ground loaded.");
                return true;
            }
            catch (Exception exception)
            {
                if (importer != null && !hasLoaded)
                {
                    importer.Dispose();
                    if (activeImport == importer) activeImport = null;
                }
                Debug.LogException(exception, this);
                LoadCompleted?.Invoke(false, exception.Message);
                return false;
            }
            finally
            {
                isLoading = false;
            }
        }

        public void SetSceneUrl(string url)
        {
            if (!isLoading && !hasLoaded) sceneUrl = url;
        }

        private void OnDestroy()
        {
            if (activeImport != null)
            {
                activeImport.Dispose();
                activeImport = null;
            }
        }
    }
}
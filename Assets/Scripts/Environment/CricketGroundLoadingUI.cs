using UnityEngine;
using UnityEngine.UI;

namespace WorldCricket
{
    public sealed class CricketGroundLoadingUI : MonoBehaviour
    {
        [SerializeField] private Text statusLabel;
        private CricketGroundSceneBootstrapper loader;

        private void Start()
        {
            loader = FindObjectOfType<CricketGroundSceneBootstrapper>();
            if (loader == null)
            {
                SetStatus("Cricket ground loader is not present in this scene.");
                return;
            }
            loader.LoadCompleted += OnLoadCompleted;
            if (loader.HasLoaded) SetStatus("Training ground ready");
            else SetStatus("Downloading free cricket training ground…");
        }

        private void OnDestroy()
        {
            if (loader != null) loader.LoadCompleted -= OnLoadCompleted;
        }

        private void OnLoadCompleted(bool success, string message)
        {
            SetStatus(success ? "Training ground ready" : "Ground load failed: " + message);
        }

        private void SetStatus(string message)
        {
            if (statusLabel != null) statusLabel.text = message;
        }
    }
}
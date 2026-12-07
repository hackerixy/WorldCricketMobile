using UnityEngine;
using UnityEngine.UI;

namespace WorldCricket
{
    public sealed class CricketGroundLoadingUI : MonoBehaviour
    {
        [SerializeField] private Text statusLabel;
        [SerializeField] private Button retryButton;
        private CricketGroundSceneBootstrapper loader;

        private void Start()
        {
            loader = FindObjectOfType<CricketGroundSceneBootstrapper>();
            if (retryButton != null)
            {
                retryButton.onClick.AddListener(RetryLoad);
                retryButton.gameObject.SetActive(false);
            }
            if (loader == null)
            {
                SetStatus("Cricket ground loader is not present in this scene.");
                return;
            }
            loader.LoadCompleted += OnLoadCompleted;
            loader.ProgressChanged += OnProgressChanged;
            if (loader.HasLoaded) SetStatus("Training ground ready");
            else SetStatus("Downloading free cricket training ground…");
        }

        private void OnDestroy()
        {
            if (loader != null)
            {
                loader.LoadCompleted -= OnLoadCompleted;
                loader.ProgressChanged -= OnProgressChanged;
            }
            if (retryButton != null) retryButton.onClick.RemoveListener(RetryLoad);
        }

        private async void RetryLoad()
        {
            if (retryButton != null) retryButton.gameObject.SetActive(false);
            SetStatus("Retrying cricket ground download…");
            if (loader != null) await loader.LoadGroundAsync();
        }

        private void OnProgressChanged(float progress)
        {
            if (loader != null && !loader.HasLoaded)
                SetStatus("Loading cricket ground… " + Mathf.RoundToInt(progress * 100f) + "%");
        }

        private void OnLoadCompleted(bool success, string message)
        {
            SetStatus(success ? "Training ground ready" : "Ground load failed: " + message);
            if (retryButton != null) retryButton.gameObject.SetActive(!success);
        }

        private void SetStatus(string message)
        {
            if (statusLabel != null) statusLabel.text = message;
        }
    }
}
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace WorldCricket
{
    /// <summary>Sets a measured-device-memory quality tier before loading the training ground.</summary>
    public sealed class MobilePerformanceBootstrap : MonoBehaviour
    {
        [SerializeField] private UniversalRenderPipelineAsset pipelineAsset;
        [SerializeField, Range(30, 120)] private int targetFrameRate = 60;
        [SerializeField] private bool preventDeviceSleep = true;

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
            Application.targetFrameRate = Mathf.Clamp(targetFrameRate, 30, 120);
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            if (preventDeviceSleep) Screen.sleepTimeout = SleepTimeout.NeverSleep;
            ApplyDeviceGraphicsTier();
        }

        private void ApplyDeviceGraphicsTier()
        {
            int graphicsMemoryMb = SystemInfo.graphicsMemorySize;
            if (graphicsMemoryMb <= 0) graphicsMemoryMb = SystemInfo.systemMemorySize / 2;

            float renderScale;
            int msaa;
            float shadowDistance;
            UnityEngine.ShadowResolution shadowResolution;

            if (graphicsMemoryMb <= 2048)
            {
                renderScale = 0.78f;
                msaa = 2;
                shadowDistance = 18f;
                shadowResolution = UnityEngine.ShadowResolution.Low;
            }
            else if (graphicsMemoryMb <= 4096)
            {
                renderScale = 0.9f;
                msaa = 2;
                shadowDistance = 35f;
                shadowResolution = UnityEngine.ShadowResolution.Medium;
            }
            else
            {
                renderScale = 1f;
                msaa = 4;
                shadowDistance = 50f;
                shadowResolution = UnityEngine.ShadowResolution.High;
            }

            QualitySettings.shadowDistance = shadowDistance;
            QualitySettings.shadowResolution = shadowResolution;
            QualitySettings.antiAliasing = msaa;
            if (pipelineAsset != null)
            {
                pipelineAsset.renderScale = renderScale;
                pipelineAsset.msaaSampleCount = msaa;
                pipelineAsset.shadowDistance = shadowDistance;
            }
            Debug.Log("World Cricket graphics tier: " + graphicsMemoryMb +
                " MB GPU memory, render scale " + renderScale + ", MSAA " + msaa + "x.");
        }
    }
}
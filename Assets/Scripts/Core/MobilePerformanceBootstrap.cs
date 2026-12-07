using UnityEngine;

namespace WorldCricket
{
    /// <summary>Sets mobile runtime defaults before loading the training ground.</summary>
    public sealed class MobilePerformanceBootstrap : MonoBehaviour
    {
        [SerializeField, Range(30, 120)] private int targetFrameRate = 60;
        [SerializeField] private bool preventDeviceSleep = true;

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = 2;
            QualitySettings.shadowDistance = 35f;
            QualitySettings.shadowResolution = ShadowResolution.Medium;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
            Application.targetFrameRate = Mathf.Clamp(targetFrameRate, 30, 120);
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            if (preventDeviceSleep) Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
    }
}
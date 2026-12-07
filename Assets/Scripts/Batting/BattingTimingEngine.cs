using UnityEngine;

namespace WorldCricket
{
    public enum TimingQuality { Early, Good, Perfect, Late }

    public struct TimingResult
    {
        public TimingQuality quality;
        public float powerMultiplier;
        public float confidenceChange;
        public float signedErrorSeconds;
    }

    /// <summary>Pure timing evaluator. Negative error means early; positive means late.</summary>
    public static class BattingTimingEngine
    {
        public static TimingResult Evaluate(
            float signedErrorSeconds,
            float perfectWindowSeconds = 0.025f,
            float goodWindowSeconds = 0.085f)
        {
            float error = Mathf.Abs(signedErrorSeconds);
            TimingResult result = new TimingResult { signedErrorSeconds = signedErrorSeconds };

            if (error <= perfectWindowSeconds)
            {
                result.quality = TimingQuality.Perfect;
                result.powerMultiplier = 1.15f;
                result.confidenceChange = 7f;
            }
            else if (error <= goodWindowSeconds)
            {
                result.quality = TimingQuality.Good;
                result.powerMultiplier = 0.9f;
                result.confidenceChange = 3f;
            }
            else
            {
                result.quality = signedErrorSeconds < 0f ? TimingQuality.Early : TimingQuality.Late;
                result.powerMultiplier = 0.45f;
                result.confidenceChange = -5f;
            }

            return result;
        }
    }
}
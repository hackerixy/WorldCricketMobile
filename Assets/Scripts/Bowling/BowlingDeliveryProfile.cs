using UnityEngine;

namespace WorldCricket
{
    public enum BowlingStyle { Fast, FastMedium, Medium, OffSpin, LegSpin }
    public enum BowlingLine { OffStump, MiddleStump, LegStump, WideOff, WideLeg }
    public enum BowlingLength { Yorker, Full, Good, Short, Bouncer }

    /// <summary>Per-bowler delivery tuning. Values are gameplay controls, not measured player data.</summary>
    [CreateAssetMenu(fileName = "BowlingDeliveryProfile", menuName = "World Cricket/Bowling/Delivery Profile")]
    public sealed class BowlingDeliveryProfile : ScriptableObject
    {
        [Header("Bowler")]
        public BowlingStyle style = BowlingStyle.FastMedium;
        [Range(40f, 160f)] public float baseSpeedKmh = 132f;
        [Range(0f, 1f)] public float accuracy = 0.8f;
        [Range(0f, 1f)] public float stamina = 1f;

        [Header("Movement")]
        public SwingMode swing = SwingMode.None;
        [Range(0f, 1f)] public float swingAmount = 0.2f;
        public SpinDelivery spin = SpinDelivery.None;
        [Range(0f, 4000f)] public float spinRpm = 1800f;
        [Range(0f, 1f)] public float spinAmount = 0.6f;

        [Header("Release")]
        [Range(-0.3f, 0.3f)] public float releaseLateralOffset = 0f;
        [Range(0.5f, 2.5f)] public float releaseHeight = 1.9f;
        [Range(0f, 1f)] public float effort = 0.85f;

        public float GetEffectiveSpeed()
        {
            float styleFactor = style == BowlingStyle.Fast ? 1f :
                style == BowlingStyle.FastMedium ? 0.96f :
                style == BowlingStyle.Medium ? 0.88f : 0.72f;
            return baseSpeedKmh * styleFactor *
                   Mathf.Lerp(0.78f, 1f, Mathf.Clamp01(stamina)) *
                   Mathf.Lerp(0.72f, 1f, Mathf.Clamp01(effort));
        }
    }
}
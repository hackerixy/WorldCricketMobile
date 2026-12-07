using System;
using UnityEngine;

namespace WorldCricket
{
    public sealed class BattingController : MonoBehaviour
    {
        [Header("Loadout")]
        [SerializeField] private ShotBookProfile shotBook;

        [Header("Timing Windows")]
        [SerializeField, Range(0.005f, 0.08f)] private float perfectWindow = 0.025f;
        [SerializeField, Range(0.03f, 0.2f)] private float goodWindow = 0.085f;

        [Header("Batsman Confidence")]
        [SerializeField, Range(0f, 100f)] private float confidence = 50f;
        [SerializeField, Range(0f, 100f)] private float startingConfidence = 50f;

        [Header("Modifier Tuning")]
        [SerializeField, Range(0f, 75f)] private float loftedAngleBonus = 28f;
        [SerializeField, Range(0f, 1f)] private float groundedAngleMultiplier = 0.35f;
        [SerializeField, Range(0f, 1f)] private float defensivePowerMultiplier = 0.35f;
        [SerializeField, Range(0f, 2f)] private float advancePowerMultiplier = 1.12f;

        public event Action<ShotZone, TimingResult> ShotPlayed;
        public event Action<float> ConfidenceChanged;

        public float Confidence { get { return confidence; } }

        private void Start()
        {
            confidence = Mathf.Clamp(startingConfidence, 0f, 100f);
        }

        /// <summary>
        /// Aim is a 2D directional input: x is left/right, y is forward/back.
        /// timingErrorSeconds is actual swing time minus predicted contact time.
        /// </summary>
        public bool TryPlayShot(
            Vector2 aim,
            BattingModifier modifier,
            float timingErrorSeconds,
            CricketBallController ball)
        {
            if (shotBook == null || ball == null || aim.sqrMagnitude < 0.01f)
                return false;

            ShotZone zone = ResolveZone(aim);
            ShotDefinition shot = shotBook.GetShot(zone);
            if (shot == null || confidence < shot.minimumConfidence)
                return false;

            TimingResult timing = BattingTimingEngine.Evaluate(
                timingErrorSeconds, perfectWindow, goodWindow);

            float loft = shot.loftAngle;
            float speed = shot.exitSpeedMetresPerSecond *
                          shot.timingPowerMultiplier *
                          timing.powerMultiplier;

            switch (modifier)
            {
                case BattingModifier.Grounded:
                    loft *= groundedAngleMultiplier;
                    break;
                case BattingModifier.Lofted:
                    loft += loftedAngleBonus;
                    speed *= 0.94f;
                    break;
                case BattingModifier.Advance:
                    speed *= advancePowerMultiplier;
                    break;
                case BattingModifier.Defensive:
                    speed *= defensivePowerMultiplier;
                    loft = 2f;
                    break;
            }

            Vector3 worldDirection = transform.forward * aim.y + transform.right * aim.x;
            ball.ApplyBatImpact(worldDirection, speed, loft);

            confidence = Mathf.Clamp(
                confidence + timing.confidenceChange - shot.confidenceCost, 0f, 100f);
            ConfidenceChanged?.Invoke(confidence);
            ShotPlayed?.Invoke(zone, timing);
            return true;
        }

        public void ResetConfidence()
        {
            confidence = Mathf.Clamp(startingConfidence, 0f, 100f);
            ConfidenceChanged?.Invoke(confidence);
        }

        private static ShotZone ResolveZone(Vector2 aim)
        {
            // Twelve equal sectors around the batsman; forward is positive Y.
            float angle = Mathf.Atan2(aim.x, aim.y) * Mathf.Rad2Deg;
            if (angle < 0f) angle += 360f;
            int sector = Mathf.RoundToInt(angle / 30f) % 12;
            return (ShotZone)sector;
        }
    }
}
using System;
using UnityEngine;

namespace WorldCricket
{
    /// <summary>
    /// Resolves a bowler's chosen line and length into a physical release.
    /// The target is the intended first-bounce point in world space.
    /// </summary>
    public sealed class BowlingController : MonoBehaviour
    {
        [SerializeField] private BowlingDeliveryProfile profile;
        [SerializeField] private Transform releasePoint;
        [SerializeField] private Transform batterReference;
        [SerializeField, Range(0f, 0.5f)] private float accuracySpreadMetres = 0.18f;
        [SerializeField, Range(0f, 1f)] private float lengthVariation = 0.08f;
        [SerializeField, Range(0.25f, 1f)] private float pitchLengthScale = 1f;

        public event Action<BowlingLine, BowlingLength, float> DeliveryReleased;

        public BowlingDeliveryProfile Profile { get { return profile; } }

        public void SetBatterReference(Transform batter)
        {
            if (batter != null) batterReference = batter;
        }

        public bool Deliver(
            CricketBallController ball,
            BowlingLine line,
            BowlingLength length,
            float skillInput = 1f)
        {
            if (ball == null || profile == null || releasePoint == null || batterReference == null)
                return false;

            Vector3 releaseOrigin = releasePoint.position + transform.right * profile.releaseLateralOffset;
            releaseOrigin.y = profile.releaseHeight;
            Vector3 target = ResolveTarget(line, length);
            float accuracyFactor = Mathf.Clamp01(profile.accuracy * Mathf.Clamp01(skillInput));
            float spread = accuracySpreadMetres * (1f - accuracyFactor);
            target += transform.right * UnityEngine.Random.Range(-spread, spread);
            target += transform.forward * UnityEngine.Random.Range(-spread, spread);
            target += transform.forward * UnityEngine.Random.Range(-lengthVariation, lengthVariation);

            Vector3 direction = (target - releaseOrigin).normalized;
            if (direction.sqrMagnitude < 0.001f) return false;

            ball.ConfigureBowling(profile.swing, profile.swingAmount, profile.spin,
                profile.spinRpm, profile.spinAmount);
            ball.Launch(releaseOrigin, direction, profile.GetEffectiveSpeed());
            DeliveryReleased?.Invoke(line, length, profile.GetEffectiveSpeed());
            return true;
        }

        private Vector3 ResolveTarget(BowlingLine line, BowlingLength length)
        {
            Vector3 target = batterReference.position;
            float lateral = line == BowlingLine.OffStump ? -0.11f :
                line == BowlingLine.MiddleStump ? 0f :
                line == BowlingLine.LegStump ? 0.11f :
                line == BowlingLine.WideOff ? -1.25f : 1.25f;

            float distance = (length == BowlingLength.Yorker ? 0.45f :
                length == BowlingLength.Full ? 1.65f :
                length == BowlingLength.Good ? 4.8f :
                length == BowlingLength.Short ? 7.2f : 8.4f) * pitchLengthScale;

            Vector3 towardBowler = -transform.forward;
            target += transform.right * lateral;
            target += towardBowler * distance;
            target.y = 0.04f;
            return target;
        }

        private void OnDrawGizmosSelected()
        {
            if (releasePoint != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(releasePoint.position, 0.06f);
            }
            if (batterReference != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(batterReference.position, 0.12f);
            }
        }
    }
}
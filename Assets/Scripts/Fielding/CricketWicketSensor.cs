using System;
using UnityEngine;

namespace WorldCricket
{
    [RequireComponent(typeof(Collider))]
    public sealed class CricketWicketSensor : MonoBehaviour
    {
        [SerializeField] private DeliveryScoringController scoring;
        public event Action<WicketKind> WicketHit;

        private void OnCollisionEnter(Collision collision)
        {
            CricketBallController ball = collision.collider.GetComponentInParent<CricketBallController>();
            if (ball == null || scoring == null) return;
            WicketKind dismissal = ball.WasHitByBat ? WicketKind.HitWicket : WicketKind.Bowled;
            if (scoring.SetWicket(dismissal))
            {
                ball.Stop();
                WicketHit?.Invoke(dismissal);
            }
        }
    }
}
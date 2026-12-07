using System;
using UnityEngine;

namespace WorldCricket
{
    [RequireComponent(typeof(Collider))]
    public sealed class CricketWicketSensor : MonoBehaviour
    {
        [SerializeField] private DeliveryScoringController scoring;
        [SerializeField] private CricketAudioController audioController;
        [SerializeField] private RunningBetweenWickets running;
        public event Action<WicketKind> WicketHit;

        private void OnCollisionEnter(Collision collision)
        {
            CricketBallController ball = collision.collider.GetComponentInParent<CricketBallController>();
            if (ball == null || scoring == null) return;

            if (running != null && running.State == RunningState.Running)
            {
                running.AttemptRunOut(running.CurrentStriker, true);
                running.AttemptRunOut(running.CurrentNonStriker, true);
                ball.Stop();
                if (running.State == RunningState.RunOut)
                {
                    scoring.SetWicket(WicketKind.RunOut);
                    if (audioController != null) audioController.PlayWicket();
                    WicketHit?.Invoke(WicketKind.RunOut);
                }
                return;
            }

            WicketKind dismissal = ball.WasHitByBat ? WicketKind.HitWicket : WicketKind.Bowled;
            if (scoring.SetWicket(dismissal))
            {
                ball.Stop();
                if (audioController != null) audioController.PlayWicket();
                WicketHit?.Invoke(dismissal);
            }
        }
    }
}
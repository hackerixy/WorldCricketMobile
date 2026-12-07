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
        [SerializeField] private bool isStrikerEnd = true;
        public event Action<WicketKind> WicketHit;

        private void OnCollisionEnter(Collision collision)
        {
            CricketBallController ball = collision.collider.GetComponentInParent<CricketBallController>();
            if (ball == null || scoring == null) return;

            if (running != null && running.State == RunningState.Running)
            {
                Transform runnerAtThisEnd = isStrikerEnd ?
                    running.CurrentNonStriker : running.CurrentStriker;
                running.AttemptRunOut(runnerAtThisEnd, true);
                ball.Stop();
                if (running.State == RunningState.RunOut)
                {
                    scoring.SetWicket(WicketKind.RunOut);
                    WicketHit?.Invoke(WicketKind.RunOut);
                }
                return;
            }

            if (!isStrikerEnd && running != null)
            {
                ball.Stop();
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
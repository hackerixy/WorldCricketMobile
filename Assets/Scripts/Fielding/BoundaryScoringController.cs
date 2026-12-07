using System;
using UnityEngine;

namespace WorldCricket
{
    /// <summary>Scores a single boundary trigger: four after a bounce, six on the full.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class BoundaryScoringController : MonoBehaviour
    {
        [SerializeField] private DeliveryScoringController scoring;
        public event Action<int> BoundaryAwarded;

        private void Awake()
        {
            Collider boundary = GetComponent<Collider>();
            boundary.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            CricketBallController ball = other.GetComponentInParent<CricketBallController>();
            if (ball == null || scoring == null || !ball.TryRegisterBoundary()) return;

            int runs = ball.WasHitByBat && !ball.HasBouncedSinceBatImpact ? 6 : 4;
            bool scored = ball.WasHitByBat ? scoring.AddBatRuns(runs) : scoring.AddExtras(runs);
            if (scored)
            {
                ball.Stop();
                BoundaryAwarded?.Invoke(runs);
            }
        }
    }
}
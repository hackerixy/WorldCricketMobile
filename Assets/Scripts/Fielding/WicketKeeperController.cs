using System;
using UnityEngine;

namespace WorldCricket
{
    /// <summary>Keeper reaction, take and stumping window. Animation and stump colliders are scene-driven.</summary>
    public sealed class WicketKeeperController : MonoBehaviour
    {
        [SerializeField] private WicketKeeperProfile profile;
        [SerializeField] private Transform gloves;
        [SerializeField] private Transform stumps;
        [SerializeField] private float lateralTrackingSpeed = 7f;
        [SerializeField] private float verticalTrackingSpeed = 5f;

        public event Action<CricketBallController> BallTaken;
        public event Action<CricketBallController> StumpingOpportunity;

        private CricketBallController trackedBall;
        private bool resolved;
        private bool stumpingOpportunityRaised;

        public void TrackDelivery(CricketBallController ball)
        {
            trackedBall = ball;
            resolved = false;
            stumpingOpportunityRaised = false;
        }

        private void LateUpdate()
        {
            if (trackedBall == null || profile == null || trackedBall.Body == null || resolved) return;
            Vector3 ballPos = trackedBall.Body.position;
            Vector3 target = gloves != null ? gloves.position : transform.position;
            Vector3 desired = new Vector3(ballPos.x, Mathf.Clamp(ballPos.y, 0.4f, profile.takeHeight), target.z);
            Vector3 next = Vector3.MoveTowards(target, desired,
                Mathf.Max(lateralTrackingSpeed, verticalTrackingSpeed) * Time.deltaTime);
            if (gloves != null) gloves.position = next;

            float reach = profile.reactionRadius * (1f + profile.gloveReachBonus);
            float distance = Vector3.Distance(next, ballPos);
            if (distance <= profile.collectionRadius && ballPos.y <= profile.takeHeight &&
                trackedBall.SpeedKmh / 3.6f <= 38f)
            {
                resolved = true;
                if (UnityEngine.Random.value <= profile.catchingSkill)
                {
                    trackedBall.Stop();
                    BallTaken?.Invoke(trackedBall);
                }
                return;
            }

            if (!stumpingOpportunityRaised && stumps != null &&
                Vector3.Distance(stumps.position, ballPos) <= reach &&
                ballPos.y <= profile.takeHeight && trackedBall.SpeedKmh / 3.6f <= 12f)
            {
                stumpingOpportunityRaised = true;
                StumpingOpportunity?.Invoke(trackedBall);
            }
        }

        public void ResetKeeper()
        {
            trackedBall = null;
            resolved = false;
            stumpingOpportunityRaised = false;
        }
    }
}
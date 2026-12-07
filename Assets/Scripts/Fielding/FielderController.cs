using System;
using UnityEngine;
using UnityEngine.AI;

namespace WorldCricket
{
    /// <summary>Moves a fielder toward a predicted landing point and resolves a catch attempt.</summary>
    public sealed class FielderController : MonoBehaviour
    {
        [SerializeField] private FieldingUnitProfile profile;
        [SerializeField] private CricketPlayerAnimator playerAnimator;
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private bool useNavMesh = true;
        [SerializeField] private float groundHeight;
        [SerializeField] private float predictionHorizon = 8f;
        [SerializeField] private float predictionStep = 0.05f;

        public event Action<FielderController, CricketBallController> CatchCompleted;
        public event Action<FielderController, CricketBallController> BallCollected;

        private CricketBallController trackedBall;
        private Vector3 destination;
        private bool pursuing;
        private bool catchAttempted;
        private bool agentConfigured;
        private Vector3 previousPosition;

        private void Awake()
        {
            if (agent == null) agent = GetComponent<NavMeshAgent>();
            ConfigureAgent();
            previousPosition = transform.position;
        }

        public void ReactToBall(CricketBallController ball)
        {
            if (ball == null || ball.Body == null || profile == null) return;
            ConfigureAgent();
            catchAttempted = false;
            trackedBall = ball;
            destination = PredictLandingPoint(ball.Body.position, ball.Body.velocity);
            pursuing = true;

            if (useNavMesh && agent != null && agent.enabled && agent.isOnNavMesh)
                agent.SetDestination(destination);
        }

        private void Update()
        {
            ConfigureAgent();
            if (!pursuing || trackedBall == null || profile == null)
            {
                if (playerAnimator != null) playerAnimator.SetMovementSpeed(0f);
                previousPosition = transform.position;
                return;
            }
            if (trackedBall.Body == null) { ResetPursuit(); return; }

            if (!(useNavMesh && agent != null && agent.enabled && agent.isOnNavMesh))
            {
                Vector3 flatTarget = new Vector3(destination.x, transform.position.y, destination.z);
                transform.position = Vector3.MoveTowards(
                    transform.position, flatTarget, profile.runSpeed * Time.deltaTime);
            }

            float movementSpeed = Time.deltaTime > 0f ?
                Vector3.Distance(transform.position, previousPosition) / Time.deltaTime : 0f;
            if (playerAnimator != null) playerAnimator.SetMovementSpeed(movementSpeed);
            previousPosition = transform.position;

            Vector3 ballPosition = trackedBall.Body.position;
            float distance = Vector3.Distance(transform.position, ballPosition);
            float ballSpeed = trackedBall.SpeedKmh / 3.6f;

            if (ballPosition.y <= groundHeight + profile.pickupRadius &&
                distance <= profile.pickupRadius)
            {
                trackedBall.Stop();
                BallCollected?.Invoke(this, trackedBall);
                ResetPursuit();
                return;
            }

            if (!catchAttempted && distance <= profile.catchRadius &&
                ballPosition.y > groundHeight + 0.15f &&
                ballSpeed <= profile.maximumCatchSpeed)
            {
                catchAttempted = true;
                if (UnityEngine.Random.value <= profile.catchingSkill)
                {
                    trackedBall.Stop();
                    if (playerAnimator != null) playerAnimator.PlayCatch();
                    CatchCompleted?.Invoke(this, trackedBall);
                    ResetPursuit();
                }
            }
        }

        private void ConfigureAgent()
        {
            if (agentConfigured || agent == null || profile == null) return;
            agent.speed = profile.runSpeed;
            agent.acceleration = profile.acceleration;
            agent.stoppingDistance = profile.stoppingDistance;
            agentConfigured = true;
        }

        public void ResetPursuit()
        {
            pursuing = false;
            trackedBall = null;
            if (agent != null && agent.enabled && agent.isOnNavMesh) agent.ResetPath();
        }

        private Vector3 PredictLandingPoint(Vector3 position, Vector3 velocity)
        {
            Vector3 gravity = Physics.gravity;
            float step = Mathf.Max(0.01f, predictionStep);
            float elapsed = 0f;
            Vector3 point = position;

            while (elapsed < predictionHorizon)
            {
                point += velocity * step + 0.5f * gravity * step * step;
                velocity += gravity * step;
                elapsed += step;
                if (point.y <= groundHeight)
                {
                    point.y = groundHeight;
                    break;
                }
            }
            return point;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(destination, 0.25f);
        }
    }
}
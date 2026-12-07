using UnityEngine;

namespace WorldCricket
{
    public enum CricketCameraMode { Broadcast, Bowler, Batter, BallFlight, Fielding }

    /// <summary>Anchor-driven broadcast camera with smooth ball-flight tracking.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CricketCameraDirector : MonoBehaviour
    {
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private Transform broadcastAnchor;
        [SerializeField] private Transform bowlerAnchor;
        [SerializeField] private Transform batterAnchor;
        [SerializeField] private Transform fieldingAnchor;
        [SerializeField] private Transform lookTarget;
        [SerializeField] private CricketBallController ball;
        [SerializeField, Min(0.01f)] private float positionDamping = 5f;
        [SerializeField, Min(0.01f)] private float rotationDamping = 7f;
        [SerializeField, Range(35f, 80f)] private float broadcastFov = 48f;
        [SerializeField, Range(35f, 80f)] private float actionFov = 58f;

        public CricketCameraMode Mode { get; private set; } = CricketCameraMode.Broadcast;

        private void Awake()
        {
            if (controlledCamera == null) controlledCamera = GetComponent<Camera>();
        }

        public void SetBatterAnchor(Transform anchor)
        {
            if (anchor != null) batterAnchor = anchor;
        }

        public void SetMode(CricketCameraMode mode)
        {
            Mode = mode;
            if (controlledCamera != null)
                controlledCamera.fieldOfView = mode == CricketCameraMode.Broadcast ? broadcastFov : actionFov;
        }

        private void LateUpdate()
        {
            Transform anchor = GetAnchor();
            Vector3 desiredPosition;
            Vector3 focus;

            if (Mode == CricketCameraMode.BallFlight && ball != null)
            {
                focus = ball.transform.position;
                Vector3 flightDirection = ball.Velocity.sqrMagnitude > 0.01f ?
                    ball.Velocity.normalized : transform.forward;
                desiredPosition = focus - flightDirection * 7f + Vector3.up * 3.5f;
            }
            else
            {
                if (anchor == null) return;
                desiredPosition = anchor.position;
                focus = lookTarget != null ? lookTarget.position :
                    (ball != null ? ball.transform.position : anchor.position + anchor.forward * 10f);
            }

            transform.position = Vector3.Lerp(transform.position, desiredPosition,
                1f - Mathf.Exp(-positionDamping * Time.deltaTime));
            Vector3 direction = focus - transform.position;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
                    1f - Mathf.Exp(-rotationDamping * Time.deltaTime));
            }
        }

        private Transform GetAnchor()
        {
            switch (Mode)
            {
                case CricketCameraMode.Bowler: return bowlerAnchor;
                case CricketCameraMode.Batter: return batterAnchor;
                case CricketCameraMode.Fielding: return fieldingAnchor;
                default: return broadcastAnchor;
            }
        }
    }
}
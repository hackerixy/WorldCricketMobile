using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace WorldCricket
{
    /// <summary>Mobile swipe/tap input with predicted bat-contact timing.</summary>
    public sealed class BattingInputController : MonoBehaviour
    {
        [SerializeField] private BattingController batting;
        [SerializeField] private CricketBallController incomingBall;
        [SerializeField] private Transform contactPoint;
        [SerializeField, Min(0.05f)] private float contactRadius = 0.7f;
        [SerializeField, Range(0.05f, 0.5f)] private float maximumPredictionSeconds = 0.3f;
        [SerializeField, Range(0f, 100f)] private float swipeDeadZonePixels = 35f;
        [SerializeField] private BattingModifier selectedModifier = BattingModifier.Grounded;
        [SerializeField] private bool enableTouchInput = true;
        [SerializeField] private bool enableMouseInEditor = true;

        private Vector2 touchStart;
        private bool trackingTouch;
        private bool shotResolved;
        private bool mouseStartedOverUI;

        public event Action ShotContact;

        public void SetIncomingBall(CricketBallController ball)
        {
            incomingBall = ball;
            shotResolved = false;
        }

        public void SetContactPoint(Transform point)
        {
            contactPoint = point;
        }

        public void SetModifier(BattingModifier modifier)
        {
            selectedModifier = modifier;
        }

        public bool PlayShot(Vector2 aim, BattingModifier modifier)
        {
            if (shotResolved || batting == null || incomingBall == null ||
                incomingBall.Body == null || contactPoint == null) return false;

            Vector3 relativePosition = incomingBall.Body.position - contactPoint.position;
            Vector3 velocity = incomingBall.Body.velocity;
            float speedSquared = velocity.sqrMagnitude;
            if (speedSquared < 0.01f) return false;

            float timeToClosest = -Vector3.Dot(relativePosition, velocity) / speedSquared;
            if (timeToClosest > maximumPredictionSeconds || timeToClosest < -0.12f)
                return false;

            Vector3 closestOffset = relativePosition + velocity * timeToClosest;
            if (closestOffset.magnitude > contactRadius) return false;

            // Negative means the input arrived before predicted contact; positive means late.
            float timingError = -timeToClosest;
            shotResolved = batting.TryPlayShot(aim, modifier, timingError, incomingBall);
            if (shotResolved) ShotContact?.Invoke();
            return shotResolved;
        }

        private void Update()
        {
            if (!enableTouchInput) return;

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    if (EventSystem.current != null &&
                        EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    {
                        trackingTouch = false;
                        return;
                    }
                    touchStart = touch.position;
                    trackingTouch = true;
                }
                else if (touch.phase == TouchPhase.Ended && trackingTouch)
                {
                    Vector2 swipe = touch.position - touchStart;
                    trackingTouch = false;
                    if (swipe.magnitude < swipeDeadZonePixels) swipe = Vector2.up;
                    Vector2 aim = new Vector2(swipe.x, swipe.y).normalized;
                    PlayShot(aim, selectedModifier);
                }
                else if (touch.phase == TouchPhase.Canceled)
                {
                    trackingTouch = false;
                }
            }

#if UNITY_EDITOR
            if (enableMouseInEditor)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    mouseStartedOverUI = EventSystem.current != null &&
                                         EventSystem.current.IsPointerOverGameObject();
                    if (!mouseStartedOverUI) touchStart = Input.mousePosition;
                }
                if (Input.GetMouseButtonUp(0))
                {
                    bool releasedOverUI = EventSystem.current != null &&
                                          EventSystem.current.IsPointerOverGameObject();
                    if (!mouseStartedOverUI && !releasedOverUI)
                    {
                        Vector2 swipe = (Vector2)Input.mousePosition - touchStart;
                        if (swipe.magnitude < swipeDeadZonePixels) swipe = Vector2.up;
                        PlayShot(swipe.normalized, selectedModifier);
                    }
                    mouseStartedOverUI = false;
                }
            }
#endif
        }
    }
}
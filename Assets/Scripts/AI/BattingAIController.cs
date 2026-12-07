using UnityEngine;

namespace WorldCricket
{
    /// <summary>Single-player batting decision maker using the same contact/timing engine as human batting.</summary>
    public sealed class BattingAIController : MonoBehaviour
    {
        [SerializeField] private BattingAIProfile profile;
        [SerializeField] private BattingController batting;
        [SerializeField] private CricketBallController incomingBall;
        [SerializeField] private Transform contactPoint;

        private bool attemptedThisDelivery;

        public void ArmDelivery(CricketBallController ball)
        {
            incomingBall = ball;
            attemptedThisDelivery = false;
        }

        private void Update()
        {
            if (attemptedThisDelivery || profile == null || batting == null ||
                incomingBall == null || incomingBall.Body == null || contactPoint == null)
                return;

            Vector3 relative = incomingBall.Body.position - contactPoint.position;
            Vector3 velocity = incomingBall.Body.velocity;
            float speedSquared = velocity.sqrMagnitude;
            if (speedSquared < 0.01f) return;

            float timeToContact = -Vector3.Dot(relative, velocity) / speedSquared;
            float reactionWindow = profile.reactionWindow *
                Mathf.Lerp(0.5f, 1.25f, profile.reactionSkill);
            if (timeToContact < 0f || timeToContact > reactionWindow) return;
            Vector3 closest = relative + velocity * timeToContact;
            if (closest.magnitude > profile.contactRadius) return;

            attemptedThisDelivery = true;
            if (Random.value > profile.reactionSkill) return;
            Vector2 aim = ChooseAim();
            BattingModifier modifier = ChooseModifier();
            float timingError = -timeToContact;
            batting.TryPlayShot(aim, modifier, timingError, incomingBall);
        }

        private Vector2 ChooseAim()
        {
            float angle = Random.Range(-150f, 150f) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
            direction += Random.insideUnitCircle * profile.aimError;
            return direction.sqrMagnitude < 0.01f ? Vector2.up : direction.normalized;
        }

        private BattingModifier ChooseModifier()
        {
            float roll = Random.value;
            if (roll < profile.loftPreference * profile.aggression)
                return BattingModifier.Lofted;
            if (roll < profile.loftPreference * profile.aggression +
                       profile.advancePreference * profile.aggression)
                return BattingModifier.Advance;
            if (roll > 0.92f - profile.aggression * 0.2f)
                return BattingModifier.Defensive;
            return BattingModifier.Grounded;
        }
    }
}
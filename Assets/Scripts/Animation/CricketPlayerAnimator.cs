using UnityEngine;

namespace WorldCricket
{
    /// <summary>Animator parameter bridge; assign matching parameters/triggers in authored player controllers.</summary>
    public sealed class CricketPlayerAnimator : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string shotTrigger = "Shot";
        [SerializeField] private string bowlTrigger = "Bowl";
        [SerializeField] private string catchTrigger = "Catch";
        [SerializeField] private string wicketTrigger = "Wicket";
        [SerializeField] private string shotZoneParameter = "ShotZone";
        [SerializeField] private string timingParameter = "Timing";
        [SerializeField] private string movementParameter = "MoveSpeed";
        [SerializeField] private string deliverySpeedParameter = "DeliverySpeed";

        private void Awake()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        public void PlayShot(ShotZone zone, TimingResult timing)
        {
            Animator target = ResolveAnimator();
            if (target == null) return;
            target.SetInteger(Animator.StringToHash(shotZoneParameter), (int)zone);
            target.SetInteger(Animator.StringToHash(timingParameter), (int)timing.quality);
            Trigger(shotTrigger);
        }

        public void PlayBowl(float speedKmh)
        {
            Animator target = ResolveAnimator();
            if (target == null) return;
            target.SetFloat(Animator.StringToHash(deliverySpeedParameter), speedKmh);
            Trigger(bowlTrigger);
        }

        public void PlayCatch() { Trigger(catchTrigger); }
        public void PlayWicket() { Trigger(wicketTrigger); }

        public void SetMovementSpeed(float speed)
        {
            Animator target = ResolveAnimator();
            if (target != null && !string.IsNullOrEmpty(movementParameter))
                target.SetFloat(Animator.StringToHash(movementParameter), speed, 0.1f, Time.deltaTime);
        }

        private Animator ResolveAnimator()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            return animator;
        }

        private void Trigger(string parameter)
        {
            Animator target = ResolveAnimator();
            if (target != null && !string.IsNullOrEmpty(parameter))
                target.SetTrigger(Animator.StringToHash(parameter));
        }
    }
}
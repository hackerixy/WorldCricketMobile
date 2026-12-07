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
            if (animator == null) return;
            animator.SetInteger(Animator.StringToHash(shotZoneParameter), (int)zone);
            animator.SetInteger(Animator.StringToHash(timingParameter), (int)timing.quality);
            Trigger(shotTrigger);
        }

        public void PlayBowl(float speedKmh)
        {
            if (animator == null) return;
            animator.SetFloat(Animator.StringToHash(deliverySpeedParameter), speedKmh);
            Trigger(bowlTrigger);
        }

        public void PlayCatch() { Trigger(catchTrigger); }
        public void PlayWicket() { Trigger(wicketTrigger); }

        public void SetMovementSpeed(float speed)
        {
            if (animator != null && !string.IsNullOrEmpty(movementParameter))
                animator.SetFloat(Animator.StringToHash(movementParameter), speed, 0.1f, Time.deltaTime);
        }

        private void Trigger(string parameter)
        {
            if (animator != null && !string.IsNullOrEmpty(parameter))
                animator.SetTrigger(Animator.StringToHash(parameter));
        }
    }
}
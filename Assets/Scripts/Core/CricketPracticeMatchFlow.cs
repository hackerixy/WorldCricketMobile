using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace WorldCricket
{
    /// <summary>Small playable practice loop: start match, bowl, swipe to hit, adjudicate and score.</summary>
    public sealed class CricketPracticeMatchFlow : MonoBehaviour
    {
        [SerializeField] private MatchManager matchManager;
        [SerializeField] private MatchSetupController matchSetup;
        [SerializeField] private CricketMatchGameplayCoordinator coordinator;
        [SerializeField] private BowlingAIController bowlingAI;
        [SerializeField] private CricketBallController ball;
        [SerializeField] private UmpireRulesEngine umpire;
        [SerializeField] private Transform releasePoint;
        [SerializeField] private Transform batterReference;
        [SerializeField] private Button bowlButton;
        [SerializeField] private Text statusText;
        [SerializeField, Min(2f)] private float maximumDeliverySeconds = 9f;

        private bool deliveryActive;
        private bool firstBounceRecorded;
        private Vector3 firstBouncePosition;
        private float deliveryStartedAt;

        private void OnEnable()
        {
            if (ball != null) ball.PitchBounce += OnPitchBounce;
        }

        private void Start()
        {
            if (bowlButton != null) bowlButton.onClick.AddListener(BowlNextDelivery);
            if (matchSetup == null || !matchSetup.StartNewMatchWithRandomToss(0, true))
            {
                SetStatus("Match setup failed. Check the match rules and pitch assets.");
                SetButton(false);
                return;
            }
            SetStatus("T20 practice ready. Tap BOWL, then swipe when the ball reaches the bat.");
            SetButton(true);
        }

        private void OnDisable()
        {
            if (ball != null) ball.PitchBounce -= OnPitchBounce;
            if (bowlButton != null) bowlButton.onClick.RemoveListener(BowlNextDelivery);
        }

        public bool DeclareCurrentInnings()
        {
            if (deliveryActive || matchManager == null || matchSetup == null ||
                matchManager.Rules == null || matchManager.Rules.format != MatchFormat.Test)
                return false;
            if (!matchSetup.DeclareCurrentInnings()) return false;
            SetStatus("Test innings declared — preparing the next innings.");
            SetButton(false);
            StartCoroutine(BeginChaseAfterBreak());
            return true;
        }

        public bool SelectMatchFormat(MatchRulesProfile rules)
        {
            if (deliveryActive || matchManager == null || matchSetup == null || rules == null)
                return false;
            if (!matchManager.ConfigureRules(rules, matchManager.Pitch)) return false;
            if (ball != null && ball.Body != null) ball.Stop();
            bool started = matchSetup.StartNewMatchWithRandomToss(0, true);
            SetButton(started);
            SetStatus(started ? rules.displayName + " practice ready. Tap BOWL, then swipe to hit." :
                "Could not start " + rules.displayName + " match.");
            return started;
        }

        public void BowlNextDelivery()
        {
            if (deliveryActive || matchManager == null ||
                matchManager.State != MatchState.DeliveryReady || bowlingAI == null) return;

            firstBounceRecorded = false;
            if (!bowlingAI.BowlNextDelivery())
            {
                SetStatus("Delivery could not start. Check bowler, ball and release-point references.");
                return;
            }

            deliveryActive = true;
            deliveryStartedAt = Time.time;
            SetButton(false);
            SetStatus("Ball in play — swipe to choose your shot.");
        }

        private void Update()
        {
            if (!deliveryActive || ball == null || ball.Body == null) return;
            float elapsed = Time.time - deliveryStartedAt;
            bool ballDead = ball.Body.isKinematic;
            bool ballStopped = elapsed > 1.5f && ball.SpeedKmh < 3f;
            bool timedOut = elapsed >= maximumDeliverySeconds;
            if (ballDead || ballStopped || timedOut) ResolveDelivery();
        }

        private void OnPitchBounce(Vector3 point)
        {
            if (!deliveryActive || ball == null || ball.WasHitByBat || firstBounceRecorded) return;
            firstBounceRecorded = true;
            firstBouncePosition = point;
        }

        private void ResolveDelivery()
        {
            deliveryActive = false;
            UmpireDecision decision = UmpireDecision.PlayOn;
            if (ball != null && ball.WasHitByBat)
            {
                decision = UmpireDecision.PlayOn;
            }
            else if (umpire != null && releasePoint != null && batterReference != null)
            {
                Vector3 bouncePoint = firstBounceRecorded ? firstBouncePosition : batterReference.position;
                bool bouncedBeforeCrease = firstBounceRecorded &&
                    firstBouncePosition.z > batterReference.position.z;
                decision = umpire.JudgeDelivery(releasePoint.position, batterReference.position,
                    bouncePoint, bouncedBeforeCrease, false, false);
            }

            bool completed = coordinator != null && coordinator.CompleteDelivery(decision);
            if (!completed)
            {
                SetStatus("Could not complete delivery. Check the scoring and match references.");
                SetButton(false);
                return;
            }

            if (matchManager.State == MatchState.MatchComplete)
            {
                SetStatus("MATCH COMPLETE — " + matchManager.ResultCode);
                SetButton(false);
            }
            else if (matchManager.State == MatchState.InningsComplete)
            {
                SetStatus("INNINGS COMPLETE — starting the chase…");
                SetButton(false);
                StartCoroutine(BeginChaseAfterBreak());
            }
            else
            {
                SetStatus("Delivery complete. " + matchManager.Runs + "/" + matchManager.Wickets +
                    " after " + matchManager.OversText + ".");
                SetButton(true);
            }
        }

        private IEnumerator BeginChaseAfterBreak()
        {
            yield return new WaitForSeconds(2f);
            bool enforceFollowOn = matchManager != null && matchManager.Rules != null &&
                matchManager.Rules.format == MatchFormat.Test &&
                matchManager.Rules.allowFollowOn && matchManager.CanEnforceFollowOn();
            bool nextInningsStarted = matchSetup != null && matchSetup.StartNextInnings(enforceFollowOn);
            if (matchManager != null && matchManager.State == MatchState.MatchComplete)
            {
                SetStatus("MATCH COMPLETE — " + matchManager.ResultCode);
                SetButton(false);
            }
            else if (nextInningsStarted)
            {
                SetStatus(enforceFollowOn ? "Follow-on enforced — tap BOWL for the next delivery." :
                    "Next innings started — tap BOWL for the next delivery.");
                SetButton(true);
            }
            else
            {
                SetStatus("Could not start the next innings.");
                SetButton(false);
            }
        }

        private void SetStatus(string value)
        {
            if (statusText != null) statusText.text = value;
        }

        private void SetButton(bool enabled)
        {
            if (bowlButton != null) bowlButton.interactable = enabled;
        }
    }
}
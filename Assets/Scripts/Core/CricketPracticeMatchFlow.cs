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
        [SerializeField] private BowlingController bowlingController;
        [SerializeField] private RunningBetweenWickets running;
        [SerializeField] private CricketBallController ball;
        [SerializeField] private UmpireRulesEngine umpire;
        [SerializeField] private Transform releasePoint;
        [SerializeField] private Transform batterReference;
        [SerializeField] private Button bowlButton;
        [SerializeField] private Button runButton;
        [SerializeField] private Text statusText;
        [SerializeField, Min(2f)] private float maximumDeliverySeconds = 9f;\n        [SerializeField] private bool startOnAwake = true;

        private bool deliveryActive;
        private bool firstBounceRecorded;
        private Vector3 firstBouncePosition;
        private float deliveryStartedAt;
        private int wicketsBeforeDelivery;

        private void OnEnable()
        {
            if (ball != null)
            {
                ball.PitchBounce += OnPitchBounce;
                ball.BatImpact += OnBatImpact;
            }
            if (running != null) running.RunsCompleted += OnRunsCompleted;
        }

        private void Start()
        {
            if (bowlButton != null) bowlButton.onClick.AddListener(BowlNextDelivery);
            if (runButton != null) runButton.onClick.AddListener(CallRun);
            if (running != null) running.ResetForNewMatch();
            if (matchSetup == null || !matchSetup.StartNewMatchWithRandomToss(0, true))
            {
                SetStatus("Match setup failed. Check the match rules and pitch assets.");
                SetButton(false);
                return;
            }
            RefreshCurrentStriker();
            SetStatus("T20 practice ready. Tap BOWL, then swipe when the ball reaches the bat.");
            SetButton(true);
            SetRunButton(false);
        }

        private void OnDisable()
        {
            if (ball != null)
            {
                ball.PitchBounce -= OnPitchBounce;
                ball.BatImpact -= OnBatImpact;
            }
            if (running != null) running.RunsCompleted -= OnRunsCompleted;
            if (bowlButton != null) bowlButton.onClick.RemoveListener(BowlNextDelivery);
            if (runButton != null) runButton.onClick.RemoveListener(CallRun);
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
            if (running != null) running.ResetForNewMatch();
            SetRunButton(false);
            bool started = matchSetup.StartNewMatchWithRandomToss(0, true);
            if (started) RefreshCurrentStriker();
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
            wicketsBeforeDelivery = matchManager.Wickets;
            if (!bowlingAI.BowlNextDelivery())
            {
                SetStatus("Delivery could not start. Check bowler, ball and release-point references.");
                return;
            }

            deliveryActive = true;
            deliveryStartedAt = Time.time;
            SetButton(false);
            SetRunButton(false);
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

        private void OnBatImpact(Vector3 point)
        {
            if (deliveryActive) SetRunButton(true);
        }

        public void CallRun()
        {
            if (!deliveryActive || ball == null || ball.Body == null || ball.Body.isKinematic ||
                ball.SpeedKmh < 3f || !ball.WasHitByBat ||
                coordinator == null || running == null) return;
            if (coordinator.CallRun())
            {
                SetRunButton(false);
                SetStatus("RUN! Both batters are crossing.");
            }
        }

        private void OnRunsCompleted(int completedRuns)
        {
            RefreshCurrentStriker();
            SetRunButton(deliveryActive && ball != null && ball.WasHitByBat &&
                         ball.Body != null && !ball.Body.isKinematic && ball.SpeedKmh >= 3f);
            SetStatus("RUN COMPLETED — call again to turn for another.");
        }

        private void RefreshCurrentStriker()
        {
            if (running == null || running.CurrentStriker == null) return;
            Transform current = running.CurrentStriker;
            batterReference = current;
            BattingController batting = current.GetComponent<BattingController>();
            BattingInputController input = current.GetComponent<BattingInputController>();
            Transform contact = current.Find("Bat Contact Point");
            if (input != null) input.SetContactPoint(contact);
            if (coordinator != null) coordinator.SetCurrentBatter(batting, input);
            if (bowlingController != null) bowlingController.SetBatterReference(current);
            if (bowlingAI != null) bowlingAI.SetOpposingBatter(batting);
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
            SetRunButton(false);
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

            if (matchManager.Wickets > wicketsBeforeDelivery && running != null)
            {
                running.ResetPositionsToCreases();
                RefreshCurrentStriker();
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
                if (running != null) running.ResetForNewMatch();
                RefreshCurrentStriker();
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

        private void SetRunButton(bool enabled)
        {
            if (runButton != null) runButton.interactable = enabled;
        }
    }
}
using System;
using UnityEngine;

namespace WorldCricket
{
    /// <summary>Connects bowling, batting, running, fielding, wicketkeeping and delivery scoring.</summary>
    public sealed class CricketMatchGameplayCoordinator : MonoBehaviour
    {
        [SerializeField] private DeliveryScoringController scoring;
        [SerializeField] private BowlingController bowling;
        [SerializeField] private BattingInputController battingInput;
        [SerializeField] private RunningBetweenWickets running;
        [SerializeField] private WicketKeeperController wicketKeeper;
        [SerializeField] private FielderController[] fielders;
        [SerializeField] private FieldingFormationController fieldingFormation;
        [SerializeField] private CricketBallController matchBall;
        [SerializeField] private BattingController battingController;
        [SerializeField] private BattingAIController battingAI;
        [SerializeField] private CricketPlayerAnimator batterAnimator;
        [SerializeField] private CricketPlayerAnimator bowlerAnimator;
        [SerializeField] private CricketPlayerAnimator wicketKeeperAnimator;
        [SerializeField] private CricketCameraDirector cameraDirector;
        [SerializeField] private CricketAudioController audioController;

        public event Action<CricketBallController> StumpingOpportunity;

        private void OnEnable()
        {
            if (battingInput != null) battingInput.ShotContact += NotifyBallStruck;
            if (battingController != null) battingController.ShotPlayed += OnShotPlayed;
            if (bowling != null) bowling.DeliveryReleased += OnBowlingDelivery;
            if (running != null)
            {
                running.RunCompleted += OnRunCompleted;
                running.RunOut += OnRunOut;
            }
            if (wicketKeeper != null)
            {
                wicketKeeper.BallTaken += OnKeeperTake;
                wicketKeeper.StumpingOpportunity += OnStumpingOpportunity;
            }
            if (fielders != null)
                foreach (FielderController fielder in fielders)
                    if (fielder != null) fielder.CatchCompleted += OnCatch;
        }

        private void OnDisable()
        {
            if (battingInput != null) battingInput.ShotContact -= NotifyBallStruck;
            if (battingController != null) battingController.ShotPlayed -= OnShotPlayed;
            if (bowling != null) bowling.DeliveryReleased -= OnBowlingDelivery;
            if (running != null)
            {
                running.RunCompleted -= OnRunCompleted;
                running.RunOut -= OnRunOut;
            }
            if (wicketKeeper != null)
            {
                wicketKeeper.BallTaken -= OnKeeperTake;
                wicketKeeper.StumpingOpportunity -= OnStumpingOpportunity;
            }
            if (fielders != null)
                foreach (FielderController fielder in fielders)
                    if (fielder != null) fielder.CatchCompleted -= OnCatch;
        }

        public bool BeginDelivery()
        {
            if (scoring == null || matchBall == null || !scoring.Begin()) return false;
            if (running != null) running.BeginDelivery();
            if (fieldingFormation != null) fieldingFormation.ApplyFormation();
            if (wicketKeeper != null) wicketKeeper.TrackDelivery(matchBall);
            if (cameraDirector != null) cameraDirector.SetMode(CricketCameraMode.Bowler);
            if (battingInput != null) battingInput.SetIncomingBall(matchBall);
            if (battingAI != null) battingAI.ArmDelivery(matchBall);
            return true;
        }

        public bool ReleaseDelivery(BowlingLine line, BowlingLength length)
        {
            if (bowling == null || matchBall == null)
            {
                if (scoring != null) scoring.Reset();
                return false;
            }
            bool released = bowling.Deliver(matchBall, line, length);
            if (!released && scoring != null) scoring.Reset();
            else if (released && cameraDirector != null) cameraDirector.SetMode(CricketCameraMode.BallFlight);
            return released;
        }

        /// <summary>Call after a bat strike so all fielders react to the live ball.</summary>
        public void NotifyBallStruck()
        {
            if (matchBall == null) return;
            if (fielders != null)
                foreach (FielderController fielder in fielders)
                    if (fielder != null) fielder.ReactToBall(matchBall);
            if (cameraDirector != null) cameraDirector.SetMode(CricketCameraMode.BallFlight);
        }

        public bool CallRun()
        {
            return running != null && running.CallRun();
        }

        public void SetCurrentBatter(BattingController newBatter, BattingInputController newInput)
        {
            if (battingInput != null)
            {
                battingInput.ShotContact -= NotifyBallStruck;
                battingInput.SetIncomingBall(null);
            }
            if (battingController != null)
                battingController.ShotPlayed -= OnShotPlayed;

            battingController = newBatter;
            battingInput = newInput;
            if (newInput != null)
            {
                CricketPlayerAnimator currentAnimator = newInput.GetComponent<CricketPlayerAnimator>();
                if (currentAnimator != null) batterAnimator = currentAnimator;
            }

            if (battingInput != null)
            {
                battingInput.SetIncomingBall(null);
                if (isActiveAndEnabled) battingInput.ShotContact += NotifyBallStruck;
            }
            if (battingController != null && isActiveAndEnabled)
                battingController.ShotPlayed += OnShotPlayed;
            if (cameraDirector != null && newInput != null)
                cameraDirector.SetBatterAnchor(newInput.transform);
        }

        public bool ConfirmStumping(bool stumpsBroken)
        {
            if (!stumpsBroken || scoring == null) return false;
            return scoring.SetWicket(WicketKind.Stumped);
        }

        public bool CompleteDelivery(UmpireDecision decision)
        {
            if (scoring == null) return false;
            bool completed = scoring.Complete(decision);
            if (battingInput != null) battingInput.SetIncomingBall(null);
            if (battingAI != null) battingAI.ArmDelivery(null);
            if (running != null) running.ResetRunning();
            if (wicketKeeper != null) wicketKeeper.ResetKeeper();
            if (fielders != null)
                foreach (FielderController fielder in fielders)
                    if (fielder != null) fielder.ResetPursuit();
            if (cameraDirector != null) cameraDirector.SetMode(CricketCameraMode.Broadcast);
            return completed;
        }

        private void OnShotPlayed(ShotZone zone, TimingResult timing)
        {
            if (batterAnimator != null) batterAnimator.PlayShot(zone, timing);
        }

        private void OnBowlingDelivery(BowlingLine line, BowlingLength length, float speed)
        {
            if (bowlerAnimator != null) bowlerAnimator.PlayBowl(speed);
        }

        private void OnRunCompleted()
        {
            if (scoring != null) scoring.AddBatRuns(1);
        }

        private void OnRunOut(Transform runner)
        {
            if (scoring != null) scoring.SetWicket(WicketKind.RunOut);
            if (audioController != null) audioController.PlayWicket();
            if (cameraDirector != null) cameraDirector.SetMode(CricketCameraMode.Fielding);
        }

        private void OnKeeperTake(CricketBallController ball)
        {
            if (ball != null && ball.WasHitByBat && !ball.HasBouncedSinceBatImpact && scoring != null)
                scoring.SetWicket(WicketKind.Caught);
            if (audioController != null) audioController.PlayCatch();
            if (wicketKeeperAnimator != null) wicketKeeperAnimator.PlayCatch();
            if (cameraDirector != null) cameraDirector.SetMode(CricketCameraMode.Fielding);
        }

        private void OnStumpingOpportunity(CricketBallController ball)
        {
            StumpingOpportunity?.Invoke(ball);
        }

        private void OnCatch(FielderController fielder, CricketBallController ball)
        {
            if (ball != null && ball.WasHitByBat && !ball.HasBouncedSinceBatImpact && scoring != null)
                scoring.SetWicket(WicketKind.Caught);
            if (audioController != null) audioController.PlayCatch();
            if (cameraDirector != null) cameraDirector.SetMode(CricketCameraMode.Fielding);
        }
    }
}
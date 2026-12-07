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
        [SerializeField] private CricketBallController matchBall;

        public event Action<CricketBallController> StumpingOpportunity;

        private void OnEnable()
        {
            if (battingInput != null) battingInput.ShotContact += NotifyBallStruck;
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
            if (wicketKeeper != null) wicketKeeper.TrackDelivery(matchBall);
            if (battingInput != null) battingInput.SetIncomingBall(matchBall);
            return true;
        }

        public bool ReleaseDelivery(BowlingLine line, BowlingLength length)
        {
            if (bowling == null || matchBall == null) return false;
            bool released = bowling.Deliver(matchBall, line, length);
            if (!released && scoring != null) scoring.Reset();
            return released;
        }

        /// <summary>Call after a bat strike so all fielders react to the live ball.</summary>
        public void NotifyBallStruck()
        {
            if (matchBall == null || fielders == null) return;
            foreach (FielderController fielder in fielders)
                if (fielder != null) fielder.ReactToBall(matchBall);
        }

        public bool CallRun()
        {
            return running != null && running.CallRun();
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
            if (running != null) running.ResetRunning();
            if (wicketKeeper != null) wicketKeeper.ResetKeeper();
            if (fielders != null)
                foreach (FielderController fielder in fielders)
                    if (fielder != null) fielder.ResetPursuit();
            return completed;
        }

        private void OnRunCompleted()
        {
            if (scoring != null) scoring.AddBatRuns(1);
        }

        private void OnRunOut(Transform runner)
        {
            if (scoring != null) scoring.SetWicket(WicketKind.RunOut);
        }

        private void OnKeeperTake(CricketBallController ball)
        {
            if (scoring != null) scoring.SetWicket(WicketKind.Caught);
        }

        private void OnStumpingOpportunity(CricketBallController ball)
        {
            StumpingOpportunity?.Invoke(ball);
        }

        private void OnCatch(FielderController fielder, CricketBallController ball)
        {
            if (scoring != null) scoring.SetWicket(WicketKind.Caught);
        }
    }
}
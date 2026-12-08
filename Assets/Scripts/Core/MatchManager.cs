using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldCricket
{
    public enum MatchState { Uninitialized, Toss, InningsBreak, DeliveryReady, BallInPlay, DeliveryReview, InningsComplete, MatchComplete }
    public enum DeliveryKind { Legal, Wide, NoBall, Bye, LegBye }
    public enum WicketKind { None, Bowled, Caught, LBW, RunOut, Stumped, HitWicket, ObstructingField }

    [Serializable]
    public struct DeliveryResult
    {
        [Min(0)] public int batRuns;
        [Min(0)] public int extraRuns;
        public DeliveryKind kind;
        public WicketKind wicket;
        public int TotalRuns
        {
            get
            {
                int penalty = kind == DeliveryKind.Wide || kind == DeliveryKind.NoBall ? 1 : 0;
                return Mathf.Max(0, batRuns) + Mathf.Max(0, extraRuns) + penalty;
            }
        }
        public bool IsLegal { get { return kind == DeliveryKind.Legal || kind == DeliveryKind.Bye || kind == DeliveryKind.LegBye; } }
    }

    /// <summary>Single authority for innings scoring, targets, team totals and match completion.</summary>
    public sealed class MatchManager : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private MatchRulesProfile rules;
        [SerializeField] private PitchProfile pitch;

        [Header("Runtime")]
        [SerializeField] private MatchState state = MatchState.Uninitialized;
        [SerializeField] private int inningsNumber = 1;
        [SerializeField] private int battingTeamIndex;
        [SerializeField] private int firstBattingTeamIndex;
        [SerializeField] private int runs;
        [SerializeField] private int wickets;
        [SerializeField] private int legalBalls;
        [SerializeField] private int totalWides;
        [SerializeField] private int totalNoBalls;

        private readonly List<int> teamZeroInnings = new List<int>();
        private readonly List<int> teamOneInnings = new List<int>();
        private bool currentInningsRecorded;
        private bool followOnEnforced;
        private int totalMatchLegalBalls;

        public event Action<MatchState> StateChanged;
        public event Action<int, int, int> ScoreChanged;
        public event Action<DeliveryResult> DeliveryCompleted;
        public event Action<int> InningsCompleted;
        public event Action<int> TargetChanged;
        public event Action<int, int, int> TestClockChanged;
        public event Action<int> MatchResult; // 0/1 winner, -1 tie
        public event Action MatchCompleted;

        public MatchState State { get { return state; } }
        public MatchRulesProfile Rules { get { return rules; } }
        public PitchProfile Pitch { get { return pitch; } }
        public int InningsNumber { get { return inningsNumber; } }
        public int BattingTeamIndex { get { return battingTeamIndex; } }
        public int FirstBattingTeamIndex { get { return firstBattingTeamIndex; } }
        public int Runs { get { return runs; } }
        public int Wickets { get { return wickets; } }
        public int LegalBalls { get { return legalBalls; } }
        public int TotalWides { get { return totalWides; } }
        public int TotalNoBalls { get { return totalNoBalls; } }
        public int CompletedOvers { get { return legalBalls / 6; } }
        public int BallsInOver { get { return legalBalls % 6; } }
        public string OversText { get { return CompletedOvers + "." + BallsInOver; } }
        public int Target { get; private set; }
        public int ResultCode { get; private set; } = -3; // -3 pending, -2 draw, -1 tie, 0/1 winner.
        public int TotalMatchLegalBalls { get { return totalMatchLegalBalls; } }
        public int TestDay { get { return GetTestDay(); } }
        public int TestSession { get { return GetTestSession(); } }
        public int RunsRequired { get { return Target > 0 ? Mathf.Max(0, Target - runs) : 0; } }
        public int TeamZeroTotal { get { return Sum(teamZeroInnings); } }
        public int TeamOneTotal { get { return Sum(teamOneInnings); } }
        public float PitchWear { get; private set; }

        private void Awake()
        {
            if (rules == null || pitch == null)
            {
                Debug.LogWarning("MatchManager disabled: assign MatchRulesProfile and PitchProfile.", this);
                enabled = false;
            }
        }

        public bool ConfigureRules(MatchRulesProfile matchRules, PitchProfile pitchProfile)
        {
            if (matchRules == null || pitchProfile == null) return false;
            rules = matchRules;
            pitch = pitchProfile;
            enabled = true;
            return true;
        }

        public void InitializeMatch()
        {
            if (!enabled) return;
            teamZeroInnings.Clear();
            teamOneInnings.Clear();
            inningsNumber = 1;
            battingTeamIndex = 0;
            firstBattingTeamIndex = 0;
            Target = 0;
            ResultCode = -3;
            totalMatchLegalBalls = 0;
            PitchWear = 0f;
            currentInningsRecorded = false;
            followOnEnforced = false;
            ResetInningsScore();
            SetState(MatchState.Toss);
        }

        public bool SetTossDecision(int tossWinnerTeamIndex, bool electToBat)
        {
            if (state != MatchState.Toss || tossWinnerTeamIndex < 0 || tossWinnerTeamIndex > 1)
                return false;
            firstBattingTeamIndex = electToBat ? tossWinnerTeamIndex : 1 - tossWinnerTeamIndex;
            battingTeamIndex = firstBattingTeamIndex;
            return true;
        }

        public void StartFirstInnings()
        {
            if (state != MatchState.Toss && state != MatchState.InningsBreak) return;
            if (inningsNumber == 1) battingTeamIndex = firstBattingTeamIndex;
            ResetInningsScore();
            currentInningsRecorded = false;
            SetState(MatchState.DeliveryReady);
        }

        public bool BeginDelivery()
        {
            if (state != MatchState.DeliveryReady) return false;
            SetState(MatchState.BallInPlay);
            return true;
        }

        public bool CancelDelivery()
        {
            if (state != MatchState.BallInPlay) return false;
            SetState(MatchState.DeliveryReady);
            return true;
        }

        public void RegisterPitchImpact(Vector3 impactPoint, float intensity = 1f)
        {
            if (rules == null) return;
            PitchWear = Mathf.Clamp01(PitchWear + rules.wearPerPitchImpact * Mathf.Max(0f, intensity));
        }

        public void RegisterOverCompleted()
        {
            if (rules != null) PitchWear = Mathf.Clamp01(PitchWear + rules.wearPerOver);
        }

        /// <summary>
        /// extraRuns excludes the automatic one-run penalty for a wide/no-ball.
        /// Runs from completed running are supplied as batRuns or extraRuns by the scorer.
        /// </summary>
        public bool ResolveDelivery(DeliveryResult result)
        {
            if (state != MatchState.BallInPlay) return false;
            int previousCompletedOvers = legalBalls / 6;
            int extras = Mathf.Max(0, result.extraRuns);
            int deliveryRuns = Mathf.Max(0, result.batRuns) + extras;

            if (result.kind == DeliveryKind.Wide)
            {
                deliveryRuns += 1;
                totalWides += 1 + extras;
            }
            else if (result.kind == DeliveryKind.NoBall)
            {
                deliveryRuns += 1;
                totalNoBalls += 1;
            }

            runs += deliveryRuns;
            if (!IsDismissalValid(result.kind, result.wicket))
                result.wicket = WicketKind.None;
            if (result.wicket != WicketKind.None)
                wickets = Mathf.Min(rules.wicketsPerInnings, wickets + 1);
            if (result.IsLegal)
            {
                legalBalls++;
                totalMatchLegalBalls++;
                PublishTestClock();
            }

            DeliveryCompleted?.Invoke(result);
            ScoreChanged?.Invoke(runs, wickets, legalBalls);
            if (legalBalls / 6 > previousCompletedOvers) RegisterOverCompleted();

            if (Target > 0 && runs >= Target)
            {
                RecordCurrentInnings();
                CompleteMatchWithResult(battingTeamIndex);
                return true;
            }

            if (IsInningsOver())
            {
                RecordCurrentInnings();
                InningsCompleted?.Invoke(inningsNumber);
                int maximumInnings = Mathf.Max(1, rules.inningsPerTeam) * 2;
                if (inningsNumber >= maximumInnings)
                {
                    int matchOutcome = TeamZeroTotal == TeamOneTotal ? -1 :
                        TeamZeroTotal > TeamOneTotal ? 0 : 1;
                    CompleteMatchWithResult(matchOutcome);
                }
                else if (IsTestTimeExpired())
                {
                    CompleteMatchWithResult(-2); // Draw, distinct from a tied match (-1).
                }
                else
                {
                    SetState(MatchState.InningsComplete);
                }
                return true;
            }

            if (IsTestTimeExpired())
            {
                RecordCurrentInnings();
                CompleteMatchWithResult(-2);
                return true;
            }

            SetState(MatchState.DeliveryReady);
            return true;
        }

        public void StartNextInnings()
        {
            if (state != MatchState.InningsComplete) return;
            int maximumInnings = Mathf.Max(1, rules.inningsPerTeam) * 2;
            if (inningsNumber >= maximumInnings)
            {
                int result = TeamZeroTotal == TeamOneTotal ? -1 :
                    TeamZeroTotal > TeamOneTotal ? 0 : 1;
                CompleteMatchWithResult(result);
                return;
            }

            inningsNumber++;
            battingTeamIndex = followOnEnforced && inningsNumber == 3 ? 1 - firstBattingTeamIndex :
                followOnEnforced && inningsNumber == 4 ? firstBattingTeamIndex :
                (inningsNumber - 1) % 2 == 0 ? firstBattingTeamIndex : 1 - firstBattingTeamIndex;
            ResetInningsScore();
            currentInningsRecorded = false;
            UpdateTargetForCurrentInnings();
            SetState(MatchState.InningsBreak);
        }

        public bool CanEnforceFollowOn()
        {
            if (rules == null || rules.format != MatchFormat.Test || !rules.allowFollowOn ||
                inningsNumber != 2 || state != MatchState.InningsComplete ||
                teamZeroInnings.Count != 1 || teamOneInnings.Count != 1) return false;
            int firstInningsLead = firstBattingTeamIndex == 0 ?
                teamZeroInnings[0] - teamOneInnings[0] :
                teamOneInnings[0] - teamZeroInnings[0];
            return firstInningsLead >= rules.followOnLeadRuns;
        }

        public bool EnforceFollowOn()
        {
            if (!CanEnforceFollowOn()) return false;
            followOnEnforced = true;
            return true;
        }

        public bool DeclareInnings()
        {
            if (rules == null || rules.format != MatchFormat.Test || !rules.allowDeclarations ||
                state != MatchState.DeliveryReady || currentInningsRecorded) return false;
            RecordCurrentInnings();
            SetState(MatchState.InningsComplete);
            InningsCompleted?.Invoke(inningsNumber);
            return true;
        }

        public void CompleteMatch()
        {
            if (state == MatchState.MatchComplete) return;
            if (state != MatchState.Toss && state != MatchState.Uninitialized)
                RecordCurrentInnings();
            int result = TeamZeroTotal == TeamOneTotal ? -1 :
                TeamZeroTotal > TeamOneTotal ? 0 : 1;
            CompleteMatchWithResult(result);
        }

        private void UpdateTargetForCurrentInnings()
        {
            List<int> own = battingTeamIndex == 0 ? teamZeroInnings : teamOneInnings;
            List<int> opposition = battingTeamIndex == 0 ? teamOneInnings : teamZeroInnings;
            Target = 0;
            int finalInnings = Mathf.Max(1, rules.inningsPerTeam) * 2;
            if (inningsNumber == finalInnings && own.Count < opposition.Count)
                Target = Mathf.Max(1, Sum(opposition) - Sum(own) + 1);
            TargetChanged?.Invoke(Target);
        }

        private void RecordCurrentInnings()
        {
            if (currentInningsRecorded) return;
            (battingTeamIndex == 0 ? teamZeroInnings : teamOneInnings).Add(runs);
            currentInningsRecorded = true;
        }

        private static bool IsDismissalValid(DeliveryKind delivery, WicketKind wicket)
        {
            if (wicket == WicketKind.None) return false;
            if (delivery == DeliveryKind.NoBall)
                return wicket == WicketKind.RunOut || wicket == WicketKind.ObstructingField;
            if (delivery == DeliveryKind.Wide)
                return wicket == WicketKind.RunOut || wicket == WicketKind.Stumped ||
                       wicket == WicketKind.ObstructingField;
            return true;
        }

        private bool IsInningsOver()
        {
            bool allOut = wickets >= rules.wicketsPerInnings;
            bool oversFinished = rules.oversPerInnings > 0 && legalBalls >= rules.oversPerInnings * 6;
            return allOut || oversFinished;
        }

        private void ResetInningsScore()
        {
            runs = wickets = legalBalls = totalWides = totalNoBalls = 0;
            ScoreChanged?.Invoke(runs, wickets, legalBalls);
        }

        private void CompleteMatchWithResult(int winner)
        {
            if (state == MatchState.MatchComplete) return;
            Target = 0;
            ResultCode = winner;
            SetState(MatchState.MatchComplete);
            MatchResult?.Invoke(winner);
            MatchCompleted?.Invoke();
        }

        private bool IsTestTimeExpired()
        {
            if (rules == null || rules.format != MatchFormat.Test ||
                rules.scheduledDays <= 0 || rules.sessionsPerDay <= 0 || rules.oversPerSession <= 0)
                return false;
            int maximumBalls = rules.scheduledDays * rules.sessionsPerDay * rules.oversPerSession * 6;
            return totalMatchLegalBalls >= maximumBalls;
        }

        private int GetTestDay()
        {
            if (rules == null || rules.sessionsPerDay <= 0 || rules.oversPerSession <= 0) return 1;
            int ballsPerDay = rules.sessionsPerDay * rules.oversPerSession * 6;
            int day = Mathf.Max(1, totalMatchLegalBalls / Mathf.Max(1, ballsPerDay) + 1);
            return rules.scheduledDays > 0 ? Mathf.Min(rules.scheduledDays, day) : day;
        }

        private int GetTestSession()
        {
            if (rules == null || rules.oversPerSession <= 0) return 1;
            int ballsPerSession = rules.oversPerSession * 6;
            return (totalMatchLegalBalls / Mathf.Max(1, ballsPerSession)) %
                   Mathf.Max(1, rules.sessionsPerDay) + 1;
        }

        private void PublishTestClock()
        {
            if (rules == null || rules.format != MatchFormat.Test) return;
            TestClockChanged?.Invoke(TestDay, TestSession,
                (totalMatchLegalBalls / 6) % Mathf.Max(1, rules.oversPerSession));
        }

        private static int Sum(List<int> values)
        {
            int total = 0;
            for (int i = 0; i < values.Count; i++) total += values[i];
            return total;
        }

        private void SetState(MatchState next)
        {
            state = next;
            StateChanged?.Invoke(state);
        }
    }
}
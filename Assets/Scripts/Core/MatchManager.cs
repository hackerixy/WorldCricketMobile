using System;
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
        public int TotalRuns { get { return Mathf.Max(0, batRuns) + Mathf.Max(0, extraRuns); } }
        public bool IsLegal { get { return kind == DeliveryKind.Legal || kind == DeliveryKind.Bye || kind == DeliveryKind.LegBye; } }
    }

    /// <summary>Owns match progression and scoring; independent of rendering and ball simulation.</summary>
    public sealed class MatchManager : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private MatchRulesProfile rules;
        [SerializeField] private PitchProfile pitch;

        [Header("Runtime")]
        [SerializeField] private MatchState state = MatchState.Uninitialized;
        [SerializeField] private int inningsNumber = 1;
        [SerializeField] private int battingTeamIndex;
        [SerializeField] private int runs;
        [SerializeField] private int wickets;
        [SerializeField] private int legalBalls;
        [SerializeField] private int totalWides;
        [SerializeField] private int totalNoBalls;

        public event Action<MatchState> StateChanged;
        public event Action<int, int, int> ScoreChanged;
        public event Action<DeliveryResult> DeliveryCompleted;
        public event Action<int> InningsCompleted;
        public event Action MatchCompleted;

        public MatchState State { get { return state; } }
        public MatchRulesProfile Rules { get { return rules; } }
        public PitchProfile Pitch { get { return pitch; } }
        public int InningsNumber { get { return inningsNumber; } }
        public int BattingTeamIndex { get { return battingTeamIndex; } }
        public int Runs { get { return runs; } }
        public int Wickets { get { return wickets; } }
        public int LegalBalls { get { return legalBalls; } }
        public int CompletedOvers { get { return legalBalls / 6; } }
        public int BallsInOver { get { return legalBalls % 6; } }
        public string OversText { get { return CompletedOvers + "." + BallsInOver; } }
        public float PitchWear { get; private set; }

        private void Awake()
        {
            if (rules == null || pitch == null)
            {
                Debug.LogError("MatchManager: assign MatchRulesProfile and PitchProfile.", this);
                enabled = false;
            }
        }

        public void InitializeMatch()
        {
            if (!enabled) return;
            inningsNumber = 1;
            battingTeamIndex = 0;
            ResetInningsScore();
            PitchWear = 0f;
            SetState(MatchState.Toss);
        }

        public void StartFirstInnings()
        {
            if (state != MatchState.Toss && state != MatchState.InningsBreak) return;
            ResetInningsScore();
            SetState(MatchState.DeliveryReady);
        }

        public bool BeginDelivery()
        {
            if (state != MatchState.DeliveryReady) return false;
            SetState(MatchState.BallInPlay);
            return true;
        }

        public void RegisterPitchImpact(Vector3 impactPoint, float intensity = 1f)
        {
            PitchWear = Mathf.Clamp01(PitchWear + rules.wearPerPitchImpact * Mathf.Max(0f, intensity));
        }

        public void RegisterOverCompleted()
        {
            PitchWear = Mathf.Clamp01(PitchWear + rules.wearPerOver);
        }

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
                totalNoBalls += 1 + extras;
            }

            runs += deliveryRuns;
            if (result.wicket != WicketKind.None) wickets = Mathf.Min(rules.wicketsPerInnings, wickets + 1);
            if (result.IsLegal) legalBalls++;

            DeliveryCompleted?.Invoke(result);
            ScoreChanged?.Invoke(runs, wickets, legalBalls);

            if (IsInningsOver())
            {
                SetState(MatchState.InningsComplete);
                InningsCompleted?.Invoke(inningsNumber);
                return true;
            }

            if (legalBalls / 6 > previousCompletedOvers) RegisterOverCompleted();
            SetState(MatchState.DeliveryReady);
            return true;
        }

        public void StartNextInnings()
        {
            if (state != MatchState.InningsComplete) return;
            int maximumInnings = Mathf.Max(1, rules.inningsPerTeam) * 2;
            if (inningsNumber >= maximumInnings) { CompleteMatch(); return; }
            inningsNumber++;
            battingTeamIndex = 1 - battingTeamIndex;
            ResetInningsScore();
            SetState(MatchState.InningsBreak);
        }

        public void CompleteMatch()
        {
            if (state == MatchState.MatchComplete) return;
            SetState(MatchState.MatchComplete);
            MatchCompleted?.Invoke();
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

        private void SetState(MatchState next)
        {
            state = next;
            StateChanged?.Invoke(state);
        }
    }
}
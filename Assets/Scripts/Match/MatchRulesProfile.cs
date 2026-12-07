using UnityEngine;
namespace WorldCricket
{
    public enum MatchFormat { T20, ODI, Test, Custom }

    /// <summary>Competition rules are data, not conditionals scattered through gameplay.</summary>
    [CreateAssetMenu(fileName = "MatchRules", menuName = "World Cricket/Match Rules")]
    public sealed class MatchRulesProfile : ScriptableObject
    {
        [Header("Format")]
        public MatchFormat format = MatchFormat.T20;
        public string displayName = "T20";
        [Min(1)] public int inningsPerTeam = 1;
        [Min(1)] public int wicketsPerInnings = 10;
        [Min(0)] public int oversPerInnings = 20; // Zero means unlimited.

        [Header("Limited Overs Rules")]
        public bool usePowerplay = true;
        [Min(0)] public int powerplayOvers = 6;
        [Min(0)] public int maximumFieldersOutsideCircleDuringPowerplay = 2;
        [Min(0)] public int maximumFieldersOutsideCircleAfterPowerplay = 5;

        [Header("Pitch")]
        [Min(0f)] public float wearPerPitchImpact = 0.0005f;
        [Min(0f)] public float wearPerOver = 0.0001f;

        [Header("Test Match Settings")]
        [Min(0)] public int scheduledDays = 5;
        [Min(0)] public int sessionsPerDay = 3;
        [Min(0)] public int oversPerSession = 30;
        public bool allowFollowOn = true;
        [Min(0)] public int followOnLeadRuns = 200;
        public bool allowDeclarations = true;

        private void OnValidate()
        {
            inningsPerTeam = Mathf.Max(1, inningsPerTeam);
            wicketsPerInnings = Mathf.Max(1, wicketsPerInnings);
            oversPerInnings = Mathf.Max(0, oversPerInnings);
            powerplayOvers = Mathf.Max(0, powerplayOvers);
        }
    }
}
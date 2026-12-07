using UnityEngine;

namespace WorldCricket
{
    /// <summary>Persists career totals once when the authoritative match manager completes a match.</summary>
    public sealed class CareerProgressionController : MonoBehaviour
    {
        [SerializeField] private MatchManager matchManager;
        [SerializeField, Range(0, 1)] private int playerTeamIndex;
        private bool resultRecorded;

        private void OnEnable()
        {
            if (matchManager != null)
            {
                matchManager.MatchResult += RecordResult;
                matchManager.StateChanged += OnMatchStateChanged;
            }
        }

        private void OnDisable()
        {
            if (matchManager != null)
            {
                matchManager.MatchResult -= RecordResult;
                matchManager.StateChanged -= OnMatchStateChanged;
            }
        }

        public void SetPlayerTeam(int teamIndex)
        {
            playerTeamIndex = Mathf.Clamp(teamIndex, 0, 1);
        }

        private void OnMatchStateChanged(MatchState state)
        {
            if (state == MatchState.Toss) resultRecorded = false;
        }

        private void RecordResult(int result)
        {
            if (resultRecorded || matchManager == null) return;
            resultRecorded = true;

            CareerSave save = SaveGame.Load();
            save.matches++;
            if (result == -2) save.draws++;
            else if (result == -1) save.ties++;
            else if (result == playerTeamIndex) save.wins++;
            else save.losses++;

            int playerRuns = playerTeamIndex == 0 ?
                matchManager.TeamZeroTotal : matchManager.TeamOneTotal;
            save.totalRuns += Mathf.Max(0, playerRuns);
            save.highestTeamTotal = Mathf.Max(save.highestTeamTotal, playerRuns);
            SaveGame.Store(save);
        }
    }
}
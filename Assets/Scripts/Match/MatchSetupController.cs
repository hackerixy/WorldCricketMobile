using System;
using UnityEngine;

namespace WorldCricket
{
    /// <summary>High-level match lifecycle facade for menus, toss UI and innings-break screens.</summary>
    public sealed class MatchSetupController : MonoBehaviour
    {
        [SerializeField] private MatchManager matchManager;
        public event Action<int, bool> TossCompleted;
        public event Action MatchStarted;

        public bool StartNewMatch(int tossWinnerTeamIndex, bool electToBat)
        {
            if (matchManager == null) return false;
            matchManager.InitializeMatch();
            if (!matchManager.SetTossDecision(tossWinnerTeamIndex, electToBat))
                return false;

            TossCompleted?.Invoke(tossWinnerTeamIndex, electToBat);
            matchManager.StartFirstInnings();
            MatchStarted?.Invoke();
            return matchManager.State == MatchState.DeliveryReady;
        }

        public bool StartNewMatchWithRandomToss(int playerTeamIndex, bool playerElectsToBat)
        {
            int tossWinner = UnityEngine.Random.Range(0, 2);
            bool playerWon = tossWinner == Mathf.Clamp(playerTeamIndex, 0, 1);
            bool electToBat = playerWon ? playerElectsToBat : UnityEngine.Random.value >= 0.5f;
            return StartNewMatch(tossWinner, electToBat);
        }

        public bool StartNextInnings(bool enforceFollowOn)
        {
            if (matchManager == null || matchManager.State != MatchState.InningsComplete)
                return false;
            if (enforceFollowOn && !matchManager.EnforceFollowOn()) return false;
            matchManager.StartNextInnings();
            matchManager.StartFirstInnings();
            return matchManager.State == MatchState.DeliveryReady;
        }

        public bool DeclareCurrentInnings()
        {
            return matchManager != null && matchManager.DeclareInnings();
        }
    }
}
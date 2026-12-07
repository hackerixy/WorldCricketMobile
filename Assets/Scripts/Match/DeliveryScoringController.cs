using UnityEngine;

namespace WorldCricket
{
    /// <summary>Collects one delivery's scoring inputs and submits a single authoritative result.</summary>
    public sealed class DeliveryScoringController : MonoBehaviour
    {
        [SerializeField] private MatchManager matchManager;
        private int batRuns;
        private int extraRuns;
        private WicketKind wicket;
        private bool active;

        public bool Begin()
        {
            if (matchManager == null || !matchManager.BeginDelivery()) return false;
            batRuns = 0;
            extraRuns = 0;
            wicket = WicketKind.None;
            active = true;
            return true;
        }

        public bool AddBatRuns(int value)
        {
            if (!active || value < 0) return false;
            batRuns += value;
            return true;
        }

        public bool AddExtras(int value)
        {
            if (!active || value < 0) return false;
            extraRuns += value;
            return true;
        }

        public bool SetWicket(WicketKind dismissal)
        {
            if (!active || dismissal == WicketKind.None) return false;
            wicket = dismissal;
            return true;
        }

        public bool Complete(UmpireDecision decision)
        {
            if (!active || matchManager == null) return false;
            if (decision == UmpireDecision.DeadBall)
            {
                active = false;
                return matchManager.CancelDelivery();
            }

            DeliveryKind kind = decision == UmpireDecision.Wide ? DeliveryKind.Wide :
                decision == UmpireDecision.NoBall ? DeliveryKind.NoBall : DeliveryKind.Legal;

            DeliveryResult result = new DeliveryResult
            {
                batRuns = batRuns,
                extraRuns = extraRuns,
                wicket = wicket,
                kind = kind
            };
            active = false;
            return matchManager.ResolveDelivery(result);
        }

        public void Reset()
        {
            if (active && matchManager != null) matchManager.CancelDelivery();
            active = false;
            batRuns = extraRuns = 0;
            wicket = WicketKind.None;
        }
    }
}
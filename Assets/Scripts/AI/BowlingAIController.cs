using UnityEngine;

namespace WorldCricket
{
    /// <summary>Chooses a delivery plan and releases it through the same match coordinator as human bowling.</summary>
    public sealed class BowlingAIController : MonoBehaviour
    {
        [SerializeField] private BowlingAIProfile profile;
        [SerializeField] private CricketMatchGameplayCoordinator coordinator;
        [SerializeField] private BattingController opposingBatter;

        public void SetOpposingBatter(BattingController batter)
        {
            opposingBatter = batter;
        }

        public bool BowlNextDelivery()
        {
            if (profile == null || coordinator == null) return false;
            if (!coordinator.BeginDelivery()) return false;

            float confidence = opposingBatter != null ? opposingBatter.Confidence / 100f : 0.5f;
            float roll = Random.value;
            BowlingLength length = roll < profile.yorkerFrequency ? BowlingLength.Yorker :
                roll < profile.yorkerFrequency + profile.bouncerFrequency ? BowlingLength.Bouncer :
                confidence > 0.75f ? BowlingLength.Good : BowlingLength.Full;

            if (Random.value < profile.lengthVariation * (1f - profile.decisionQuality))
                length = (BowlingLength)Random.Range(0, 5);

            float lineRoll = Random.value;
            BowlingLine line = lineRoll < profile.wideLineFrequency * profile.decisionQuality ?
                BowlingLine.WideOff :
                lineRoll > 1f - profile.wideLineFrequency * profile.decisionQuality ?
                BowlingLine.WideLeg :
                Random.value < profile.lineVariation ? BowlingLine.OffStump : BowlingLine.MiddleStump;

            if (!coordinator.ReleaseDelivery(line, length)) return false;
            return true;
        }
    }
}
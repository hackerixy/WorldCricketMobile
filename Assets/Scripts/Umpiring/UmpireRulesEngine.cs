using UnityEngine;

namespace WorldCricket
{
    public enum UmpireDecision { PlayOn, Wide, NoBall, DeadBall }

    /// <summary>Configurable baseline delivery adjudication. Full law-specific umpiring remains extensible.</summary>
    public sealed class UmpireRulesEngine : MonoBehaviour
    {
        [Header("Crease and line")]
        [SerializeField, Min(0f)] private float poppingCreaseNoBallMargin = 0.02f;
        [SerializeField, Min(0f)] private float wideLineDistance = 1.05f;
        [SerializeField, Min(0f)] private float wideLineTolerance = 0.08f;
        [SerializeField] private Transform pitchReference;

        public UmpireDecision JudgeDelivery(
            Vector3 releasePosition,
            Vector3 batterPosition,
            Vector3 firstBouncePosition,
            bool bouncedBeforeCrease,
            bool overstepped,
            bool aboveHeadHeight)
        {
            if (overstepped || (!bouncedBeforeCrease && aboveHeadHeight))
                return UmpireDecision.NoBall;

            Vector3 lateralAxis = pitchReference != null ? pitchReference.right : transform.right;
            Vector3 deliveryForward = pitchReference != null ? pitchReference.forward : transform.forward;
            float lateralDistance = Mathf.Abs(Vector3.Dot(
                firstBouncePosition - batterPosition, lateralAxis.normalized));
            float creaseDistance = Vector3.Dot(
                releasePosition - batterPosition, deliveryForward.normalized);

            if (lateralDistance > wideLineDistance + wideLineTolerance)
                return UmpireDecision.Wide;

            if (creaseDistance > poppingCreaseNoBallMargin)
                return UmpireDecision.NoBall;

            return UmpireDecision.PlayOn;
        }
    }
}
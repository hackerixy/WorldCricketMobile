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

            Vector3 lateral = Vector3.ProjectOnPlane(
                firstBouncePosition - batterPosition, Vector3.up);
            float lateralDistance = Mathf.Abs(Vector3.Dot(
                lateral.normalized, Vector3.right)) * lateral.magnitude;

            if (lateralDistance > wideLineDistance + wideLineTolerance)
                return UmpireDecision.Wide;

            if (releasePosition.z > batterPosition.z + poppingCreaseNoBallMargin)
                return UmpireDecision.NoBall;

            return UmpireDecision.PlayOn;
        }
    }
}
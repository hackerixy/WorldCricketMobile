using UnityEngine;

namespace WorldCricket
{
    /// <summary>Places named fielding positions and enforces the configured outside-circle limit.</summary>
    public sealed class FieldingFormationController : MonoBehaviour
    {
        [SerializeField] private FieldingFormationProfile formation;
        [SerializeField] private MatchManager matchManager;
        [SerializeField] private Transform pitchCentre;
        [SerializeField] private FielderController[] fielders;
        [SerializeField] private WicketKeeperController wicketKeeper;

        public bool ApplyFormation()
        {
            if (formation == null || pitchCentre == null || fielders == null || matchManager == null)
                return false;

            MatchRulesProfile rules = matchManager.Rules;
            bool powerplay = rules != null && rules.usePowerplay &&
                             matchManager.CompletedOvers < rules.powerplayOvers;
            int outsideLimit = rules == null ? fielders.Length :
                powerplay ? rules.maximumFieldersOutsideCircleDuringPowerplay :
                rules.maximumFieldersOutsideCircleAfterPowerplay;

            int placedFielders = 0;
            int outsidePlaced = 0;
            float circleRadius = formation.fieldingCircleRadius;

            for (int i = 0; i < formation.positions.Count; i++)
            {
                FieldingPositionSlot slot = formation.positions[i];
                Transform actor;

                if (slot.position == FieldingPosition.WicketKeeper)
                {
                    if (wicketKeeper == null) continue;
                    actor = wicketKeeper.transform;
                }
                else
                {
                    if (placedFielders >= fielders.Length) break;
                    FielderController fielder = fielders[placedFielders++];
                    if (fielder == null) continue;
                    actor = fielder.transform;
                }

                Vector3 offset = pitchCentre.right * (slot.lateral * circleRadius * 1.8f) +
                                 pitchCentre.forward * (slot.depth * circleRadius * 1.8f);
                if (slot.outsideCircle && outsidePlaced >= outsideLimit)
                {
                    Vector3 planar = Vector3.ProjectOnPlane(offset, Vector3.up).normalized;
                    offset = planar * Mathf.Min(offset.magnitude, circleRadius - 0.5f);
                }
                else if (slot.outsideCircle)
                {
                    outsidePlaced++;
                }

                Vector3 target = pitchCentre.position + offset;
                target.y = actor.position.y;
                actor.position = target;
                Vector3 look = pitchCentre.position - target;
                look.y = 0f;
                if (look.sqrMagnitude > 0.001f)
                    actor.rotation = Quaternion.LookRotation(look.normalized);
            }
            return placedFielders > 0 || wicketKeeper != null;
        }
    }
}
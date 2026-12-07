using System.Collections.Generic;
using UnityEngine;

namespace WorldCricket
{
    /// <summary>Places fielders in a named formation and enforces the configured outside-circle limit.</summary>
    public sealed class FieldingFormationController : MonoBehaviour
    {
        [SerializeField] private FieldingFormationProfile formation;
        [SerializeField] private MatchManager matchManager;
        [SerializeField] private Transform pitchCentre;
        [SerializeField] private FielderController[] fielders;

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

            int placed = 0;
            int outsidePlaced = 0;
            float circleRadius = formation.fieldingCircleRadius;

            for (int i = 0; i < formation.positions.Count && placed < fielders.Length; i++)
            {
                FieldingPositionSlot slot = formation.positions[i];
                FielderController fielder = FindFielder(placed);
                if (fielder == null) { placed++; continue; }

                float lateral = slot.lateral * circleRadius * 1.8f;
                float depth = slot.depth * circleRadius * 1.8f;
                Vector3 offset = pitchCentre.right * lateral + pitchCentre.forward * depth;
                bool outside = slot.outsideCircle;
                if (outside && outsidePlaced >= outsideLimit)
                {
                    Vector3 planar = Vector3.ProjectOnPlane(offset, Vector3.up).normalized;
                    offset = planar * Mathf.Min(offset.magnitude, circleRadius - 0.5f);
                    outside = false;
                }
                else if (outside)
                {
                    outsidePlaced++;
                }

                Vector3 target = pitchCentre.position + offset;
                target.y = fielder.transform.position.y;
                fielder.transform.position = target;
                Vector3 look = pitchCentre.position - target;
                look.y = 0f;
                if (look.sqrMagnitude > 0.001f)
                    fielder.transform.rotation = Quaternion.LookRotation(look.normalized);
                placed++;
            }
            return placed > 0;
        }

        private FielderController FindFielder(int index)
        {
            return index >= 0 && index < fielders.Length ? fielders[index] : null;
        }
    }
}
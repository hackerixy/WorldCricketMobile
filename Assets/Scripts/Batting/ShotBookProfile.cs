using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldCricket
{
    public enum ShotZone
    {
        Straight, LongOn, DeepMidWicket, SquareLeg, FineLeg, ThirdMan,
        Point, CoverPoint, Cover, ExtraCover, LongOff, BackwardPoint
    }

    public enum BattingModifier { Grounded, Lofted, Advance, Defensive }

    [Serializable]
    public sealed class ShotDefinition
    {
        public ShotZone zone;
        public string displayName = "Straight Drive";
        [Min(0f)] public float exitSpeedMetresPerSecond = 24f;
        [Range(0f, 75f)] public float loftAngle = 12f;
        [Range(0f, 100f)] public float minimumConfidence;
        [Range(0f, 100f)] public float confidenceCost = 8f;
        [Range(0.1f, 2f)] public float timingPowerMultiplier = 1f;
        public string animationState = "Drive";
    }

    [CreateAssetMenu(fileName = "ShotBook", menuName = "World Cricket/Batting/Shot Book")]
    public sealed class ShotBookProfile : ScriptableObject
    {
        [SerializeField] private List<ShotDefinition> equippedShots = new List<ShotDefinition>();
        public IReadOnlyList<ShotDefinition> EquippedShots { get { return equippedShots; } }

        public ShotDefinition GetShot(ShotZone zone)
        {
            return equippedShots.Find(s => s != null && s.zone == zone);
        }

        public bool HasShot(ShotZone zone) { return GetShot(zone) != null; }

        private void OnValidate()
        {
            if (equippedShots == null) equippedShots = new List<ShotDefinition>();
        }
    }
}
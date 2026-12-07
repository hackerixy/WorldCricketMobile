using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldCricket
{
    public enum FieldingPosition
    {
        WicketKeeper, FirstSlip, SecondSlip, Gully, ThirdMan, Point, Cover,
        ExtraCover, MidOff, MidOn, MidWicket, SquareLeg, FineLeg,
        LongOff, LongOn, DeepMidWicket, DeepSquareLeg
    }

    [Serializable]
    public sealed class FieldingPositionSlot
    {
        public FieldingPosition position;
        [Range(-1f, 1f)] public float lateral;
        [Range(-1f, 1f)] public float depth;
        public bool outsideCircle;
    }

    [CreateAssetMenu(fileName = "FieldingFormation", menuName = "World Cricket/Fielding/Formation")]
    public sealed class FieldingFormationProfile : ScriptableObject
    {
        public List<FieldingPositionSlot> positions = new List<FieldingPositionSlot>();
        [Range(5f, 35f)] public float fieldingCircleRadius = 27.4f;

        private void OnValidate()
        {
            if (positions == null) positions = new List<FieldingPositionSlot>();
        }
    }
}
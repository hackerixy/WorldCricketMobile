using UnityEngine;

namespace WorldCricket
{
    [CreateAssetMenu(fileName = "BowlingAIProfile", menuName = "World Cricket/AI/Bowling Profile")]
    public sealed class BowlingAIProfile : ScriptableObject
    {
        [Range(0f, 1f)] public float yorkerFrequency = 0.18f;
        [Range(0f, 1f)] public float bouncerFrequency = 0.12f;
        [Range(0f, 1f)] public float wideLineFrequency = 0.08f;
        [Range(0f, 1f)] public float lineVariation = 0.25f;
        [Range(0f, 1f)] public float lengthVariation = 0.3f;
        [Range(0.1f, 1f)] public float decisionQuality = 0.75f;
    }
}
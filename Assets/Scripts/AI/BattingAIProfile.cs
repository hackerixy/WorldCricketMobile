using UnityEngine;

namespace WorldCricket
{
    [CreateAssetMenu(fileName = "BattingAIProfile", menuName = "World Cricket/AI/Batting Profile")]
    public sealed class BattingAIProfile : ScriptableObject
    {
        [Range(0.1f, 1f)] public float reactionSkill = 0.75f;
        [Range(0f, 1f)] public float aggression = 0.55f;
        [Range(0f, 1f)] public float loftPreference = 0.25f;
        [Range(0f, 1f)] public float advancePreference = 0.2f;
        [Range(0f, 0.5f)] public float aimError = 0.12f;
        [Range(0.1f, 1f)] public float contactRadius = 0.65f;
        [Range(0.05f, 0.5f)] public float reactionWindow = 0.16f;
    }
}
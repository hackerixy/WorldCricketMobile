using UnityEngine;

namespace WorldCricket
{
    [CreateAssetMenu(fileName = "FieldingUnitProfile", menuName = "World Cricket/Fielding/Unit Profile")]
    public sealed class FieldingUnitProfile : ScriptableObject
    {
        [Header("Movement")]
        [Range(2f, 9f)] public float runSpeed = 6.5f;
        [Range(1f, 8f)] public float acceleration = 4f;
        [Range(0.2f, 2f)] public float stoppingDistance = 0.8f;

        [Header("Fielding")]
        [Range(0.25f, 3f)] public float catchRadius = 1.1f;
        [Range(2f, 30f)] public float maximumCatchSpeed = 18f;
        [Range(0f, 1f)] public float catchingSkill = 0.8f;
        [Range(0.1f, 2f)] public float pickupRadius = 0.65f;
    }
}
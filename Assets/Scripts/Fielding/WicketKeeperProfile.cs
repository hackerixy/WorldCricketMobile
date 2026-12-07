using UnityEngine;

namespace WorldCricket
{
    [CreateAssetMenu(fileName = "WicketKeeperProfile", menuName = "World Cricket/Fielding/Wicket Keeper Profile")]
    public sealed class WicketKeeperProfile : ScriptableObject
    {
        [Range(0.5f, 5f)] public float reactionRadius = 2.2f;
        [Range(0.2f, 2f)] public float collectionRadius = 0.8f;
        [Range(0.1f, 2f)] public float takeHeight = 1.5f;
        [Range(0f, 1f)] public float catchingSkill = 0.9f;
        [Range(0.1f, 1f)] public float stumpingSpeed = 0.7f;
        [Range(0f, 1f)] public float gloveReachBonus = 0.2f;
    }
}
using UnityEngine;
namespace WorldCricket
{
    public enum PitchCondition { Green, HardFlat, DustyDry }

    /// <summary>Gameplay tuning coefficients; calibrate against reference deliveries before release.</summary>
    [CreateAssetMenu(fileName = "PitchProfile", menuName = "World Cricket/Physics/Pitch Profile")]
    public sealed class PitchProfile : ScriptableObject
    {
        [Header("Identity")]
        public string pitchName = "Hard and Flat";
        public PitchCondition condition = PitchCondition.HardFlat;

        [Header("Bounce")]
        [Range(0.1f, 1.5f)] public float restitution = 0.72f;
        [Range(0.1f, 2f)] public float bounceHeightMultiplier = 1f;
        [Range(0f, 1f)] public float bounceVariation = 0.05f;

        [Header("Surface")]
        [Range(0f, 2f)] public float friction = 0.45f;
        [Range(0f, 2f)] public float seamGrip = 0.5f;
        [Range(0f, 2f)] public float spinGrip = 0.8f;

        [Header("Deterioration")]
        [Range(0f, 1f)] public float maximumWear = 1f;
        [Range(0f, 1f)] public float bounceLossAtMaximumWear = 0.25f;
        [Range(0f, 2f)] public float spinIncreaseAtMaximumWear = 0.8f;
        [Range(0f, 2f)] public float seamChangeAtMaximumWear = 0.25f;
        [Range(0f, 2f)] public float roughnessAtMaximumWear = 1f;

        public float GetRestitution(float wear)
        {
            float w = NormalizedWear(wear);
            return Mathf.Clamp(restitution * bounceHeightMultiplier *
                (1f - w * bounceLossAtMaximumWear), 0.05f, 1.5f);
        }

        public float GetFriction(float wear)
        {
            return Mathf.Clamp01(friction + NormalizedWear(wear) * 0.25f);
        }

        public float GetSeamGrip(float wear)
        {
            return seamGrip * (1f + NormalizedWear(wear) * seamChangeAtMaximumWear);
        }

        public float GetSpinGrip(float wear)
        {
            return spinGrip * (1f + NormalizedWear(wear) * spinIncreaseAtMaximumWear);
        }

        public float GetRoughness(float wear)
        {
            return NormalizedWear(wear) * roughnessAtMaximumWear;
        }

        private float NormalizedWear(float wear)
        {
            return maximumWear <= 0f ? 0f : Mathf.Clamp01(wear / maximumWear);
        }

        private void OnValidate()
        {
            restitution = Mathf.Clamp(restitution, 0.1f, 1.5f);
            maximumWear = Mathf.Clamp01(maximumWear);
        }
    }
}
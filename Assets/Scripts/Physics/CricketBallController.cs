using System;
using UnityEngine;
namespace WorldCricket
{
    public enum SwingMode { None, Conventional, Reverse }
    public enum SpinDelivery { None, OffBreak, LegBreak, Googly, Doosra, CarromBall, Cutter }

    [RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
    public sealed class CricketBallController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Rigidbody body;
        [SerializeField] private PitchProfile pitchProfile;
        [SerializeField] private Collider pitchCollider;
        [SerializeField] private PitchWearMap pitchWearMap;
        [SerializeField] private MatchManager matchManager;

        [Header("Delivery")]
        [SerializeField, Range(40f, 160f)] private float speedKmh = 135f;
        [SerializeField] private Vector3 releaseDirection = new Vector3(0f, -0.02f, 1f);

        [Header("Swing")]
        public SwingMode swingMode = SwingMode.None;
        [SerializeField, Range(0f, 1f)] private float swingAmount = 0.25f;
        [SerializeField, Range(40f, 160f)] private float reverseSwingThresholdKmh = 125f;
        [SerializeField, Range(0f, 1f)] private float seamPresentation = 0.7f;

        [Header("Spin")]
        public SpinDelivery spinDelivery = SpinDelivery.None;
        [SerializeField, Range(0f, 4000f)] private float spinRpm = 1800f;
        [SerializeField, Range(0f, 1f)] private float spinAmount = 0.6f;

        [Header("Aerodynamics")]
        [SerializeField, Range(0f, 1f)] private float dragCoefficient = 0.32f;
        [SerializeField, Range(0f, 0.005f)] private float magnusCoefficient = 0.0005f;
        [SerializeField, Range(0f, 0.01f)] private float swingCoefficient = 0.002f;
        [SerializeField] private float airDensity = 1.225f;
        [SerializeField] private float ballRadiusMetres = 0.0365f;

        [Header("Pitch Response")]
        [SerializeField, Range(0f, 1f)] private float energyRetention = 0.82f;
        [SerializeField, Range(0f, 1f)] private float seamDeviation = 0.22f;
        [SerializeField, Range(0f, 1f)] private float spinDeviation = 0.35f;
        [SerializeField] private bool allowMultipleBounces;

        [Header("Debug")]
        [SerializeField] private bool enableAerodynamics = true;
        [SerializeField] private bool enableSwing = true;
        [SerializeField] private bool enableSpin = true;
        [SerializeField] private bool enableSeam = true;
        [SerializeField] private bool enablePitchWear = true;

        private bool hasBounced;
        private bool boundaryAwarded;
        private Vector3 previousVelocity;

        public bool HasBouncedSinceBatImpact { get { return hasBounced; } }
        public bool WasHitByBat { get; private set; }

        public event Action<Vector3> BallLaunched;
        public event Action<Vector3> PitchBounce;
        public event Action<Vector3> BatImpact;

        public Rigidbody Body { get { return body; } }
        public float SpeedKmh { get { return body == null ? 0f : body.velocity.magnitude * 3.6f; } }
        public Vector3 Velocity { get { return body == null ? Vector3.zero : body.velocity; } }

        private void Awake()
        {
            if (body == null) body = GetComponent<Rigidbody>();
            body.mass = 0.156f;
            body.useGravity = true;
            body.drag = 0f;
            body.angularDrag = 0.02f;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.maxAngularVelocity = 500f;
            previousVelocity = body.velocity;
        }

        private void FixedUpdate()
        {
            if (body.isKinematic) return;
            if (enableAerodynamics) ApplyAerodynamicForces();
            previousVelocity = body.velocity;
        }

        public void Configure(PitchProfile profile, MatchManager manager, PitchWearMap wearMap)
        {
            pitchProfile = profile;
            matchManager = manager;
            pitchWearMap = wearMap;
        }

        /// <summary>Applies per-delivery movement settings before launch.</summary>
        public void ConfigureBowling(
            SwingMode swing, float swingStrength,
            SpinDelivery spin, float rpm, float spinStrength)
        {
            swingMode = swing;
            swingAmount = Mathf.Clamp01(swingStrength);
            spinDelivery = spin;
            spinRpm = Mathf.Clamp(rpm, 0f, 4000f);
            spinAmount = Mathf.Clamp01(spinStrength);
        }

        public void Launch(Vector3 origin, Vector3 direction, float? overrideSpeedKmh = null)
        {
            transform.position = origin;
            hasBounced = false;
            boundaryAwarded = false;
            WasHitByBat = false;
            body.isKinematic = false;
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;

            float launchSpeed = (overrideSpeedKmh ?? speedKmh) / 3.6f;
            Vector3 dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : releaseDirection.normalized;
            body.velocity = dir * launchSpeed;
            ApplyReleaseSpin(dir);
            previousVelocity = body.velocity;
            BallLaunched?.Invoke(origin);
        }

        public void LaunchFromInspector()
        {
            Launch(transform.position, releaseDirection, speedKmh);
        }

        private void ApplyAerodynamicForces()
        {
            Vector3 velocity = body.velocity;
            float speed = velocity.magnitude;
            if (speed < 0.1f) return;

            float area = Mathf.PI * ballRadiusMetres * ballRadiusMetres;
            Vector3 dragAcceleration = -velocity.normalized *
                (0.5f * airDensity * dragCoefficient * area * speed * speed / body.mass);
            body.AddForce(dragAcceleration, ForceMode.Acceleration);

            if (enableSpin && magnusCoefficient > 0f)
            {
                Vector3 magnusDirection = Vector3.Cross(body.angularVelocity, velocity);
                if (magnusDirection.sqrMagnitude > 0.000001f)
                {
                    Vector3 magnusAcceleration = magnusDirection.normalized *
                        (magnusCoefficient * body.angularVelocity.magnitude * speed);
                    body.AddForce(magnusAcceleration, ForceMode.Acceleration);
                }
            }

            if (enableSwing && swingMode != SwingMode.None) ApplySwing(velocity, speed);
        }

        private void ApplySwing(Vector3 velocity, float speed)
        {
            float speedNowKmh = speed * 3.6f;
            bool reverseActive = swingMode == SwingMode.Reverse &&
                                 speedNowKmh >= reverseSwingThresholdKmh;
            Vector3 lateral = Vector3.Cross(velocity.normalized, Vector3.up).normalized;
            if (lateral.sqrMagnitude < 0.0001f) return;
            float sign = reverseActive ? -1f : 1f;
            float seamFactor = Mathf.Lerp(0.5f, 1.5f, seamPresentation);
            Vector3 acceleration = lateral * sign * swingAmount *
                swingCoefficient * seamFactor * speed * speed;
            body.AddForce(acceleration, ForceMode.Acceleration);
        }

        private void ApplyReleaseSpin(Vector3 direction)
        {
            if (!enableSpin || spinDelivery == SpinDelivery.None) return;
            Vector3 axis;
            Vector3 side = Vector3.Cross(direction, Vector3.up).normalized;
            if (side.sqrMagnitude < 0.0001f) side = transform.right;
            switch (spinDelivery)
            {
                case SpinDelivery.OffBreak: axis = side; break;
                case SpinDelivery.LegBreak: axis = -side; break;
                case SpinDelivery.Googly: axis = side; break;
                case SpinDelivery.Doosra: axis = -side; break;
                case SpinDelivery.CarromBall: axis = Vector3.up; break;
                case SpinDelivery.Cutter: axis = direction; break;
                default: axis = Vector3.zero; break;
            }
            body.angularVelocity = axis.normalized * (spinRpm * Mathf.PI * 2f / 60f * spinAmount);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (pitchCollider != null && collision.collider != pitchCollider) return;
            if (pitchCollider == null && !collision.collider.CompareTag("Pitch")) return;
            if (hasBounced && !allowMultipleBounces) return;
            if (pitchProfile == null) return;

            hasBounced = true;
            ContactPoint contact = collision.GetContact(0);
            Vector3 normal = contact.normal.normalized;
            Vector3 incoming = previousVelocity.sqrMagnitude > 0.001f ? previousVelocity : body.velocity;

            float wear = 0f;
            if (enablePitchWear)
            {
                if (pitchWearMap != null) wear = pitchWearMap.RegisterImpact(contact.point);
                if (matchManager != null) matchManager.RegisterPitchImpact(contact.point);
            }

            float restitution = pitchProfile.GetRestitution(wear);
            float friction = pitchProfile.GetFriction(wear);
            float normalVelocity = Vector3.Dot(incoming, normal);
            Vector3 tangentVelocity = incoming - normal * normalVelocity;
            float outgoingNormal = Mathf.Abs(normalVelocity) * restitution * energyRetention;
            Vector3 outgoingTangent = tangentVelocity * (1f - friction);
            Vector3 outgoing = outgoingTangent + normal * outgoingNormal;

            if (enableSeam)
            {
                Vector3 seamDirection = Vector3.Cross(normal, outgoing).normalized;
                outgoing += seamDirection * seamDeviation * pitchProfile.GetSeamGrip(wear);
            }
            if (enableSpin && spinDelivery != SpinDelivery.None)
            {
                Vector3 turnDirection = Vector3.Cross(body.angularVelocity, normal).normalized;
                outgoing += turnDirection * spinDeviation * pitchProfile.GetSpinGrip(wear);
            }

            body.velocity = outgoing;
            previousVelocity = outgoing;
            PitchBounce?.Invoke(contact.point);
        }

        /// <summary>Applies a resolved bat strike. Exit speed is in metres per second.</summary>
        public void ApplyBatImpact(Vector3 horizontalDirection, float exitSpeed, float loftAngleDegrees)
        {
            Vector3 flat = Vector3.ProjectOnPlane(horizontalDirection, Vector3.up).normalized;
            if (flat.sqrMagnitude < 0.0001f) flat = transform.forward;
            float angle = Mathf.Clamp(loftAngleDegrees, -5f, 75f) * Mathf.Deg2Rad;
            Vector3 launch = flat * Mathf.Cos(angle) + Vector3.up * Mathf.Sin(angle);
            body.isKinematic = false;
            hasBounced = false;
            boundaryAwarded = false;
            WasHitByBat = true;
            body.velocity = launch.normalized * Mathf.Max(0f, exitSpeed);
            previousVelocity = body.velocity;
            BatImpact?.Invoke(transform.position);
        }

        public bool TryRegisterBoundary()
        {
            if (boundaryAwarded) return false;
            boundaryAwarded = true;
            return true;
        }

        public void Stop()
        {
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(transform.position, Velocity * 0.15f);
        }
    }
}
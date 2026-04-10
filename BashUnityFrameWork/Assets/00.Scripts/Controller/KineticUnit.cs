using UnityEngine;
using BashUnityFrameWork.ScriptableObjects;

namespace BashUnityFrameWork.Controller
{
    [RequireComponent(typeof(Rigidbody))]
    public class KineticUnit : MonoBehaviour
    {
        [Header("Stats")]
        public StatAttribute StrStat;
        public StatAttribute DexStat;
        public StatAttribute HpStat;
        public StatAttribute MassStat;

        [Header("Physics")]
        public float DragCoeff = 0.1f;
        public float SleepThreshold = 0.05f;

        private Rigidbody rb;
        public Rigidbody Rigidbody => rb;

        // Possession-like properties for the Commander
        public bool IsPossessed { get; private set; }
        public bool IsSettled => rb != null && rb.linearVelocity.sqrMagnitude < (SleepThreshold * SleepThreshold);

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            ConfigureXZPhysics();
        }

        private void ConfigureXZPhysics()
        {
            // Lock Y position and X/Z rotation to ensure movement on X-Z plane
            rb.constraints = RigidbodyConstraints.FreezePositionY | 
                             RigidbodyConstraints.FreezeRotationX | 
                             RigidbodyConstraints.FreezeRotationZ;

            // Use ContinuousDynamic for high-speed flicking/strikes
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        public void OnPossess()
        {
            IsPossessed = true;
            // Visual feedback (e.g., selection outline) can be triggered here
        }

        public void OnUnpossess()
        {
            IsPossessed = false;
        }

        public void ApplyImpulse(Vector3 impulse)
        {
            // Applying impulse on X-Z plane
            Vector3 finalImpulse = new Vector3(impulse.x, 0, impulse.z);
            rb.AddForce(finalImpulse, ForceMode.Impulse);
        }

        public void ForceSettle()
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Real-time stat sync
        private void FixedUpdate()
        {
            if (MassStat != null)
                rb.mass = MassStat.Current;

            // DEX based active drag can be applied here when the turn logic dictates
            if (IsPossessed)
            {
                // Logic for active braking or aim stabilization
            }
        }
    }
}

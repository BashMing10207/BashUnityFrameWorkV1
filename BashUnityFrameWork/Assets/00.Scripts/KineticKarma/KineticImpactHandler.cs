using UnityEngine;
using BashUnityFrameWork.Health;
using BashUnityFrameWork.Combat;

namespace KineticKarma
{
    [RequireComponent(typeof(KineticUnit))]
    public class KineticImpactHandler : MonoBehaviour, IReactive
    {
        [Header("V-V Thresholds")]
        public float StrikeThreshold = 5.0f; 
        public float ContactForceMultiplier = 0.5f;

        private KineticUnit unit;
        private HealthModule health;

        private void Awake()
        {
            unit = GetComponent<KineticUnit>();
            health = GetComponent<HealthModule>();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var otherUnit = collision.gameObject.GetComponent<KineticUnit>();
            
            Vector2 relVel = collision.relativeVelocity;
            float speed = relVel.magnitude;

            ImpactData data = new ImpactData
            {
                Attacker = collision.gameObject,
                Victim = gameObject,
                RelativeVelocity = relVel,
                HitPoint = collision.GetContact(0).point,
                Normal = collision.GetContact(0).normal,
                MassA = otherUnit != null ? otherUnit.Rigidbody2D.mass : 1.0f,
                MassB = unit.Rigidbody2D.mass,
                IsStrike = speed >= StrikeThreshold
            };

            OnPhysicalImpact(data);

            if (data.IsStrike)
            {
                HandleStrike(data);
            }
            else
            {
                if (otherUnit != null)
                {
                    HandleContact(data, otherUnit);
                }
            }
        }

        public void OnPhysicalImpact(ImpactData data)
        {
            Debug.Log($"Impact on {gameObject.name}: Speed={data.RelativeVelocity.magnitude:F2}, Strike={data.IsStrike}");
        }

        public void OnChemicalReaction(InteractionTag tag, float intensity)
        {
        }

        private void HandleStrike(ImpactData data)
        {
            if (health == null) return;

            float impulse = data.MassA * data.RelativeVelocity.magnitude;
            float damage = impulse * 0.5f;

            // Map 2D normal/point back to 3D for DamageInfo if needed, or keep as is if DamageInfo supports 2D
            // DamageInfo usually uses Vector3
            DamageInfo info = new DamageInfo
            {
                Attacker = data.Attacker,
                Victim = gameObject,
                DamageA = damage,
                DamageB = damage,
                Amount = damage,
                DamageType = "Strike",
                Part = BodyPart.Torso,
                PartMultiplier = 1.0f,
                HitPoint = new Vector3(data.HitPoint.x, transform.position.y, data.HitPoint.y),
                HitDirection = new Vector3(-data.Normal.x, 0, -data.Normal.y),
                Knockback = new Vector3(-data.Normal.x, 0, -data.Normal.y) * (impulse * 0.8f) 
            };

            health.TakeDamage(info);
        }

        private void HandleContact(ImpactData data, KineticUnit otherUnit)
        {
            if (otherUnit.IsPossessed)
            {
                if (InteractionManager.Instance != null)
                {
                    InteractionManager.Instance.ShowInteractionMenu(otherUnit, unit);
                }
            }
            else if (unit.IsPossessed)
            {
                if (InteractionManager.Instance != null)
                {
                    InteractionManager.Instance.ShowInteractionMenu(unit, otherUnit);
                }
            }
        }
    }
}

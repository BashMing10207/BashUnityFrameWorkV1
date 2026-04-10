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

        private void OnCollisionEnter(Collision collision)
        {
            var otherUnit = collision.gameObject.GetComponent<KineticUnit>();
            
            Vector3 relVel = collision.relativeVelocity;
            float speed = relVel.magnitude;

            ImpactData data = new ImpactData
            {
                Attacker = collision.gameObject,
                Victim = gameObject,
                RelativeVelocity = relVel,
                HitPoint = collision.GetContact(0).point,
                Normal = collision.GetContact(0).normal,
                MassA = otherUnit != null ? otherUnit.Rigidbody.mass : 1.0f,
                MassB = unit.Rigidbody.mass,
                IsStrike = speed >= StrikeThreshold
            };

            OnPhysicalImpact(data);

            if (data.IsStrike)
            {
                HandleStrike(data);
            }
            else
            {
                // Both units must be KineticUnits to interact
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
            // Already implemented in TagReactionHandler
        }

        private void HandleStrike(ImpactData data)
        {
            if (health == null) return;

            float impulse = data.MassA * data.RelativeVelocity.magnitude;
            float damage = impulse * 0.5f;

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
                HitPoint = data.HitPoint,
                HitDirection = -data.Normal,
                Knockback = -data.Normal * (impulse * 0.8f) 
            };

            health.TakeDamage(info);
        }

        private void HandleContact(ImpactData data, KineticUnit otherUnit)
        {
            // If this unit is the "actor" (possessor) and hits a target in contact mode
            if (otherUnit.IsPossessed)
            {
                // The possessed unit is hitting this unit (the victim)
                if (InteractionManager.Instance != null)
                {
                    InteractionManager.Instance.ShowInteractionMenu(otherUnit, unit);
                }
            }
            else if (unit.IsPossessed)
            {
                // This unit is hitting the other unit
                if (InteractionManager.Instance != null)
                {
                    InteractionManager.Instance.ShowInteractionMenu(unit, otherUnit);
                }
            }
        }
    }
}

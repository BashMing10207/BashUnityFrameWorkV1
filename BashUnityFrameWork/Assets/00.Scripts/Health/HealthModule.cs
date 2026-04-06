using UnityEngine;
using UnityEngine.Events;
using BashUnityFrameWork.Events;
using BashUnityFrameWork.Combat;
using BashUnityFrameWork.ScriptableObjects;
using BashUnityFrameWork.Interfaces;
using BashUnityFrameWork.Physics;

namespace BashUnityFrameWork.Health
{
    [AddComponentMenu("Framework/Health/HealthModule")]
    public class HealthModule : MonoBehaviour, IDamageable
    {
        public DamageEventChannel DamageChannel;
        public StatAttribute HPAttribute;
        [Tooltip("Optional damage-type resistance table (multipliers)")]
        public DamageTypeResistance Resistances;

        [Header("Knockback / Mass")]
        [Tooltip("Victim mass used to scale knockback when no Rigidbody is present")]
        public float Mass = 1f;
        [Tooltip("Extra multiplier applied to incoming knockback")]
        public float KnockbackMultiplier = 1f;

        public UnityEvent OnDeath;
        [Header("Logging")]
        public bool LogDamageToFile = false;

        void OnEnable()
        {
            if (DamageChannel != null) DamageChannel.OnRaised.AddListener(HandleDamage);
        }

        void OnDisable()
        {
            if (DamageChannel != null) DamageChannel.OnRaised.RemoveListener(HandleDamage);
        }

        private void HandleDamage(DamageInfo info)
        {
            if (info.Victim != gameObject) return;
            TakeDamage(info);
        }

        public void TakeDamage(DamageInfo info)
        {
            if (HPAttribute == null) return;

            // Resolve armor penetration: combine hitbox resistance + victim armor for that body part
            float armorPenRes = info.PenetrationResistance;
            var armor = GetComponent<Armor>();
            if (armor != null)
            {
                armorPenRes += armor.GetPenetrationResistance(info.Part);
            }

            // Compute final damage from A..B, part multiplier and penetration effect
            float finalDamage = DamageProcessor.ComputeFinalDamage(info.DamageA, info.DamageB, info.PartMultiplier, info.PenetrationPower, armorPenRes);

            // Apply damage type resistances (SO)
            float applied = DamageProcessor.ApplyResistances(finalDamage, info.DamageType, Resistances);

            // Apply armor flat damage multiplier if present (e.g., plate reduces by 0.8 on torso)
            if (armor != null)
            {
                float partMult = armor.GetDamageMultiplier(info.Part);
                applied *= partMult;

                // degrade armor by portion of applied damage (configurable heuristic)
                float remaining = armor.ApplyDamageToPart(info.Part, applied * 0.5f);
                if (remaining <= 0f)
                {
                    Debug.Log($"Armor: Part {info.Part} on {gameObject.name} destroyed");
                }
            }

            HPAttribute.Modify(-applied);

            // optional file logging
            if (LogDamageToFile)
            {
                try
                {
                    var line = $"Victim={gameObject.name}, Attacker={(info.Attacker!=null?info.Attacker.name:"null")}, Part={info.Part}, Damage={applied:F2}, RemainingHP={HPAttribute.Current:F2}, Type={info.DamageType}";
                    // fire-and-forget async write to avoid blocking main thread
                    _ = BashUnityFrameWork.Utils.DamageLogger.LogDamageAsync(line);
                }
                catch { }
            }

            // apply knockback scaled by applied damage and victim mass
            if (info.Knockback.sqrMagnitude > 0.00001f)
            {
                float victimMass = Mass;
                var rb = GetComponent<Rigidbody>();
                if (rb != null) victimMass = rb.mass;

                // scale knockback by applied damage proportionally
                Vector3 baseKb = info.Knockback.normalized * (applied);
                Vector3 adj = DamageProcessor.AdjustKnockback(baseKb, victimMass, KnockbackMultiplier);

                if (rb != null)
                {
                    rb.AddForce(adj, ForceMode.Impulse);
                }
                else
                {
                    var kr = GetComponent<KnockbackReceiver>();
                    if (kr == null)
                    {
                        kr = gameObject.AddComponent<KnockbackReceiver>();
                    }
                    kr.AddImpulse(adj);
                }
            }

            if (HPAttribute.Current <= 0f)
            {
                OnDeath?.Invoke();
            }
        }
    }
}

using UnityEngine;

namespace BashUnityFrameWork.Combat
{
    public static class DamageProcessor
    {
        // Apply damage type multiplier from Resistances (if provided)
        public static float ApplyResistances(float baseAmount, string damageType, DamageTypeResistance resistances)
        {
            if (resistances == null) return baseAmount;
            float mult = resistances.GetMultiplier(damageType);
            return baseAmount * mult;
        }

        // Compute final damage from A..B range and part multiplier and penetration effect
        public static float ComputeFinalDamage(float damageA, float damageB, float partMultiplier, float penetrationPower, float penetrationResistance)
        {
            float raw = Random.Range(damageA, damageB);
            float penEffect = 1f;
            if (penetrationPower > 0f || penetrationResistance > 0f)
            {
                penEffect = penetrationPower / (penetrationResistance + penetrationPower);
            }
            return raw * partMultiplier * penEffect;
        }

        // Adjust knockback by victim mass and optional multiplier. Prevent division by zero.
        public static Vector3 AdjustKnockback(Vector3 knockback, float victimMass, float multiplier)
        {
            float m = Mathf.Max(0.0001f, victimMass);
            return knockback / m * multiplier;
        }
    }
}

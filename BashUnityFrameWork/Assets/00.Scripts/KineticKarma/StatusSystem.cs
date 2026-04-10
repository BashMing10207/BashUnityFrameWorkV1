using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace KineticKarma
{
    public enum StatusPriority
    {
        P0_Identity,
        P1_Additive,
        P2_Multiplicative,
        P3_Override,
        P4_Decay
    }

    public abstract class StatusEffect : ScriptableObject
    {
        public string EffectName;
        public StatusPriority Priority;
        public int DurationTurns = 1;

        public abstract void Apply(ref float value);
    }

    [CreateAssetMenu(fileName = "Adrenaline", menuName = "KineticKarma/Effects/Adrenaline")]
    public class MultiplierEffect : StatusEffect
    {
        public float Multiplier = 1.5f;
        public override void Apply(ref float value)
        {
            if (Priority == StatusPriority.P2_Multiplicative) value *= Multiplier;
        }
    }

    [CreateAssetMenu(fileName = "Overload", menuName = "KineticKarma/Effects/Overload")]
    public class AdditiveEffect : StatusEffect
    {
        public float AddAmount = 20.0f;
        public override void Apply(ref float value)
        {
            if (Priority == StatusPriority.P1_Additive) value += AddAmount;
        }
    }

    public class StatusManager : MonoBehaviour
    {
        public List<StatusEffect> ActiveEffects = new List<StatusEffect>();

        public float ProcessStat(float baseValue)
        {
            float result = baseValue;
            
            // Priority Pipeline: P0 to P4
            var sorted = ActiveEffects.OrderBy(e => e.Priority).ToList();
            foreach (var effect in sorted)
            {
                effect.Apply(ref result);
            }
            
            return result;
        }

        public void Tick()
        {
            foreach (var effect in ActiveEffects.ToList())
            {
                effect.DurationTurns--;
                if (effect.DurationTurns <= 0) ActiveEffects.Remove(effect);
            }
        }
    }
}

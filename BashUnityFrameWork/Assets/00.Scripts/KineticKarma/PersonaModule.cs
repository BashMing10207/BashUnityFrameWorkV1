using UnityEngine;
using System.Collections.Generic;

namespace KineticKarma
{
    [System.Serializable]
    public struct BigFive
    {
        public float Openness;
        public float Conscientiousness;
        public float Extraversion;
        public float Agreeableness;
        public float Neuroticism;
    }

    public class PersonaModule : MonoBehaviour
    {
        [Header("Core Personality")]
        public BigFive Personality;

        [Header("Dynamic Preferences")]
        [Tooltip("Pluggable preferences (e.g., 'Machine': 0.5, 'Fire': -0.2)")]
        public Dictionary<string, float> PreferenceMap = new Dictionary<string, float>();

        [Header("Psychic State")]
        public float Stress = 0f;
        public float MentalStability = 1.0f;

        private void Start()
        {
            // Initialization: ensure stability is based on WIS or some stat
        }

        /// <summary>
        /// Calculates the Aim Noise based on Stress and Neuroticism.
        /// Higher Noise means the aim line shakes more.
        /// </summary>
        public float GetAimNoiseIntensity()
        {
            // Formula: Noise = Stress * (1 + Neuroticism) / MentalStability
            float noise = Stress * (1.0f + Personality.Neuroticism) / Mathf.Max(0.1f, MentalStability);
            return Mathf.Clamp(noise, 0f, 5.0f);
        }

        public void AddStress(float amount)
        {
            Stress += amount;
        }

        public void AddPreference(string key, float weight)
        {
            if (PreferenceMap.ContainsKey(key)) PreferenceMap[key] = weight;
            else PreferenceMap.Add(key, weight);
        }

        /// <summary>
        /// Calculates current "Condition Factor" to multiply with STR/DEX.
        /// </summary>
        public float GetConditionFactor()
        {
            // Base Condition is 1.0. Stress and instability reduce it.
            float factor = 1.0f - (Stress * 0.1f);
            return Mathf.Clamp(factor, 0.2f, 1.2f); // Max 1.2 with buffs, min 0.2
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace BashUnityFrameWork.Combat
{
    [CreateAssetMenu(fileName = "DamageTypeResistance", menuName = "Framework/Combat/DamageTypeResistance")]
    public class DamageTypeResistance : ScriptableObject
    {
        [System.Serializable]
        public struct Entry
        {
            public string DamageType;
            [Tooltip("Multiplier applied to incoming damage. 1 = normal, 0.5 = half damage, 2 = double damage")]
            public float Multiplier;
        }

        public List<Entry> Entries = new List<Entry>();

        public float GetMultiplier(string damageType)
        {
            if (string.IsNullOrEmpty(damageType)) return 1f;
            for (int i = 0; i < Entries.Count; i++)
            {
                if (Entries[i].DamageType == damageType) return Entries[i].Multiplier;
            }
            return 1f;
        }
    }
}

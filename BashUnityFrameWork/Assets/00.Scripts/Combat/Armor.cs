using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace BashUnityFrameWork.Combat
{
    [AddComponentMenu("Framework/Combat/Armor")]
    public class Armor : MonoBehaviour
    {
        [System.Serializable]
        public struct Entry
        {
            public BodyPart Part;
            [Tooltip("Penetration resistance value for this body part")]
            public float PenetrationResistance;
            [Tooltip("Flat damage reduction multiplier (0..1)")]
            public float DamageMultiplier;
            [Header("Durability")]
            public float DurabilityMax;
            public float CurrentDurability;
        }

        public List<Entry> Entries = new List<Entry>();

        [Header("Break Visuals / Drops")]
        public GameObject BreakEffectPrefab;
        public List<GameObject> DropPrefabs = new List<GameObject>();

        public UnityEvent OnBreak;

        // Apply damage to armor on the specified part. Returns remaining durability after applying.
        public float ApplyDamageToPart(BodyPart part, float amount)
        {
            for (int i = 0; i < Entries.Count; i++)
            {
                if (Entries[i].Part != part) continue;
                var e = Entries[i];
                float prev = e.CurrentDurability;
                e.CurrentDurability -= amount;
                if (e.CurrentDurability < 0f) e.CurrentDurability = 0f;
                Entries[i] = e;

                // if armor just broke, spawn visuals and drop items
                if (prev > 0f && e.CurrentDurability <= 0f)
                {
                    HandleBreak(part);
                }

                return e.CurrentDurability;
            }
            return 0f;
        }

        private void HandleBreak(BodyPart part)
        {
            Debug.Log($"Armor: Part {part} on {gameObject.name} broken.");

            if (BreakEffectPrefab != null)
            {
                var go = Instantiate(BreakEffectPrefab, transform.position, Quaternion.identity);
                var ps = go.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    Destroy(go, ps.main.duration + ps.main.startLifetime.constantMax);
                }
                else Destroy(go, 5f);
            }

            // drop attached prefabs
            for (int i = 0; i < DropPrefabs.Count; i++)
            {
                if (DropPrefabs[i] == null) continue;
                Instantiate(DropPrefabs[i], transform.position + Random.insideUnitSphere * 0.3f, Quaternion.identity);
            }

            OnBreak?.Invoke();
        }

        public float GetPenetrationResistance(BodyPart part)
        {
            for (int i = 0; i < Entries.Count; i++)
            {
                if (Entries[i].Part == part) return Entries[i].PenetrationResistance;
            }
            return 0f;
        }

        public float GetDamageMultiplier(BodyPart part)
        {
            for (int i = 0; i < Entries.Count; i++)
            {
                if (Entries[i].Part == part) return Entries[i].DamageMultiplier;
            }
            return 1f;
        }
    }
}

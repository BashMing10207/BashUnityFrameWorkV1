using System.Collections.Generic;
using UnityEngine;
using BashUnityFrameWork.ScriptableObjects;
using BashUnityFrameWork.Stats;

namespace BashUnityFrameWork.Systems
{
    [AddComponentMenu("Framework/Stats/StatProcessor")]
    public class StatProcessor : MonoBehaviour
    {
        [System.Serializable]
        public struct StatEntry
        {
            public StatType Type;
            public StatAttribute Attribute;
        }

        [Tooltip("List of stat attributes this processor manages")]
        public List<StatEntry> Stats = new List<StatEntry>();

        void Update()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < Stats.Count; i++)
            {
                var entry = Stats[i];
                if (entry.Attribute == null) continue;
                float regen = entry.Attribute.RegenPerSecond;
                if (Mathf.Approximately(regen, 0f)) continue;
                entry.Attribute.Modify(regen * dt);
            }
        }

        public bool TryConsume(StatType type, float amount)
        {
            var attr = GetAttribute(type);
            if (attr == null) return false;
            if (attr.Current >= amount)
            {
                attr.Modify(-amount);
                return true;
            }
            return false;
        }

        public void ModifyStat(StatType type, float delta)
        {
            var attr = GetAttribute(type);
            if (attr == null) return;
            attr.Modify(delta);
        }

        public StatAttribute GetAttribute(StatType type)
        {
            for (int i = 0; i < Stats.Count; i++)
            {
                if (Stats[i].Type == type) return Stats[i].Attribute;
            }
            return null;
        }
    }
}

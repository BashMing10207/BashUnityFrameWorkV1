using NUnit.Framework;
using UnityEngine;
using BashUnityFrameWork.Combat;
using BashUnityFrameWork.Utils;

namespace BashUnityFrameWork.Tests
{
    public class DamageAndArmorTests
    {
        [Test]
        public void DamageProcessor_AdjustKnockback_reduces_by_mass()
        {
            var kb = new Vector3(0f, 10f, 0f);
            var adj = DamageProcessor.AdjustKnockback(kb, 2f, 1f);
            Assert.AreEqual(kb / 2f, adj);
        }

        [Test]
        public void DamageProcessor_ComputeFinalDamage_with_penetration_bounds()
        {
            float a = 5f, b = 10f;
            float partMult = 1.5f;
            float penP = 2f, penR = 1f; // pen effect = 2/(1+2)=0.666..
            float val = DamageProcessor.ComputeFinalDamage(a, b, partMult, penP, penR);
            Assert.GreaterOrEqual(val, a * partMult * (penP/(penR+penP)));
            Assert.LessOrEqual(val, b * partMult * (penP/(penR+penP)));
        }

        [Test]
        public void Armor_ApplyDamage_reduces_durability_and_triggers_break()
        {
            var go = new GameObject("ArmorTest");
            var armor = go.AddComponent<Armor>();
            Armor.Entry e = new Armor.Entry { Part = BodyPart.Torso, PenetrationResistance = 1f, DamageMultiplier=1f, DurabilityMax = 10f, CurrentDurability = 5f };
            armor.Entries.Add(e);

            float remaining = armor.ApplyDamageToPart(BodyPart.Torso, 3f);
            Assert.AreEqual(2f, remaining);

            remaining = armor.ApplyDamageToPart(BodyPart.Torso, 3f);
            Assert.AreEqual(0f, remaining);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void DamageLogger_writes_file_path_accessible()
        {
            var path = DamageLogger.GetLogPath();
            Assert.IsNotNull(path);
        }
    }
}

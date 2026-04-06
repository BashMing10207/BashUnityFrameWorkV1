using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace BashUnityFrameWork.Tests.Editor
{
    public class DamageArmorKnockbackTests
    {
        [Test]
        public void DamageProcessor_ResistancesAndDeterministicCompute()
        {
            // Test ApplyResistances
            var resist = ScriptableObject.CreateInstance<BashUnityFrameWork.Combat.DamageTypeResistance>();
            resist.Entries.Add(new BashUnityFrameWork.Combat.DamageTypeResistance.Entry { DamageType = "fire", Multiplier = 0.5f });
            float baseAmount = 100f;
            float applied = BashUnityFrameWork.Combat.DamageProcessor.ApplyResistances(baseAmount, "fire", resist);
            Assert.AreEqual(50f, applied, 1e-5f);

            // Deterministic compute: set damageA==damageB to avoid randomness
            float dmg = BashUnityFrameWork.Combat.DamageProcessor.ComputeFinalDamage(10f, 10f, 1f, 0f, 0f);
            Assert.AreEqual(10f, dmg, 1e-4f);

            // Penetration effect: if penetrationPower > 0 and resistance > 0
            float dmgPen = BashUnityFrameWork.Combat.DamageProcessor.ComputeFinalDamage(10f, 10f, 1f, 10f, 5f);
            // penEffect = 10 / (5+10) = 0.666...
            Assert.That(dmgPen, Is.InRange(6.6f, 6.8f));
        }

        [Test]
        public void Armor_ApplyDamageAndBreakEvent()
        {
            var go = new GameObject("armor-test");
            var armor = go.AddComponent<BashUnityFrameWork.Combat.Armor>();

            var entry = new BashUnityFrameWork.Combat.Armor.Entry
            {
                Part = BashUnityFrameWork.Combat.BodyPart.Head,
                PenetrationResistance = 5f,
                DamageMultiplier = 0.5f,
                DurabilityMax = 10f,
                CurrentDurability = 10f
            };
            armor.Entries.Add(entry);

            bool broke = false;
            armor.OnBreak.AddListener(() => broke = true);

            var remaining = armor.ApplyDamageToPart(BashUnityFrameWork.Combat.BodyPart.Head, 4f);
            Assert.AreEqual(6f, remaining, 1e-4f);
            Assert.IsFalse(broke);

            remaining = armor.ApplyDamageToPart(BashUnityFrameWork.Combat.BodyPart.Head, 10f);
            Assert.AreEqual(0f, remaining, 1e-4f);
            Assert.IsTrue(broke);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void KnockbackReceiver_AddImpulse_UpdatesVelocityField()
        {
            var go = new GameObject("knockback-test");
            var cc = go.AddComponent<CharacterController>();
            var kr = go.AddComponent<BashUnityFrameWork.Physics.KnockbackReceiver>();

            var impulse = new Vector3(1f, 2f, 3f);
            kr.AddImpulse(impulse);

            // velocity is a private field; inspect via reflection
            var t = kr.GetType();
            var velField = t.GetField("velocity", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(velField);
            var vel = (Vector3)velField.GetValue(kr);
            Assert.AreEqual(impulse, vel);

            // call Update via reflection to apply drag; velocity should reduce
            var updateMethod = t.GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(updateMethod);
            updateMethod.Invoke(kr, null);
            var velAfter = (Vector3)velField.GetValue(kr);
            Assert.IsTrue(velAfter.magnitude <= vel.magnitude + 1e-6f);

            Object.DestroyImmediate(go);
        }
    }
}

using NUnit.Framework;
using UnityEngine;

namespace BashUnityFrameWork.Tests.Editor
{
    public class DamageProcessorArmorEdgeTests
    {
        [Test]
        public void ComputeFinalDamage_ZeroRange_ReturnsA()
        {
            Random.InitState(12345);
            float a = 5f;
            float b = 5f;
            float result = BashUnityFrameWork.Combat.DamageProcessor.ComputeFinalDamage(a, b, 1f, 0f, 0f);
            Assert.AreEqual(5f, result, 1e-5f);
        }

        [Test]
        public void AdjustKnockback_WithZeroMass_DoesNotThrow()
        {
            var kb = new Vector3(2f, 0f, 0f);
            var adjusted = BashUnityFrameWork.Combat.DamageProcessor.AdjustKnockback(kb, 0f, 1f);
            Assert.IsTrue(float.IsFinite(adjusted.x));
            Assert.IsFalse(float.IsInfinity(adjusted.x));
        }

        [Test]
        public void Armor_GetFunctions_Defaults_WhenMissingPart()
        {
            var go = new GameObject("armor-edge");
            var armor = go.AddComponent<BashUnityFrameWork.Combat.Armor>();

            // no entries added
            var pen = armor.GetPenetrationResistance(BashUnityFrameWork.Combat.BodyPart.Torso);
            var mult = armor.GetDamageMultiplier(BashUnityFrameWork.Combat.BodyPart.Torso);

            Assert.AreEqual(0f, pen);
            Assert.AreEqual(1f, mult);

            Object.DestroyImmediate(go);
        }
    }
}

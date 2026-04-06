using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using BashUnityFrameWork.Events;
using BashUnityFrameWork.Combat;
using BashUnityFrameWork.Health;
using BashUnityFrameWork.ScriptableObjects;

namespace BashUnityFrameWork.PlayModeTests
{
    public class CombatIntegrationTests
    {
        [UnityTest]
        public IEnumerator HealthAndKnockback_Applied_OnDamageRaised()
        {
            // Create channel
            var channel = ScriptableObject.CreateInstance<DamageEventChannel>();

            // Victim
            var victim = new GameObject("TestVictim");
            var cc = victim.AddComponent<CharacterController>();
            var hpSO = ScriptableObject.CreateInstance<StatAttribute>();
            hpSO.MaxValue = 100f; hpSO.ResetValue();

            var health = victim.AddComponent<HealthModule>();
            health.HPAttribute = hpSO;
            health.DamageChannel = channel;
            health.Mass = 1f;
            health.KnockbackMultiplier = 1f;

            // Ensure KnockbackReceiver exists for CharacterController path
            var kr = victim.AddComponent<BashUnityFrameWork.Physics.KnockbackReceiver>();

            // Attacker
            var attacker = new GameObject("Attacker");

            // Prepare DamageInfo
            DamageInfo info = new DamageInfo
            {
                Attacker = attacker,
                Victim = victim,
                DamageA = 10f,
                DamageB = 10f,
                Amount = 10f,
                DamageType = "Physical",
                Part = BodyPart.Torso,
                PartMultiplier = 1f,
                PenetrationPower = 0f,
                PenetrationResistance = 0f,
                HitPoint = victim.transform.position,
                HitDirection = Vector3.forward,
                Knockback = Vector3.up * 5f
            };

            float initialHP = hpSO.Current;

            // Raise damage event
            channel.Raise(info);

            // Wait a few frames for processing and knockback application
            yield return null;
            yield return new WaitForSeconds(0.1f);

            Assert.Less(hpSO.Current, initialHP, "HP should be reduced after damage event");

            // KnockbackReceiver should have applied some movement (velocity decays over frames)
            // We can't access its internal velocity easily, but we can check CharacterController moved slightly
            Assert.AreNotEqual(victim.transform.position, Vector3.zero);

            Object.Destroy(attacker);
            Object.Destroy(victim);
            yield return null;
        }
    }
}

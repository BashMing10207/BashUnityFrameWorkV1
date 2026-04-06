using UnityEngine;
using BashUnityFrameWork.Events;
using BashUnityFrameWork.Combat;

namespace BashUnityFrameWork.Combat
{
    [AddComponentMenu("Framework/Combat/Hitbox")]
    public class Hitbox : MonoBehaviour
    {
        [Header("Event")]
        public DamageEventChannel Channel;

        [Header("Owner")]
        [Tooltip("Owner (attacker) - if null, this GameObject is used")]
        public GameObject Owner;

        [Header("Filtering")]
        public LayerMask VictimLayerMask = ~0;
        public string[] VictimTags = new string[0];

        [Header("Body Part / Damage")]
        public BodyPart Part = BodyPart.Torso;
        public float PartMultiplier = 1f; // head:2, leg:0.2 etc.
        public float DamageA = 8f;
        public float DamageB = 12f;
        [Tooltip("Damage type string, used for resistances")]
        public string DamageType = "Physical";
        [Tooltip("Upward bias added to knockback direction (0..1)")]
        [Range(0f, 1f)]
        public float UpBias = 0.35f;

        [Header("Visuals / Debug")]
        public GameObject HitEffectPrefab;
        public bool DebugDrawKnockback = true;
        public Color DebugKnockbackColor = Color.magenta;
        public float DebugDrawDuration = 1f;
        [Tooltip("How much penetration power this hit has (weapon-dependent)")]
        public float PenetrationPower = 0f;
        [Tooltip("Additional resistance for the hitbox (armor/cover) can be set per hitbox)")]
        public float PenetrationResistance = 0f;

        [Header("Knockback")]
        public float KnockbackScale = 1f;

        void OnTriggerEnter(Collider other)
        {
            ProcessHit(other.gameObject, other, other.ClosestPoint(transform.position));
        }

        void OnCollisionEnter(Collision collision)
        {
            var contact = collision.GetContact(0);
            ProcessHit(collision.gameObject, collision.collider, contact.point);
        }

        private void ProcessHit(GameObject victim, Collider victimCollider, Vector3 hitPoint)
        {
            if (victim == null) return;
            var attacker = Owner != null ? Owner : gameObject;
            if (victim == attacker) return;

            // Layer mask filter
            if (((1 << victim.layer) & VictimLayerMask) == 0)
                return;

            // Tag filter (if any provided)
            if (VictimTags != null && VictimTags.Length > 0)
            {
                bool tagOk = false;
                for (int i = 0; i < VictimTags.Length; i++)
                {
                    if (victim.CompareTag(VictimTags[i])) { tagOk = true; break; }
                }
                if (!tagOk) return;
            }

            if (Channel == null)
            {
                Debug.LogWarning("Hitbox: DamageEventChannel not assigned.");
                return;
            }

            // compute hit direction and ratio along victim collider bounds (rough)
            Vector3 hitDir = (victim.transform.position - (Owner != null ? Owner.transform.position : transform.position)).normalized;
            float ratio = ComputeHitRatio(victimCollider, hitPoint);

            // choose raw damage between A and B based on ratio (base for knockback scaling)
            float rawDamage = Mathf.Lerp(DamageA, DamageB, ratio);

            // compute knockback direction with upward bias to avoid purely horizontal knocks
            Vector3 kbDir = (victim.transform.position - (Owner != null ? Owner.transform.position : transform.position)).normalized;
            Vector3 biased = (kbDir + Vector3.up * UpBias).normalized;
            Vector3 knockback = biased * rawDamage * 0.1f * KnockbackScale;

            // Note: final damage (after armor/penetration/resistances) is computed in HealthModule.
            DamageInfo info = new DamageInfo
            {
                Attacker = attacker,
                Victim = victim,
                DamageA = DamageA,
                DamageB = DamageB,
                Amount = 0f, // defer final amount computation to HealthModule
                DamageType = DamageType,
                Part = Part,
                PartMultiplier = PartMultiplier,
                PenetrationPower = PenetrationPower,
                PenetrationResistance = PenetrationResistance,
                HitPoint = hitPoint,
                HitDirection = hitDir,
                Knockback = knockback
            };

            // spawn hit effect if provided
            if (HitEffectPrefab != null)
            {
                var go = Instantiate(HitEffectPrefab, hitPoint, Quaternion.LookRotation(info.HitDirection));
                // auto-destroy if particle system exists
                var ps = go.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    Destroy(go, ps.main.duration + ps.main.startLifetime.constantMax);
                }
                else
                {
                    Destroy(go, 5f);
                }
            }

            // debug draw knockback
            if (DebugDrawKnockback)
            {
                Debug.DrawRay(hitPoint, knockback, DebugKnockbackColor, DebugDrawDuration);
            }

            // log damage summary
            Debug.Log($"Hitbox: {attacker.name} -> {victim.name} Part={Part} raw={rawDamage:F1} kb={knockback.magnitude:F2} type={DamageType}");

            Channel.Raise(info);
        }

        // Improved ratio computation: combine vertical position and forward/back offset
        // Returns 0..1 where 1 is 'top/head' region and 0 is 'bottom/foot' region.
        private float ComputeHitRatio(Collider victimCollider, Vector3 hitPoint)
        {
            if (victimCollider == null) return 0.5f;
            Bounds b = victimCollider.bounds;

            // vertical ratio (0..1)
            float tY = Mathf.InverseLerp(b.min.y, b.max.y, hitPoint.y);

            // forward/back ratio: project hit point onto victim forward axis local space
            Vector3 localPoint = victimCollider.transform.InverseTransformPoint(hitPoint);
            float forwardExtent = b.extents.z;
            float tZ = 0.5f;
            if (forwardExtent > 0.001f)
            {
                // map -extent..extent to 0..1
                tZ = Mathf.InverseLerp(-forwardExtent, forwardExtent, localPoint.z);
            }

            // weight vertical more heavily (head/torso distinction), but include forward/back to bias toward front hits being more 'upper'
            float ratio = Mathf.Clamp01(0.75f * tY + 0.25f * tZ);
            return ratio;
        }
    }
}

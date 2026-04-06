
using UnityEngine;

namespace BashUnityFrameWork.Combat
{
    public enum BodyPart
    {
        Unknown,
        Head,
        Torso,
        LeftArm,
        RightArm,
        LeftLeg,
        RightLeg
    }

    [System.Serializable]
    public struct DamageInfo
    {
        public GameObject Attacker;
        public GameObject Victim;

        // Final computed damage amount (after multipliers / penetration)
        public float Amount;

        // Raw damage bounds (A..B) used when computing Amount
        public float DamageA;
        public float DamageB;

        // Body part hit and its multiplier (e.g., head 2.0, leg 0.2)
        public BodyPart Part;
        public float PartMultiplier;

        // Penetration info
        public float PenetrationPower;
        public float PenetrationResistance;

        // Hit info
        public Vector3 HitPoint;
        public Vector3 HitDirection;

        // Damage type identifier
        public string DamageType;

        // Knockback vector to apply to victim
        public Vector3 Knockback;
    }
}

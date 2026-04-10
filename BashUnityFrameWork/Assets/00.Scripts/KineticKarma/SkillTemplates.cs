using UnityEngine;

namespace KineticKarma
{
    // --- 2.1 Kinetic Template ---
    public abstract class KineticSkillTemplate : SkillBase
    {
        public KineticSkillTemplate() { Targeting = TargetingType.Vector; }
    }

    // --- 2.2 Projectile Template ---
    public abstract class ProjectileSkillTemplate : SkillBase
    {
        public GameObject ProjectilePrefab;
        public float ShootForce = 10f;
        public ProjectileSkillTemplate() { Targeting = TargetingType.Vector; }
    }

    // --- 2.3 Field/Radial Template ---
    public abstract class FieldSkillTemplate : SkillBase
    {
        public float Radius = 5f;
        public float FieldForce = 10f;
        public FieldSkillTemplate() { Targeting = TargetingType.Point; }
    }

    // --- 2.4 Construct Template ---
    public abstract class ConstructSkillTemplate : SkillBase
    {
        public GameObject ConstructPrefab;
        public float Lifetime = 5f;
        public ConstructSkillTemplate() { Targeting = TargetingType.Point; }
    }

    // --- 2.5 Interaction Template ---
    public abstract class InteractionSkillTemplate : SkillBase
    {
        public InteractionSkillTemplate() { Targeting = TargetingType.Unit; }
    }
}

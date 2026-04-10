using UnityEngine;

namespace KineticKarma
{
    [CreateAssetMenu(fileName = "HeavyAnchor", menuName = "KineticKarma/Skills/Kinetic/HeavyAnchor")]
    public class HeavyAnchorSkill : KineticSkillTemplate
    {
        public float MassMultiplier = 3.0f;
        public float DragMultiplier = 20.0f;

        public override void Execute(KineticUnit actor, TargetData data)
        {
            // Simple implementation: double mass and drag
            actor.Rigidbody.mass *= MassMultiplier;
            actor.Rigidbody.linearDamping = DragMultiplier;
            Debug.Log($"{actor.name} anchored with Heavy Anchor.");
        }
    }
}

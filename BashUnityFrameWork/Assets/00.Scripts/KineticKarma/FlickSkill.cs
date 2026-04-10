using UnityEngine;

namespace KineticKarma
{
    [CreateAssetMenu(fileName = "FlickSkill", menuName = "KineticKarma/Skills/Kinetic/Flick")]
    public class FlickSkill : KineticSkillTemplate
    {
        public override void Execute(KineticUnit actor, TargetData data)
        {
            // Apply impulse. Local contact point could be zero or based on some data.
            actor.ApplyFlick(data.Direction, data.Power, Vector3.zero);
        }
    }
}

using UnityEngine;

namespace KineticKarma
{
    [CreateAssetMenu(fileName = "FlickSkill", menuName = "KineticKarma/Skills/Kinetic/Flick")]
    public class FlickSkill : KineticSkillTemplate
    {
        public override void Execute(KineticUnit actor, TargetData data)
        {
            actor.ApplyFlick(data.Direction, data.Power);
        }
}
}

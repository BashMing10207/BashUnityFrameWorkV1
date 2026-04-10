using UnityEngine;

namespace KineticKarma
{
    [CreateAssetMenu(fileName = "ActiveBrake", menuName = "KineticKarma/Skills/Kinetic/ActiveBrake")]
    public class ActiveBrakeSkill : KineticSkillTemplate
    {
        public override void Execute(KineticUnit actor, TargetData data)
        {
            actor.ForceStop();
            Debug.Log($"{actor.name} braked with Active Brake.");
        }
    }
}

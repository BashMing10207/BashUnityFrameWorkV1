using UnityEngine;

namespace KineticKarma
{
    [CreateAssetMenu(fileName = "RadialBlast", menuName = "KineticKarma/Skills/Field/RadialBlast")]
    public class RadialBlastSkill : FieldSkillTemplate
    {
        public override void Execute(KineticUnit actor, TargetData data)
        {
            // Center can be TargetPoint or actor's position. Let's use TargetPoint.
            Vector3 center = data.TargetPoint;
            if (center == Vector3.zero) center = actor.transform.position;

            Collider[] hits = Physics.OverlapSphere(center, Radius);
            foreach (var hit in hits)
            {
                var unit = hit.GetComponent<KineticUnit>();
                if (unit != null && unit != actor)
                {
                    Vector3 pushDir = (unit.transform.position - center).normalized;
                    pushDir.y = 0;
                    unit.Rigidbody.AddForce(pushDir * FieldForce, ForceMode.Impulse);
                }
            }
            Debug.Log($"{actor.name} executed Radial Blast.");
        }
    }
}

using UnityEngine;

namespace KineticKarma
{
    [CreateAssetMenu(fileName = "RadialBlast", menuName = "KineticKarma/Skills/Field/RadialBlast")]
    public class RadialBlastSkill : FieldSkillTemplate
    {
        public override void Execute(KineticUnit actor, TargetData data)
        {
            // Center can be TargetPoint or actor's position. Let's use TargetPoint.
            Vector2 center = data.TargetPoint;
            if (center == Vector2.zero) center = new Vector2(actor.Rigidbody2D.position.x, actor.Rigidbody2D.position.y);

            Collider2D[] hits = Physics2D.OverlapCircleAll(center, Radius);
            foreach (var hit in hits)
            {
                var unit = hit.GetComponent<KineticUnit>();
                if (unit != null && unit != actor)
                {
                    Vector2 pushDir = (unit.Rigidbody2D.position - center).normalized;
                    unit.Rigidbody2D.AddForce(pushDir * FieldForce, ForceMode2D.Impulse);
                }
            }
            Debug.Log($"{actor.name} executed Radial Blast.");
        }
}
}

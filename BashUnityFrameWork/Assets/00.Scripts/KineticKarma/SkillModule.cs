using UnityEngine;
using System.Collections.Generic;

namespace KineticKarma
{
    [AddComponentMenu("KineticKarma/Skill Module")]
    public class SkillModule : MonoBehaviour
    {
        [Header("Owned Skills")]
        public List<SkillBase> Skills = new List<SkillBase>();

        private KineticUnit unit;

        private void Awake()
        {
            unit = GetComponent<KineticUnit>();
        }

        public bool CanExecute(SkillBase skill)
        {
            if (skill == null) return false;
            return skill.CanUse(unit);
        }

        public void ExecuteSkill(SkillBase skill, TargetData data)
        {
            float cost = skill.APCost;
            if (skill is FlickSkill)
            {
                cost = unit.CalculateAPCost(data.Power);
            }

            if (!unit.CanExecuteAction(cost))
            {
                Debug.LogWarning($"{unit.name} does not have enough AP for {skill.SkillName}");
                return;
            }

            unit.SpendAP(cost);
            skill.Execute(unit, data);

            if (BattleUIManager.Instance != null)
            {
                BattleUIManager.Instance.UpdateUnitStats(unit);
            }
        }
}
}

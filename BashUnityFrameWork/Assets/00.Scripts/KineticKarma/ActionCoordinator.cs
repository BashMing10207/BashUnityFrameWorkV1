using UnityEngine;
using System.Collections.Generic;

namespace KineticKarma
{
    public class ActionCoordinator : MonoBehaviour
    {
        public static ActionCoordinator Instance { get; private set; }

        public SkillBase SelectedSkill { get; private set; }
        public KineticUnit SelectedUnit { get; private set; }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public void SetUnit(KineticUnit unit)
        {
            SelectedUnit = unit;
            if (unit != null)
            {
                var module = unit.GetComponent<SkillModule>();
                if (module != null && module.Skills.Count > 0)
                {
                    SelectedSkill = module.Skills[0];
                }
            }
            else
            {
                SelectedSkill = null;
            }
        }

        public void SelectSkill(SkillBase skill)
        {
            SelectedSkill = skill;
            Debug.Log($"ActionCoordinator: Selected skill {skill?.SkillName}");
        }

        public void Execute(TargetData data)
        {
            if (SelectedUnit == null || SelectedSkill == null) return;

            var module = SelectedUnit.GetComponent<SkillModule>();
            if (module != null)
            {
                module.ExecuteSkill(SelectedSkill, data);
            }

            if (TurnStateManager.Instance != null)
            {
                TurnStateManager.Instance.NotifyFlickExecuted();
            }
        }
    }
}

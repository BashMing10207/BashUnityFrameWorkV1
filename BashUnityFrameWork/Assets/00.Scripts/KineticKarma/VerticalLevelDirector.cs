using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using BashUnityHealth = BashUnityFrameWork.Health;

namespace KineticKarma
{
    public class VerticalLevelDirector : MonoBehaviour
    {
        public static VerticalLevelDirector Instance { get; private set; }

        [Header("Fall Settings")]
        public float FallThresholdY = -10.0f;
        public float ImpactDamageMultiplier = 10f;
        
        [Header("Map Node Transition")]
        public string LowerMapNodeName;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public void CheckForFalls()
        {
            if (TurnStateManager.Instance == null) return;

            var allUnits = TurnStateManager.Instance.AllUnits;
            if (allUnits == null) return;

            for (int i = 0; i < allUnits.Count; i++)
            {
                var unit = allUnits[i];
                if (unit != null)
                {
                    // Fall logic: if visual Y is below threshold OR if unit is outside 2D arena (not implemented)
                    // For now, let's keep the transform.position.y check assuming visuals drop
                    if (unit.transform.position.y < FallThresholdY)
                    {
                        HandleUnitFall(unit);
                    }
                }
            }
        }

        private void HandleUnitFall(KineticUnit unit)
        {
            Debug.Log($"VOID TRANSITION: {unit.name} falling to {LowerMapNodeName}");
            
            float m = unit.Rigidbody2D.mass;
            float damage = m * ImpactDamageMultiplier;
            
            if (unit.HpStat != null)
            {
                unit.HpStat.Current -= damage;
                Debug.Log($"{unit.name} took {damage} impact damage.");
            }

            unit.SetState(UnitState.Downed);
            unit.StartFalling();
            
            if (unit.IsPossessed)
            {
                Debug.Log("Player reached a new floor node.");
            }
        }
    }
}

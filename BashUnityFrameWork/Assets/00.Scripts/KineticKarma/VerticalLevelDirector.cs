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

            foreach (var unit in TurnStateManager.Instance.AllUnits.ToList())
            {
                if (unit != null && unit.transform.position.y < FallThresholdY)
                {
                    HandleUnitFall(unit);
                }
            }
        }

        private void HandleUnitFall(KineticUnit unit)
        {
            Debug.Log($"VOID TRANSITION: {unit.name} falling to {LowerMapNodeName}");
            
            // 1. Impact Damage Calculation: m * delta_h (simulated as fixed high value for now)
            float m = unit.Rigidbody.mass;
            float damage = m * ImpactDamageMultiplier;
            
            if (unit.HpStat != null)
            {
                unit.HpStat.Current -= damage;
                Debug.Log($"{unit.name} took {damage} impact damage.");
            }

            // 2. Set Downed State
            unit.SetState(UnitState.Downed);

            // 3. Transition Logic (Placeholder for moving between scenes or floor nodes)
            // For now, move them back to a "lower floor" start position and keep them in the unit list
            unit.transform.position = new Vector3(unit.transform.position.x, 0, unit.transform.position.z);
            unit.ForceStop();
            
            if (unit.IsPossessed)
            {
                Debug.Log("Player reached a new floor node.");
            }
        }
    }
}

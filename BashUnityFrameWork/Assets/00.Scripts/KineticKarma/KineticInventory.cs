using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace KineticKarma
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "KineticKarma/Inventory/Item")]
    public class KineticItemSO : ScriptableObject
    {
        public string ItemName;
        public float Mass = 1.0f;
        public GameObject VisualPrefab;
        // Tags: Fire, Oil, etc.
        public InteractionTag Tag;
    }

    [System.Serializable]
    public class InventorySlot
    {
        public string SlotName;
        public Vector3 RelativePosition; // Position relative to unit center
        public KineticItemSO Item;
        public bool IsPeripheral => RelativePosition.sqrMagnitude > 0.01f;
    }

    public class KineticInventory : MonoBehaviour
    {
        [Header("Slots")]
        public List<InventorySlot> Slots = new List<InventorySlot>();

        [Header("Stats Override")]
        public float BaseMass = 1.0f;
        
        private KineticUnit unit;

        private void Awake()
        {
            unit = GetComponent<KineticUnit>();
        }

        public float GetTotalMass()
        {
            float itemsMass = Slots.Where(s => s.Item != null).Sum(s => s.Item.Mass);
            return BaseMass + itemsMass;
        }

        /// <summary>
        /// Calculates the Center of Mass (CoM) relative to the unit's local center.
        /// Formula: CoM = sum(mass_i * r_i) / sum(mass_i)
        /// </summary>
        public Vector3 GetCenterOfMassOffset()
        {
            float totalMass = GetTotalMass();
            if (totalMass <= 0.01f) return Vector3.zero;

            Vector3 weightedPosSum = Vector3.zero;
            // Base mass is at center (0,0,0)
            
            foreach (var slot in Slots)
            {
                if (slot.Item != null)
                {
                    weightedPosSum += slot.Item.Mass * slot.RelativePosition;
                }
            }

            return weightedPosSum / totalMass;
        }

        public void AddItem(KineticItemSO item, int slotIndex)
        {
            if (slotIndex >= 0 && slotIndex < Slots.Count)
            {
                Slots[slotIndex].Item = item;
                // Notify unit or physics to update?
                // FixedUpdate in KineticUnit usually handles mass sync
            }
        }
    }
}

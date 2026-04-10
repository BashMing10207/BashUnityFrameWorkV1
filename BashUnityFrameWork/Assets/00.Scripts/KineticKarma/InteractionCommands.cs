using UnityEngine;
using System;

namespace KineticKarma
{
    public abstract class InteractionCommand
    {
        public abstract string CommandName { get; }
        public abstract bool CanExecute(KineticUnit actor, KineticUnit target);
        public abstract void Execute(KineticUnit actor, KineticUnit target);
    }

    public class LootCommand : InteractionCommand
    {
        public override string CommandName => "Loot";

        public override bool CanExecute(KineticUnit actor, KineticUnit target)
        {
            // Can loot if target is Downed or Dead
            return target.CurrentState == UnitState.Downed || target.CurrentState == UnitState.Dead;
        }

        public override void Execute(KineticUnit actor, KineticUnit target)
        {
            Debug.Log($"{actor.name} is looting items from {target.name}");
            // Transfer items logic would go here
        }
    }

    public class RescueCommand : InteractionCommand
    {
        public override string CommandName => "Rescue";

        public override bool CanExecute(KineticUnit actor, KineticUnit target)
        {
            // Can rescue if target is Downed (and potentially friendly/neutral)
            return target.CurrentState == UnitState.Downed;
        }

        public override void Execute(KineticUnit actor, KineticUnit target)
        {
            Debug.Log($"{actor.name} rescued {target.name}. Restoring HP...");
            target.SetState(UnitState.Normal);
            if (target.HpStat != null) target.HpStat.Modify(20); // Small heal
        }
    }

    public class ButcherCommand : InteractionCommand
    {
        public override string CommandName => "Butcher";

        public override bool CanExecute(KineticUnit actor, KineticUnit target)
        {
            // Can butcher if target is Dead (or if player is "evil" enough)
            return target.CurrentState == UnitState.Dead;
        }

        public override void Execute(KineticUnit actor, KineticUnit target)
        {
            Debug.Log($"{actor.name} butchered {target.name} for resources!");
            // Resource generation logic
            GameObject.Destroy(target.gameObject);
        }
    }

    public class PlantItemCommand : InteractionCommand
    {
        public override string CommandName => "Plant Item (Reverse Pickpocket)";
        private KineticItemSO itemToPlant;

        public PlantItemCommand(KineticItemSO item) { itemToPlant = item; }

        public override bool CanExecute(KineticUnit actor, KineticUnit target)
        {
            // Can plant if in Contact mode (stealthily) or if target is Downed
            return target.CurrentState == UnitState.Normal || target.CurrentState == UnitState.Downed;
        }

        public override void Execute(KineticUnit actor, KineticUnit target)
        {
            var inv = target.GetComponent<KineticInventory>();
            if (inv != null && itemToPlant != null)
            {
                Debug.Log($"Planted {itemToPlant.ItemName} into {target.name}'s bag!");
                inv.AddItem(itemToPlant, 0); // Add to first available or specific slot
                // Heavy items will immediately increase target mass and change CoM
            }
        }
    }
}

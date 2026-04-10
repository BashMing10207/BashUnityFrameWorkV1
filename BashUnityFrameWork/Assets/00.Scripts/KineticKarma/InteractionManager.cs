using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace KineticKarma
{
    public class InteractionManager : MonoBehaviour
    {
        public static InteractionManager Instance { get; private set; }

        [Header("References")]
        public CommanderController Commander;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        /// <summary>
        /// Shows available commands between an actor (usually possessed) and a target.
        /// </summary>
        public void ShowInteractionMenu(KineticUnit actor, KineticUnit target)
        {
            if (actor == null || target == null) return;

            // Define potential commands
            List<InteractionCommand> commands = new List<InteractionCommand>
            {
                new LootCommand(),
                new RescueCommand(),
                new ButcherCommand()
            };

            // Filter by CanExecute
            var validCommands = commands.Where(c => c.CanExecute(actor, target)).ToList();

            if (validCommands.Count == 0)
            {
                Debug.Log($"No interactions possible between {actor.name} and {target.name}");
                return;
            }

            // In a real game, this would open a Radial UI
            if (BattleUIManager.Instance != null)
            {
                BattleUIManager.Instance.ShowRadialMenu(actor, target, validCommands);
            }
            else
            {
                Debug.Log($"Possible interactions with {target.name}: {string.Join(", ", validCommands.Select(c => c.CommandName))}");
            }
        }

        public void ExecuteCommand(InteractionCommand command, KineticUnit actor, KineticUnit target)
        {
            if (command.CanExecute(actor, target))
            {
                command.Execute(actor, target);
                // After an interaction, we might want to end the turn or consume an action point
            }
        }
    }
}

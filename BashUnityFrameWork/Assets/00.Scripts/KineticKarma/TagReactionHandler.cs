using UnityEngine;
using System.Collections.Generic;

namespace KineticKarma
{
    /// <summary>
    /// Component that handles chemical reactions between tags.
    /// Implements IReactive to respond to physical and chemical events.
    /// </summary>
    public class TagReactionHandler : MonoBehaviour, IReactive
    {
        public List<InteractionTag> ActiveTags = new List<InteractionTag>();
        public float ExplosionRadius = 5.0f;
        public float ExplosionForce = 15.0f;

        public void OnPhysicalImpact(ImpactData data)
        {
            // If struck hard (Strike), and has Fragile tag, it breaks
            if (data.IsStrike && ActiveTags.Contains(InteractionTag.Fragile))
            {
                TriggerDestruction();
            }

            // Check for ignition on high speed impact if one has Fire
            var otherHandler = data.Attacker.GetComponent<TagReactionHandler>();
            if (otherHandler != null)
            {
                foreach (var otherTag in otherHandler.ActiveTags)
                {
                    OnChemicalReaction(otherTag, 1.0f);
                }
            }
        }

        public void OnChemicalReaction(InteractionTag tag, float intensity)
        {
            // Fire + Oil = Explosion
            if (tag == InteractionTag.Fire && ActiveTags.Contains(InteractionTag.Oil))
            {
                TriggerExplosion();
            }

            // Wet + Electric = Conductive Damage
            if (tag == InteractionTag.Electric && ActiveTags.Contains(InteractionTag.Wet))
            {
                TriggerConduction();
            }
        }

        private void TriggerExplosion()
        {
            Debug.Log($"EXPLOSION triggered on {gameObject.name}!");
            
            // Apply radial impulse to surrounding rigidbodies
            Collider[] targets = Physics.OverlapSphere(transform.position, ExplosionRadius);
            foreach (var t in targets)
            {
                var rb = t.GetComponent<Rigidbody>();
                if (rb != null && rb != GetComponent<Rigidbody>())
                {
                    rb.AddExplosionForce(ExplosionForce, transform.position, ExplosionRadius, 0.5f, ForceMode.Impulse);
                }

                // Propagate Fire tag to those in radius
                var reactive = t.GetComponent<IReactive>();
                if (reactive != null)
                {
                    reactive.OnChemicalReaction(InteractionTag.Fire, 1.0f);
                }
            }

            // Destroy the object or set to burnt state
            Destroy(gameObject);
        }

        private void TriggerConduction()
        {
            Debug.Log($"ELECTRIC CONDUCTION on {gameObject.name}!");
            // Damage the unit and propagate to other wet units
        }

        private void TriggerDestruction()
        {
            Debug.Log($"{gameObject.name} (Fragile) destroyed by impact!");
            Destroy(gameObject);
        }

        public void AddTag(InteractionTag tag)
        {
            if (!ActiveTags.Contains(tag)) ActiveTags.Add(tag);
        }
    }
}

using UnityEngine;

namespace KineticKarma
{
    public enum InteractionTag
    {
        None,
        Fire,
        Oil,
        Wet,
        Electric,
        Metal,
        Fragile
    }

    public struct ImpactData
    {
        public GameObject Attacker;
        public GameObject Victim;
        public Vector2 RelativeVelocity;
        public Vector2 HitPoint;
        public Vector2 Normal;
        public float MassA;
        public float MassB;
        public float Impulse => MassA * RelativeVelocity.magnitude;
        public bool IsStrike;
    }

    /// <summary>
    /// Base interface for all immersive-sim style reactions (Physics/Chemical).
    /// </summary>
    public interface IReactive
    {
        void OnPhysicalImpact(ImpactData data);
        void OnChemicalReaction(InteractionTag tag, float intensity);
    }
}

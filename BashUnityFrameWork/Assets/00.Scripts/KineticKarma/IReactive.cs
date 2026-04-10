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
        public Vector3 RelativeVelocity;
        public Vector3 HitPoint;
        public Vector3 Normal;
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

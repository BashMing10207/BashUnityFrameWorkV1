using UnityEngine;

namespace KineticKarma
{
    public enum TargetingType
    {
        Vector, // Direction + Force (Flick-style)
        Unit,   // Select another unit (Interaction-style)
        Point,  // Select a location on ground
        Self    // No extra target needed
    }

    [System.Serializable]
    public struct TargetData
    {
        public Vector3 Direction;
        public float Power;
        public KineticUnit TargetUnit;
        public Vector3 TargetPoint;
    }

    public abstract class SkillBase : ScriptableObject
    {
        public string SkillName;
        public int APCost = 1;
        public TargetingType Targeting;
        [TextArea] public string Description;
        public Sprite Icon;

        public virtual bool CanUse(KineticUnit actor)
        {
            return actor != null && actor.CurrentAP >= APCost;
        }

        public abstract void Execute(KineticUnit actor, TargetData data);
    }
}

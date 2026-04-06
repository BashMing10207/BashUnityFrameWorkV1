using UnityEngine;

namespace BashUnityFrameWork.ScriptableObjects
{
    [CreateAssetMenu(fileName = "MovementSettings", menuName = "Framework/Movement/MovementSettings")]
    public class MovementSettings : ScriptableObject
    {
        [Header("Ground")]
        public float Friction = 8f;
        public float Acceleration = 10f;
        public float MaxSpeed = 7f;

        [Header("Air")]
        public float AirAcceleration = 2f;

        [Header("Jump")]
        public float JumpForce = 7f;
    }
}

using UnityEngine;
using BashUnityFrameWork.Interfaces;

namespace BashUnityFrameWork.Pawn
{
    [AddComponentMenu("Framework/Pawn/ThinPawn")]
    public class Pawn : MonoBehaviour
    {
        [Header("Bindings")]
        [Tooltip("Component that provides movement intents (Controller)")]
        public MonoBehaviour MovementProviderComponent;

        [Tooltip("Animator for visual feedback (optional)")]
        public Animator Animator;

        [Tooltip("Optional physics motor that performs actual movement")]
        public MonoBehaviour MotorComponent;

        private IMovementProvider movementProvider => MovementProviderComponent as IMovementProvider;

        void Awake()
        {
            if (MovementProviderComponent == null)
            {
                Debug.LogWarning("Pawn: MovementProviderComponent not assigned.");
            }
        }

        void Update()
        {
            if (movementProvider == null) return;

            var move = movementProvider.Movement;
            var jump = movementProvider.Jump;
            var attack = movementProvider.Attack;

            if (Animator != null)
            {
                float speed = new Vector3(move.x, 0f, move.z).magnitude;
                Animator.SetFloat("MoveSpeed", speed);
                Animator.SetBool("Attack", attack);
            }

            // Forward intents to motor if present
            if (MotorComponent != null)
            {
                var quake = MotorComponent as IQuakeMotor;
                if (quake != null)
                {
                    quake.ExecuteMovement(move, jump);
                }
            }
        }
    }

    // Minimal interface to decouple Pawn from concrete motor implementation.
    public interface IQuakeMotor
    {
        void ExecuteMovement(Vector3 move, bool jump);
    }
}

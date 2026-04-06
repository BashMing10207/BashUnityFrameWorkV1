using UnityEngine;

namespace BashUnityFrameWork.Physics
{
    [AddComponentMenu("Framework/Physics/KnockbackReceiver")]
    public class KnockbackReceiver : MonoBehaviour
    {
        private CharacterController cc;
        private Vector3 velocity;
        [Tooltip("Decay per second applied to knockback velocity")]
        public float Drag = 5f;

        void Awake()
        {
            cc = GetComponent<CharacterController>();
        }

        void Update()
        {
            if (cc == null)
            {
                // nothing to move if no CharacterController
                velocity = Vector3.zero;
                return;
            }

            if (velocity.sqrMagnitude > 0.0001f)
            {
                cc.Move(velocity * Time.deltaTime);
                // apply drag
                velocity = Vector3.Lerp(velocity, Vector3.zero, Mathf.Clamp01(Drag * Time.deltaTime));
            }
        }

        public void AddImpulse(Vector3 impulse)
        {
            velocity += impulse;
        }
    }
}

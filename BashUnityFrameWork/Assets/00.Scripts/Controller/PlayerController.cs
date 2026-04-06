using UnityEngine;
using BashUnityFrameWork.Interfaces;
using BashUnityFrameWork.ScriptableObjects;

namespace BashUnityFrameWork.Controller
{
    [AddComponentMenu("Framework/Controller/PlayerController")]
    public class PlayerController : MonoBehaviour, IMovementProvider
    {
        public InputReaderSO InputChannel;

        private Vector3 movement;
        private bool jump;
        private bool attack;

        public Vector3 Movement => movement;
        public bool Jump => jump;
        public bool Attack => attack;

        void OnEnable()
        {
            if (InputChannel == null) return;
            InputChannel.OnMove.AddListener(HandleMove);
            InputChannel.OnJump.AddListener(HandleJump);
            InputChannel.OnAttack.AddListener(HandleAttack);
        }

        void OnDisable()
        {
            if (InputChannel == null) return;
            InputChannel.OnMove.RemoveListener(HandleMove);
            InputChannel.OnJump.RemoveListener(HandleJump);
            InputChannel.OnAttack.RemoveListener(HandleAttack);
        }

        void HandleMove(Vector3 v)
        {
            movement = v;
        }

        void HandleJump()
        {
            jump = true;
        }

        void HandleAttack()
        {
            attack = true;
        }

        void LateUpdate()
        {
            // Clear one-frame intents (Jump/Attack) after consumers had a chance to read
            jump = false;
            attack = false;
        }
    }
}
